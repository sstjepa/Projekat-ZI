namespace Projekat_ZI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            label1 = new Label();
            btnSelectFolder = new Button();
            btnSendRC4 = new Button();
            btnSendXTEA = new Button();
            listBoxLogs = new ListBox();
            checkBoxFSW = new CheckBox();
            cmbAlgorithm = new ComboBox();
            groupBox1 = new GroupBox();
            btnManualEncrypt = new Button();
            groupBox2 = new GroupBox();
            numTargetPort = new NumericUpDown();
            numMyPort = new NumericUpDown();
            btnStartServer = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtTargetIP = new TextBox();
            btnManualDecrypt = new Button();
            groupBox3 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            btnSelectDecrypted = new Button();
            btnSelectRepo = new Button();
            txtDecryptedPath = new TextBox();
            txtRepoPath = new TextBox();
            label7 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTargetPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMyPort).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(64, 37);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(413, 23);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 19);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 1;
            label1.Text = "Folder Location";
            // 
            // btnSelectFolder
            // 
            btnSelectFolder.Location = new Point(499, 37);
            btnSelectFolder.Name = "btnSelectFolder";
            btnSelectFolder.Size = new Size(105, 23);
            btnSelectFolder.TabIndex = 2;
            btnSelectFolder.Text = "Browse";
            btnSelectFolder.UseVisualStyleBackColor = true;
            btnSelectFolder.Click += btnSelectFolder_Click;
            // 
            // btnSendRC4
            // 
            btnSendRC4.Location = new Point(12, 334);
            btnSendRC4.Name = "btnSendRC4";
            btnSendRC4.Size = new Size(127, 28);
            btnSendRC4.TabIndex = 3;
            btnSendRC4.Text = "Send RC4";
            btnSendRC4.UseVisualStyleBackColor = true;
            btnSendRC4.Click += btnSendRC4_Click;
            // 
            // btnSendXTEA
            // 
            btnSendXTEA.Location = new Point(145, 334);
            btnSendXTEA.Name = "btnSendXTEA";
            btnSendXTEA.Size = new Size(127, 28);
            btnSendXTEA.TabIndex = 4;
            btnSendXTEA.Text = "Send XTEA";
            btnSendXTEA.UseVisualStyleBackColor = true;
            btnSendXTEA.Click += btnSendXTEA_Click;
            // 
            // listBoxLogs
            // 
            listBoxLogs.FormattingEnabled = true;
            listBoxLogs.HorizontalScrollbar = true;
            listBoxLogs.ItemHeight = 15;
            listBoxLogs.Location = new Point(12, 368);
            listBoxLogs.Name = "listBoxLogs";
            listBoxLogs.Size = new Size(610, 214);
            listBoxLogs.TabIndex = 5;
            // 
            // checkBoxFSW
            // 
            checkBoxFSW.AutoSize = true;
            checkBoxFSW.Location = new Point(9, 41);
            checkBoxFSW.Name = "checkBoxFSW";
            checkBoxFSW.Size = new Size(49, 19);
            checkBoxFSW.TabIndex = 6;
            checkBoxFSW.Text = "FSW";
            checkBoxFSW.UseVisualStyleBackColor = true;
            checkBoxFSW.CheckedChanged += checkBoxFSW_CheckedChanged;
            // 
            // cmbAlgorithm
            // 
            cmbAlgorithm.FormattingEnabled = true;
            cmbAlgorithm.Items.AddRange(new object[] { "RC4", "XTEA" });
            cmbAlgorithm.Location = new Point(308, 22);
            cmbAlgorithm.Name = "cmbAlgorithm";
            cmbAlgorithm.Size = new Size(127, 23);
            cmbAlgorithm.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBoxFSW);
            groupBox1.Controls.Add(btnSelectFolder);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 179);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(610, 72);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "File System Watcher";
            // 
            // btnManualEncrypt
            // 
            btnManualEncrypt.Location = new Point(362, 334);
            btnManualEncrypt.Name = "btnManualEncrypt";
            btnManualEncrypt.Size = new Size(127, 28);
            btnManualEncrypt.TabIndex = 9;
            btnManualEncrypt.Text = "Manual Encription";
            btnManualEncrypt.UseVisualStyleBackColor = true;
            btnManualEncrypt.Click += btnManualEncrypt_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numTargetPort);
            groupBox2.Controls.Add(numMyPort);
            groupBox2.Controls.Add(btnStartServer);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(txtTargetIP);
            groupBox2.Location = new Point(12, 257);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(610, 71);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Server";
            // 
            // numTargetPort
            // 
            numTargetPort.Location = new Point(117, 42);
            numTargetPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numTargetPort.Name = "numTargetPort";
            numTargetPort.Size = new Size(102, 23);
            numTargetPort.TabIndex = 8;
            numTargetPort.Value = new decimal(new int[] { 6000, 0, 0, 0 });
            // 
            // numMyPort
            // 
            numMyPort.Location = new Point(394, 42);
            numMyPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numMyPort.Name = "numMyPort";
            numMyPort.Size = new Size(102, 23);
            numMyPort.TabIndex = 7;
            numMyPort.Value = new decimal(new int[] { 6000, 0, 0, 0 });
            // 
            // btnStartServer
            // 
            btnStartServer.Location = new Point(502, 42);
            btnStartServer.Name = "btnStartServer";
            btnStartServer.Size = new Size(102, 23);
            btnStartServer.TabIndex = 6;
            btnStartServer.UseVisualStyleBackColor = true;
            btnStartServer.Click += btnStartServer_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(117, 24);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 5;
            label4.Text = "Target Port";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 24);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 4;
            label3.Text = "Target IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(394, 24);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 3;
            label2.Text = "My Port";
            // 
            // txtTargetIP
            // 
            txtTargetIP.Location = new Point(9, 42);
            txtTargetIP.Name = "txtTargetIP";
            txtTargetIP.Size = new Size(102, 23);
            txtTargetIP.TabIndex = 1;
            // 
            // btnManualDecrypt
            // 
            btnManualDecrypt.Location = new Point(495, 334);
            btnManualDecrypt.Name = "btnManualDecrypt";
            btnManualDecrypt.Size = new Size(127, 28);
            btnManualDecrypt.TabIndex = 11;
            btnManualDecrypt.Text = "Manuelna Dekripcija";
            btnManualDecrypt.UseVisualStyleBackColor = true;
            btnManualDecrypt.Click += btnManualDecrypt_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(btnSelectDecrypted);
            groupBox3.Controls.Add(btnSelectRepo);
            groupBox3.Controls.Add(txtDecryptedPath);
            groupBox3.Controls.Add(txtRepoPath);
            groupBox3.Location = new Point(12, 51);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(610, 122);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Folders";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 75);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 5;
            label6.Text = "Decrypted folder:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 21);
            label5.Name = "label5";
            label5.Size = new Size(97, 15);
            label5.TabIndex = 4;
            label5.Text = "Encrypted folder:";
            // 
            // btnSelectDecrypted
            // 
            btnSelectDecrypted.Location = new Point(499, 93);
            btnSelectDecrypted.Name = "btnSelectDecrypted";
            btnSelectDecrypted.Size = new Size(105, 23);
            btnSelectDecrypted.TabIndex = 3;
            btnSelectDecrypted.Text = "Browse";
            btnSelectDecrypted.UseVisualStyleBackColor = true;
            btnSelectDecrypted.Click += btnSelectDecrypted_Click;
            // 
            // btnSelectRepo
            // 
            btnSelectRepo.Location = new Point(499, 38);
            btnSelectRepo.Name = "btnSelectRepo";
            btnSelectRepo.Size = new Size(105, 23);
            btnSelectRepo.TabIndex = 2;
            btnSelectRepo.Text = "Browse";
            btnSelectRepo.UseVisualStyleBackColor = true;
            btnSelectRepo.Click += btnSelectRepo_Click;
            // 
            // txtDecryptedPath
            // 
            txtDecryptedPath.Location = new Point(9, 93);
            txtDecryptedPath.Name = "txtDecryptedPath";
            txtDecryptedPath.ReadOnly = true;
            txtDecryptedPath.Size = new Size(468, 23);
            txtDecryptedPath.TabIndex = 1;
            // 
            // txtRepoPath
            // 
            txtRepoPath.Location = new Point(9, 39);
            txtRepoPath.Name = "txtRepoPath";
            txtRepoPath.ReadOnly = true;
            txtRepoPath.Size = new Size(468, 23);
            txtRepoPath.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(122, 25);
            label7.Name = "label7";
            label7.Size = new Size(174, 15);
            label7.TabIndex = 13;
            label7.Text = "Izaberite algoritam za kodiranje:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(634, 596);
            Controls.Add(label7);
            Controls.Add(groupBox3);
            Controls.Add(cmbAlgorithm);
            Controls.Add(btnManualDecrypt);
            Controls.Add(groupBox2);
            Controls.Add(btnManualEncrypt);
            Controls.Add(listBoxLogs);
            Controls.Add(btnSendXTEA);
            Controls.Add(btnSendRC4);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTargetPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMyPort).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Button btnSelectFolder;
        private Button btnSendRC4;
        private Button btnSendXTEA;
        private ListBox listBoxLogs;
        private CheckBox checkBoxFSW;
        private ComboBox cmbAlgorithm;
        private GroupBox groupBox1;
        private Button btnManualEncrypt;
        private GroupBox groupBox2;
        private TextBox txtMyPort;
        private Label label2;
        private TextBox txtTargetIP;
        private Label label4;
        private Label label3;
        private Button btnStartServer;
        private NumericUpDown numMyPort;
        private NumericUpDown numTargetPort;
        private Button btnManualDecrypt;
        private GroupBox groupBox3;
        private Label label5;
        private Button btnSelectDecrypted;
        private Button btnSelectRepo;
        private TextBox txtDecryptedPath;
        private TextBox txtRepoPath;
        private Label label6;
        private Label label7;
    }
}
