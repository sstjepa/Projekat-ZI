using System;
using System.Text;

namespace Projekat_ZI
{
    public static class Blake2s
    {
        private static readonly uint[] IV = {
            0x6A09E667, 0xBB67AE85, 0x3C6EF372, 0xA54FF53A,
            0x510E527F, 0x9B05688C, 0x1F83D9AB, 0x5BE0CD19
        };

        private static readonly byte[,] Sigma = {
            {0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15},
            {14, 10, 4, 8, 9, 15, 13, 6, 1, 12, 0, 2, 11, 7, 5, 3},
            {11, 8, 12, 0, 5, 2, 15, 13, 10, 14, 3, 6, 7, 1, 9, 4},
            {7, 9, 3, 1, 13, 12, 11, 14, 2, 6, 5, 10, 4, 0, 15, 8},
            {9, 0, 5, 7, 2, 4, 10, 15, 14, 1, 11, 12, 6, 8, 3, 13},
            {2, 12, 6, 10, 0, 11, 8, 3, 4, 13, 7, 5, 15, 14, 1, 9},
            {12, 5, 1, 15, 14, 13, 4, 10, 0, 7, 6, 3, 9, 2, 8, 11},
            {13, 11, 7, 14, 12, 1, 3, 9, 5, 0, 15, 4, 8, 6, 2, 10},
            {6, 15, 14, 9, 11, 3, 0, 8, 12, 2, 13, 7, 1, 4, 10, 5},
            {10, 2, 8, 4, 7, 6, 1, 5, 15, 11, 9, 14, 3, 12, 13, 0}
        };

        private static uint RotateRight(uint value, int count)
        {
            return (value >> count) | (value << (32 - count));
        }

        private static void G(uint[] v, int a, int b, int c, int d, uint x, uint y)
        {
            v[a] = v[a] + v[b] + x;
            v[d] = RotateRight(v[d] ^ v[a], 16);
            v[c] = v[c] + v[d];
            v[b] = RotateRight(v[b] ^ v[c], 12);
            v[a] = v[a] + v[b] + y;
            v[d] = RotateRight(v[d] ^ v[a], 8);
            v[c] = v[c] + v[d];
            v[b] = RotateRight(v[b] ^ v[c], 7);
        }

        public static string ComputeHash(byte[] data)
        {
            uint[] h = new uint[8];
            Array.Copy(IV, h, 8);

            h[0] ^= 0x01010020;

            int length = data.Length;
            int blockCount = length / 64;
            int remainder = length % 64;

            for (int i = 0; i < blockCount; i++)
            {
                byte[] block = new byte[64];
                Array.Copy(data, i * 64, block, 0, 64);
                Compress(h, block, (ulong)((i + 1) * 64), false);
            }

            byte[] lastBlock = new byte[64];
            if (remainder > 0) Array.Copy(data, blockCount * 64, lastBlock, 0, remainder);
            Compress(h, lastBlock, (ulong)length, true);

            StringBuilder sb = new StringBuilder();
            foreach (uint val in h)
            {
                sb.Append(BitConverter.ToString(BitConverter.GetBytes(val)).Replace("-", "").ToLower());
            }
            return sb.ToString();
        }

        private static void Compress(uint[] h, byte[] chunk, ulong totalBytes, bool isLast)
        {
            uint[] v = new uint[16];
            uint[] m = new uint[16];

            for (int i = 0; i < 16; i++) m[i] = BitConverter.ToUInt32(chunk, i * 4);

            Array.Copy(h, 0, v, 0, 8);
            Array.Copy(IV, 0, v, 8, 8);

            v[12] ^= (uint)totalBytes;
            v[13] ^= (uint)(totalBytes >> 32);

            if (isLast) v[14] = ~v[14];

            for (int i = 0; i < 10; i++)
            {
                byte[] s = new byte[16];
                for (int k = 0; k < 16; k++) s[k] = Sigma[i, k];

                G(v, 0, 4, 8, 12, m[s[0]], m[s[1]]);
                G(v, 1, 5, 9, 13, m[s[2]], m[s[3]]);
                G(v, 2, 6, 10, 14, m[s[4]], m[s[5]]);
                G(v, 3, 7, 11, 15, m[s[6]], m[s[7]]);

                G(v, 0, 5, 10, 15, m[s[8]], m[s[9]]);
                G(v, 1, 6, 11, 12, m[s[10]], m[s[11]]);
                G(v, 2, 7, 8, 13, m[s[12]], m[s[13]]);
                G(v, 3, 4, 9, 14, m[s[14]], m[s[15]]);
            }

            for (int i = 0; i < 8; i++)
            {
                h[i] ^= v[i] ^ v[i + 8];
            }
        }
    }
}