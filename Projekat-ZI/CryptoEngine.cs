namespace Projekat_ZI
{
    public static class CryptoEngine
    {
        // ==========================================
        // 1. RC4 IMPLEMENTACIJA
        // ==========================================

        public static byte[] RC4_EncryptDecrypt(byte[] input, byte[] key)
        {
            int[] S = new int[256];
            for (int i = 0; i < 256; i++) S[i] = i;

            int j = 0;
            for (int i = 0; i < 256; i++)
            {
                j = (j + S[i] + key[i % key.Length]) % 256;
                int temp = S[i];
                S[i] = S[j];
                S[j] = temp;
            }

            byte[] result = new byte[input.Length];
            int a = 0;
            int b = 0;

            for (int k = 0; k < input.Length; k++)
            {
                a = (a + 1) % 256;
                b = (b + S[a]) % 256;

                int temp = S[a];
                S[a] = S[b];
                S[b] = temp;

                int keyStreamByte = S[(S[a] + S[b]) % 256];

                result[k] = (byte)(input[k] ^ keyStreamByte);
            }

            return result;
        }

        // ==========================================
        // 2. XTEA IMPLEMENTACIJA
        // ==========================================

        private const uint DELTA = 0x9E3779B9;

        private static void XTEA_EncryptBlock(uint num_rounds, uint[] v, uint[] key)
        {
            uint v0 = v[0], v1 = v[1];
            uint sum = 0;
            for (int i = 0; i < num_rounds; i++)
            {
                v0 += (((v1 << 4) ^ (v1 >> 5)) + v1) ^ (sum + key[sum & 3]);
                sum += DELTA;
                v1 += (((v0 << 4) ^ (v0 >> 5)) + v0) ^ (sum + key[(sum >> 11) & 3]);
            }
            v[0] = v0;
            v[1] = v1;
        }

        private static void XTEA_DecryptBlock(uint num_rounds, uint[] v, uint[] key)
        {
            uint v0 = v[0], v1 = v[1];
            uint sum = DELTA * num_rounds;
            for (int i = 0; i < num_rounds; i++)
            {
                v1 -= (((v0 << 4) ^ (v0 >> 5)) + v0) ^ (sum + key[(sum >> 11) & 3]);
                sum -= DELTA;
                v0 -= (((v1 << 4) ^ (v1 >> 5)) + v1) ^ (sum + key[sum & 3]);
            }
            v[0] = v0;
            v[1] = v1;
        }

        private static uint[] BytesToUInts(byte[] bytes)
        {
            uint[] uints = new uint[bytes.Length / 4];
            for (int i = 0; i < uints.Length; i++)
                uints[i] = BitConverter.ToUInt32(bytes, i * 4);
            return uints;
        }

        private static byte[] UIntsToBytes(uint[] uints)
        {
            List<byte> bytes = new List<byte>();
            foreach (uint u in uints) bytes.AddRange(BitConverter.GetBytes(u));
            return bytes.ToArray();
        }

        // ==========================================
        // 3. CBC & PKCS7 (ZA XTEA)
        // ==========================================

        private static byte[] AddPadding(byte[] input)
        {
            int blockSize = 8;
            int paddingLength = blockSize - (input.Length % blockSize);
            byte[] padded = new byte[input.Length + paddingLength];
            Array.Copy(input, padded, input.Length);
            for (int i = input.Length; i < padded.Length; i++)
            {
                padded[i] = (byte)paddingLength;
            }
            return padded;
        }

        private static byte[] RemovePadding(byte[] input)
        {
            if (input.Length == 0) return input;
            int paddingLength = input[input.Length - 1];
            if (paddingLength < 1 || paddingLength > 8) return input;

            byte[] unpadded = new byte[input.Length - paddingLength];
            Array.Copy(input, unpadded, unpadded.Length);
            return unpadded;
        }

        public static byte[] XTEA_CBC_Encrypt(byte[] data, byte[] keyBytes, byte[] iv)
        {
            uint[] key = new uint[4];
            for (int i = 0; i < 4; i++) key[i] = BitConverter.ToUInt32(keyBytes, i * 4);

            byte[] paddedData = AddPadding(data);
            byte[] encryptedData = new byte[paddedData.Length];

            byte[] previousBlock = new byte[8];
            Array.Copy(iv, previousBlock, 8);

            for (int i = 0; i < paddedData.Length; i += 8)
            {
                byte[] currentBlock = new byte[8];
                Array.Copy(paddedData, i, currentBlock, 0, 8);

                for (int j = 0; j < 8; j++) currentBlock[j] ^= previousBlock[j];

                uint[] v = BytesToUInts(currentBlock);
                XTEA_EncryptBlock(32, v, key);
                byte[] encryptedBlock = UIntsToBytes(v);

                Array.Copy(encryptedBlock, 0, encryptedData, i, 8);
                previousBlock = encryptedBlock;
            }
            return encryptedData;
        }

        public static byte[] XTEA_CBC_Decrypt(byte[] data, byte[] keyBytes, byte[] iv)
        {
            uint[] key = new uint[4];
            for (int i = 0; i < 4; i++) key[i] = BitConverter.ToUInt32(keyBytes, i * 4);

            byte[] decryptedData = new byte[data.Length];
            byte[] previousBlock = new byte[8];
            Array.Copy(iv, previousBlock, 8);

            for (int i = 0; i < data.Length; i += 8)
            {
                byte[] currentBlock = new byte[8];
                Array.Copy(data, i, currentBlock, 0, 8);

                uint[] v = BytesToUInts(currentBlock);
                XTEA_DecryptBlock(32, v, key);
                byte[] xteaOut = UIntsToBytes(v);

                for (int j = 0; j < 8; j++) xteaOut[j] ^= previousBlock[j];

                Array.Copy(xteaOut, 0, decryptedData, i, 8);
                previousBlock = currentBlock;
            }

            return RemovePadding(decryptedData);
        }
    }
}