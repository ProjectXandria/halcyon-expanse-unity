using System;

namespace Halcyon.Core
{
    /// <summary>Deterministic seeded 2D value noise in [-1, 1]. Pure C#: no engine deps.</summary>
    public static class ValueNoise
    {
        public static int Seed;

        static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)Seed * 1013904223u;
                h = h * 374761393u + (uint)x * 668265263u;
                h = (h ^ (h >> 13)) * 1274126177u;
                h = h * 2246822519u + (uint)y * 3266489917u;
                h = h ^ (h >> 16);
                return (h & 0x00FFFFFFu) / 16777215f;
            }
        }

        static float Smooth(float t) { return t * t * (3f - 2f * t); }
        static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

        public static float Noise2(float x, float y)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = Smooth(x - x0), fy = Smooth(y - y0);
            float v00 = Hash(x0, y0), v10 = Hash(x0 + 1, y0);
            float v01 = Hash(x0, y0 + 1), v11 = Hash(x0 + 1, y0 + 1);
            return Lerp(Lerp(v00, v10, fx), Lerp(v01, v11, fx), fy) * 2f - 1f;
        }

        public static float Fbm(float x, float z, float frequency, int octaves)
        {
            float sum = 0f, amp = 1f, total = 0f, freq = frequency;
            for (int i = 0; i < octaves; i++)
            {
                sum += Noise2(x * freq, z * freq) * amp;
                total += amp;
                amp *= 0.5f;
                freq *= 2f;
            }
            return sum / total;
        }
    }
}
