using System.Security.Cryptography;

namespace Projekat_ZI
{
    public class FileMetadata
    {
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Algorithm { get; set; }
        public string Hash { get; set; }
        public string IV { get; set; }
    }

    public static class KeyManager
    {
        private static string KeyFile = "keys.config";

        public static byte[] RC4Key { get; private set; }
        public static byte[] XTEAKey { get; private set; }

        public static void LoadOrGenerateKeys()
        {
            if (File.Exists(KeyFile))
            {
                string[] lines = File.ReadAllLines(KeyFile);
                if (lines.Length >= 2)
                {
                    RC4Key = Convert.FromBase64String(lines[0].Split(':')[1]);
                    XTEAKey = Convert.FromBase64String(lines[1].Split(':')[1]);
                    return;
                }
            }

            RC4Key = GenerateRandomBytes(16);
            XTEAKey = GenerateRandomBytes(16);

            using (StreamWriter sw = new StreamWriter(KeyFile))
            {
                sw.WriteLine("RC4:" + Convert.ToBase64String(RC4Key));
                sw.WriteLine("XTEA:" + Convert.ToBase64String(XTEAKey));
            }
        }

        public static byte[] GenerateRandomBytes(int length)
        {
            byte[] randomBytes = new byte[length];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return randomBytes;
        }
    }
}