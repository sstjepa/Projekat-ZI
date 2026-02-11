using System.Net;
using System.Text;

namespace Projekat_ZI
{
    public static class BlakeLegacy
    {
        
        private static readonly uint[] IV = {
            0x6A09E667, 0xBB67AE85, 0x3C6EF372, 0xA54FF53A,
            0x510E527F, 0x9B05688C, 0x1F83D9AB, 0x5BE0CD19
        };

        private static readonly uint[] C = {
            0x243F6A88, 0x85A308D3, 0x13198A2E, 0x03707344,
            0xA4093822, 0x299F31D0, 0x082EFA98, 0xEC4E6C89,
            0x452821E6, 0x38D01377, 0xBE5466CF, 0x34E90C6C,
            0xC0AC29B7, 0xC97C50DD, 0x3F84D5B5, 0xB5470917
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

        private static void G(uint[] v, int a, int b, int c, int d, int r, int i, uint[] m)
        {
            int p1 = Sigma[r % 10, 2 * i];
            int p2 = Sigma[r % 10, 2 * i + 1];

            uint mc1 = m[p1] ^ C[p2];
            uint mc2 = m[p2] ^ C[p1];

            v[a] = v[a] + v[b] + mc1;
            v[d] = RotateRight(v[d] ^ v[a], 16);
            v[c] = v[c] + v[d];
            v[b] = RotateRight(v[b] ^ v[c], 12);
            v[a] = v[a] + v[b] + mc2;
            v[d] = RotateRight(v[d] ^ v[a], 8);
            v[c] = v[c] + v[d];
            v[b] = RotateRight(v[b] ^ v[c], 7);
        }

        public static string ComputeHash(byte[] data)
        {
            uint[] h = new uint[8];
            Array.Copy(IV, h, 8);

            long bitLength = data.Length * 8L;
            int paddingLen = (int)(448 - (bitLength + 1) % 512);
            if (paddingLen < 0) paddingLen += 512;

            int totalLen = data.Length + 1 + paddingLen / 8 + 8;
            byte[] paddedData = new byte[totalLen];

            Array.Copy(data, paddedData, data.Length);
            paddedData[data.Length] = 0x80;

            byte[] lenBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(bitLength));
            Array.Copy(lenBytes, 0, paddedData, totalLen - 8, 8);

            uint[] v = new uint[16];
            uint[] m = new uint[16];
            ulong counter = 0;

            for (int offset = 0; offset < paddedData.Length; offset += 64)
            {
                for (int i = 0; i < 16; i++)
                {
                    m[i] = (uint)((paddedData[offset + i * 4] << 24) |
                                  (paddedData[offset + i * 4 + 1] << 16) |
                                  (paddedData[offset + i * 4 + 2] << 8) |
                                  (paddedData[offset + i * 4 + 3]));
                }

                counter += 512;
                Array.Copy(h, 0, v, 0, 8);
                Array.Copy(IV, 0, v, 8, 8);

                uint s0 = (uint)(counter & 0xFFFFFFFF);
                uint s1 = (uint)(counter >> 32);       
                                                        

                v[12] ^= s0;
                v[13] ^= s1;

                for (int r = 0; r < 14; r++)
                {
                    G(v, 0, 4, 8, 12, r, 0, m);
                    G(v, 1, 5, 9, 13, r, 1, m);
                    G(v, 2, 6, 10, 14, r, 2, m);
                    G(v, 3, 7, 11, 15, r, 3, m);
                    G(v, 0, 5, 10, 15, r, 4, m);
                    G(v, 1, 6, 11, 12, r, 5, m);
                    G(v, 2, 7, 8, 13, r, 6, m);
                    G(v, 3, 4, 9, 14, r, 7, m);
                }

                for (int i = 0; i < 8; i++)
                {
                    h[i] ^= v[i] ^ v[i + 8];
                }
            }

            StringBuilder sb = new StringBuilder();
            foreach (uint val in h)
            {
                byte[] b = BitConverter.GetBytes(val);
                if (BitConverter.IsLittleEndian) Array.Reverse(b);
                sb.Append(BitConverter.ToString(b).Replace("-", "").ToLower());
            }
            return sb.ToString();
        }
    }
}