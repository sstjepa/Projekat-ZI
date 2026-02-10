using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Projekat_ZI
{
    public partial class Form1 : Form
    {
        private FileSystemWatcher fileWatcher;
        private string watchedFolderPath = "";
        private TcpListener listener;
        private bool isServerRunning = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                KeyManager.LoadOrGenerateKeys();

                string defaultRepo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Encrypt");
                string defaultRecv = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Received");

                if (!Directory.Exists(defaultRepo)) Directory.CreateDirectory(defaultRepo);
                if (!Directory.Exists(defaultRecv)) Directory.CreateDirectory(defaultRecv);

                txtRepoPath.Text = defaultRepo;
                txtDecryptedPath.Text = defaultRecv;

                cmbAlgorithm.Items.Clear();
                cmbAlgorithm.Items.Add("RC4");
                cmbAlgorithm.Items.Add("XTEA");
                cmbAlgorithm.SelectedIndex = 0;

                btnStartServer.Text = "Pokreni Server";
                btnStartServer.BackColor = System.Drawing.Color.LightGreen;

                this.Text = $"Projekat Zastita Informacija (19391)";

                if (string.IsNullOrEmpty(txtTargetIP.Text)) txtTargetIP.Text = "127.0.0.1";

                Log("Aplikacija spremna. Podesi foldere ako zelis.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greska pri startu: " + ex.Message);
            }
        }

        // ==========================================
        // 1. ODABIR FOLDERA
        // ==========================================

        private void btnSelectRepo_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Gde da cuvam kriptovane fajlove?";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtRepoPath.Text = fbd.SelectedPath;
                    Log($"Folder za kripciju promenjen: {fbd.SelectedPath}");
                }
            }
        }

        private void btnSelectDecrypted_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Gde da cuvam dekriptovane fajlove?";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtDecryptedPath.Text = fbd.SelectedPath;
                    Log($"Folder za prijem promenjen: {fbd.SelectedPath}");
                }
            }
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Koji folder da pratim (FSW)?";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    watchedFolderPath = fbd.SelectedPath;
                    textBox1.Text = watchedFolderPath;
                    if (checkBoxFSW.Checked)
                    {
                        StopWatcher();
                        StartWatcher(watchedFolderPath);
                    }
                }
            }
        }

        // ==========================================
        // 2. FILE SYSTEM WATCHER LOGIKA
        // ==========================================

        private void checkBoxFSW_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFSW.Checked)
            {
                if (string.IsNullOrEmpty(watchedFolderPath) || !Directory.Exists(watchedFolderPath))
                {
                    MessageBox.Show("Prvo izaberi folder za pracenje!");
                    checkBoxFSW.Checked = false;
                    return;
                }
                StartWatcher(watchedFolderPath);
                btnManualEncrypt.Enabled = false;
            }
            else
            {
                StopWatcher();
                btnManualEncrypt.Enabled = true;
            }
        }

        private void StartWatcher(string path)
        {
            fileWatcher = new FileSystemWatcher();
            fileWatcher.Path = path;
            fileWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.Size;
            fileWatcher.Filter = "*.*";
            fileWatcher.Created += OnFileDetected;
            fileWatcher.EnableRaisingEvents = true;
            Log($"FSW: Pratim {path}");
        }

        private void StopWatcher()
        {
            if (fileWatcher != null)
            {
                fileWatcher.EnableRaisingEvents = false;
                fileWatcher.Dispose();
                fileWatcher = null;
            }
            Log("FSW: Zaustavljen.");
        }

        private void OnFileDetected(object sender, FileSystemEventArgs e)
        {
            if (e.Name.EndsWith(".enc")) return;
            System.Threading.Thread.Sleep(500);

            this.Invoke(new Action(() =>
            {
                Log($"[FSW] Novi fajl: {e.Name}");
                string algo = cmbAlgorithm.SelectedItem != null ? cmbAlgorithm.SelectedItem.ToString() : "RC4";
                EncryptAndSaveFile(e.FullPath, algo);
            }));
        }

        // ==========================================
        // 3. MANUELNA ENKRIPCIJA
        // ==========================================

        private void btnManualEncrypt_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string algo = cmbAlgorithm.SelectedItem.ToString();
                    EncryptAndSaveFile(ofd.FileName, algo);
                }
            }
        }

        private void EncryptAndSaveFile(string inputPath, string algorithm)
        {
            try
            {
                byte[] content = File.ReadAllBytes(inputPath);
                string hash = Blake2s.ComputeHash(content);
                byte[] encrypted;
                string ivString = "";

                if (algorithm == "RC4")
                    encrypted = CryptoEngine.RC4_EncryptDecrypt(content, KeyManager.RC4Key);
                else
                {
                    byte[] iv = KeyManager.GenerateRandomBytes(8);
                    encrypted = CryptoEngine.XTEA_CBC_Encrypt(content, KeyManager.XTEAKey, iv);
                    ivString = Convert.ToBase64String(iv);
                }

                var meta = new FileMetadata
                {
                    FileName = Path.GetFileName(inputPath),
                    FileSize = content.Length,
                    CreatedAt = DateTime.Now,
                    Algorithm = algorithm,
                    Hash = hash,
                    IV = ivString
                };

                string json = JsonSerializer.Serialize(meta);
                byte[] headBytes = Encoding.UTF8.GetBytes(json);
                byte[] lenBytes = BitConverter.GetBytes(headBytes.Length);

                string outputFolder = txtRepoPath.Text;
                string savePath = Path.Combine(outputFolder, meta.FileName + ".enc");

                using (FileStream fs = new FileStream(savePath, FileMode.Create))
                {
                    fs.Write(lenBytes, 0, 4);
                    fs.Write(headBytes, 0, headBytes.Length);
                    fs.Write(encrypted, 0, encrypted.Length);
                }
                Log($"Fajl kodiran i sacuvan u: {outputFolder}");
            }
            catch (Exception ex) { Log("Greska kodiranje: " + ex.Message); }
        }

        // ==========================================
        // 4. MANUELNA DEKRIPCIJA
        // ==========================================

        private void btnManualDecrypt_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Izaberi enkriptovani fajl (.enc)";
                ofd.Filter = "Encrypted files (*.enc)|*.enc";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Log($"[MANUAL] Pokrecem dekripciju za: {ofd.SafeFileName}");
                    PerformDecryption(ofd.FileName);
                }
            }
        }

        private void PerformDecryption(string fullPathToEncFile)
        {
            try
            {
                using (FileStream fs = new FileStream(fullPathToEncFile, FileMode.Open, FileAccess.Read))
                {
                    byte[] lenBytes = new byte[4];
                    if (fs.Read(lenBytes, 0, 4) < 4) throw new Exception("Fajl je previse mali/ostecen.");
                    int headerLen = BitConverter.ToInt32(lenBytes, 0);

                    byte[] headerBytes = new byte[headerLen];
                    if (fs.Read(headerBytes, 0, headerLen) < headerLen) throw new Exception("Neispravan heder.");

                    string jsonHeader = Encoding.UTF8.GetString(headerBytes);
                    var metadata = JsonSerializer.Deserialize<FileMetadata>(jsonHeader);

                    Log($"Algoritam prepoznat: {metadata.Algorithm}");

                    byte[] encryptedData = new byte[fs.Length - fs.Position];
                    fs.Read(encryptedData, 0, encryptedData.Length);

                    byte[] decrypted = null;
                    if (metadata.Algorithm == "RC4")
                    {
                        decrypted = CryptoEngine.RC4_EncryptDecrypt(encryptedData, KeyManager.RC4Key);
                    }
                    else
                    {
                        byte[] iv = Convert.FromBase64String(metadata.IV);
                        decrypted = CryptoEngine.XTEA_CBC_Decrypt(encryptedData, KeyManager.XTEAKey, iv);
                    }

                    string currentHash = Blake2s.ComputeHash(decrypted);
                    string status = (currentHash == metadata.Hash) ? "VALIDAN" : "NEISPRAVAN (HASH)";

                    string outputFolder = txtDecryptedPath.Text;
                    string savePath = Path.Combine(outputFolder, "Decrypted_" + metadata.FileName);

                    File.WriteAllBytes(savePath, decrypted);

                    Log($"Uspesna dekripcija! Sacuvano u: {outputFolder}");
                    Log($"Integritet fajla: {status}");
                    Log("------------------------------------------------");
                }
            }
            catch (Exception ex)
            {
                Log($"[GRESKA] Dekripcija nije uspela: {ex.Message}");
                MessageBox.Show("Nije uspela dekripcija. Proveri kljuceve ili integritet fajla.");
            }
        }

        // ==========================================
        // 5a. SERVER LOGIKA (TCP PRIJEM)
        // ==========================================

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (!isServerRunning)
            {
                try
                {
                    int port = (int)numMyPort.Value;
                    listener = new TcpListener(IPAddress.Any, port);
                    listener.Start();
                    isServerRunning = true;

                    string myIP = GetLocalIPAddress();
                    Log("=============================================");
                    Log($"SERVER POKRENUT na {myIP}:{port}");
                    Log("cekam konekcije...");

                    btnStartServer.Text = "Stopiraj Server";
                    btnStartServer.BackColor = System.Drawing.Color.Salmon;
                    numMyPort.Enabled = false;

                    Task.Run(() => ListenForClients());
                }
                catch (Exception ex) { Log("Greska start: " + ex.Message); }
            }
            else
            {
                try
                {
                    isServerRunning = false;
                    listener.Stop();
                    Log("SERVER ZAUSTAVLJEN.");
                    btnStartServer.Text = "Pokreni Server";
                    btnStartServer.BackColor = System.Drawing.Color.LightGreen;
                    numMyPort.Enabled = true;
                }
                catch (Exception ex) { Log("Greska stop: " + ex.Message); }
            }
        }

        private async Task ListenForClients()
        {
            while (isServerRunning)
            {
                try
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    _ = HandleIncomingConnection(client);
                }
                catch (ObjectDisposedException) { break; }
                catch (SocketException) { break; }
                catch (Exception ex) { if (isServerRunning) Log("Greska server: " + ex.Message); }
            }
        }

        private async Task HandleIncomingConnection(TcpClient client)
        {
            try
            {
                Log("=> TCP: Klijent povezan. Preuzimanje...");
                using (NetworkStream stream = client.GetStream())
                {
                    // Ucitaj sve u memoriju (radi jednostavnosti i koriscenja iste funkcije logike)
                    // Napomena: Za ogromne fajlove bi trebalo streamovati, ali za projekat je ovo OK.

                    using (MemoryStream ms = new MemoryStream())
                    {
                        await stream.CopyToAsync(ms);
                        byte[] fullData = ms.ToArray();

                        // Privremeno sacuvajmo primljeni stream kao fajl da bi ga prosledili funkciji za dekripciju
                        // Ili cemo replicirati logiku. Repliciracemo logiku jer je PerformDecryption za fajlove sa diska.

                        // Izdvajanje delova iz memorije:
                        using (MemoryStream reader = new MemoryStream(fullData))
                        using (BinaryReader br = new BinaryReader(reader))
                        {
                            int headerLen = br.ReadInt32();
                            byte[] headerBytes = br.ReadBytes(headerLen);
                            byte[] encryptedData = br.ReadBytes((int)(reader.Length - reader.Position));

                            var metadata = JsonSerializer.Deserialize<FileMetadata>(Encoding.UTF8.GetString(headerBytes));
                            Log($"Primljen fajl: {metadata.FileName}");

                            byte[] decrypted = null;
                            if (metadata.Algorithm == "RC4")
                                decrypted = CryptoEngine.RC4_EncryptDecrypt(encryptedData, KeyManager.RC4Key);
                            else
                            {
                                byte[] iv = Convert.FromBase64String(metadata.IV);
                                decrypted = CryptoEngine.XTEA_CBC_Decrypt(encryptedData, KeyManager.XTEAKey, iv);
                            }

                            string currentHash = Blake2s.ComputeHash(decrypted);
                            string status = (currentHash == metadata.Hash) ? "VALIDAN" : "NEISPRAVAN";

                            string outputFolder = "";
                            this.Invoke(new Action(() => { outputFolder = txtDecryptedPath.Text; }));

                            string savePath = Path.Combine(outputFolder, "Decrypted_" + metadata.FileName);
                            File.WriteAllBytes(savePath, decrypted);

                            Log($"Sacuvano: {savePath}");
                            Log($"Integritet: {status}");
                        }
                    }
                }
            }
            catch (Exception ex) { Log("Greska prijem: " + ex.Message); }
            finally { client.Close(); }
        }

        // ==========================================
        // 5b. SERVER LOGIKA (TCP SLANJE)
        // ==========================================

        private void btnSendRC4_Click(object sender, EventArgs e) => SendFileTCP("RC4");
        private void btnSendXTEA_Click(object sender, EventArgs e) => SendFileTCP("XTEA");

        private void SendFileTCP(string algorithm)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = $"TCP Slanje ({algorithm})";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ip = txtTargetIP.Text;
                    int port = (int)numTargetPort.Value;
                    Task.Run(() => ProcessAndSendTCP(ofd.FileName, ip, port, algorithm));
                }
            }
        }

        private void ProcessAndSendTCP(string path, string ip, int port, string algorithm)
        {
            try
            {
                Log($"TCP: saljem {Path.GetFileName(path)} ka {ip}:{port}...");

                byte[] content = File.ReadAllBytes(path);
                string hash = Blake2s.ComputeHash(content);
                byte[] encrypted;
                string ivString = "";

                if (algorithm == "RC4")
                    encrypted = CryptoEngine.RC4_EncryptDecrypt(content, KeyManager.RC4Key);
                else
                {
                    byte[] iv = KeyManager.GenerateRandomBytes(8);
                    encrypted = CryptoEngine.XTEA_CBC_Encrypt(content, KeyManager.XTEAKey, iv);
                    ivString = Convert.ToBase64String(iv);
                }

                var meta = new FileMetadata
                {
                    FileName = Path.GetFileName(path),
                    FileSize = content.Length,
                    CreatedAt = DateTime.Now,
                    Algorithm = algorithm,
                    Hash = hash,
                    IV = ivString
                };
                string json = JsonSerializer.Serialize(meta);
                byte[] headBytes = Encoding.UTF8.GetBytes(json);
                byte[] lenBytes = BitConverter.GetBytes(headBytes.Length);

                using (TcpClient client = new TcpClient())
                {
                    var result = client.BeginConnect(ip, port, null, null);
                    if (!result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3)))
                        throw new Exception("Timeout konekcije.");
                    client.EndConnect(result);

                    using (NetworkStream ns = client.GetStream())
                    {
                        ns.Write(lenBytes, 0, 4);
                        ns.Write(headBytes, 0, headBytes.Length);
                        ns.Write(encrypted, 0, encrypted.Length);
                    }
                }
                Log("TCP: Uspesno poslato!");
            }
            catch (Exception ex) { Log("Greska slanje: " + ex.Message); }
        }

        // ==========================================
        // HELPERS
        // ==========================================
        private string GetLocalIPAddress()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    string desc = ni.Description.ToLower();
                    if (desc.Contains("virtual") || desc.Contains("vbox") || desc.Contains("vmware") || desc.Contains("vpn")) continue;
                    foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                            if (ni.GetIPProperties().GatewayAddresses.Count > 0) return ip.Address.ToString();
                    }
                }
            }
            catch { }
            return "Nije nadjena IP";
        }

        private void Log(string msg)
        {
            if (InvokeRequired) Invoke(new Action<string>(Log), msg);
            else
            {
                listBoxLogs.Items.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
                listBoxLogs.TopIndex = listBoxLogs.Items.Count - 1;
            }
        }
    }
}