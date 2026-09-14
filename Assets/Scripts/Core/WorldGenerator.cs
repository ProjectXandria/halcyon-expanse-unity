namespace Halcyon.Core
{
    public enum BiomeType { Temperate, Volcanic, River, Void, Marsh, Industrial, Crystal, Barren, Reef }

    public readonly struct Rgb
    {
        public readonly float R, G, B;
        public Rgb(float r, float g, float b) { R = r; G = g; B = b; }
        public static Rgb Lerp(Rgb a, Rgb b, float t)
        {
            return new Rgb(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t);
        }
    }

    struct Palette
    {
        public Rgb Low, High, Rock, Dirt;
        public Palette(Rgb lo, Rgb hi, Rgb rock, Rgb dirt) { Low = lo; High = hi; Rock = rock; Dirt = dirt; }
    }

    /// <summary>Ports the Godot TerrainBuilder math: heights, moisture, biome ground tint. Pure C#.</summary>
    public class WorldGenerator
    {
        const float HeightFrequency = 0.018f;
        const float MoistureFrequency = 0.05f;
        readonly float heightAmp;
        readonly int moistureSeed;

        static readonly Palette[] Palettes =
        {
            new Palette(new Rgb(0.18f,0.40f,0.14f), new Rgb(0.30f,0.50f,0.20f), new Rgb(0.40f,0.38f,0.35f), new Rgb(0.35f,0.30f,0.20f)),
            new Palette(new Rgb(0.12f,0.09f,0.09f), new Rgb(0.25f,0.14f,0.10f), new Rgb(0.20f,0.16f,0.15f), new Rgb(0.50f,0.16f,0.05f)),
            new Palette(new Rgb(0.16f,0.38f,0.20f), new Rgb(0.25f,0.50f,0.35f), new Rgb(0.38f,0.40f,0.42f), new Rgb(0.30f,0.32f,0.22f)),
            new Palette(new Rgb(0.07f,0.05f,0.12f), new Rgb(0.14f,0.09f,0.22f), new Rgb(0.16f,0.12f,0.25f), new Rgb(0.20f,0.08f,0.30f)),
            new Palette(new Rgb(0.14f,0.26f,0.14f), new Rgb(0.22f,0.34f,0.18f), new Rgb(0.30f,0.32f,0.28f), new Rgb(0.24f,0.26f,0.16f)),
            new Palette(new Rgb(0.22f,0.20f,0.19f), new Rgb(0.30f,0.28f,0.26f), new Rgb(0.35f,0.34f,0.36f), new Rgb(0.32f,0.24f,0.16f)),
            new Palette(new Rgb(0.14f,0.08f,0.24f), new Rgb(0.22f,0.12f,0.36f), new Rgb(0.26f,0.16f,0.40f), new Rgb(0.30f,0.14f,0.42f)),
            new Palette(new Rgb(0.32f,0.28f,0.22f), new Rgb(0.42f,0.38f,0.30f), new Rgb(0.45f,0.42f,0.38f), new Rgb(0.38f,0.30f,0.22f)),
            new Palette(new Rgb(0.14f,0.34f,0.34f), new Rgb(0.20f,0.44f,0.40f), new Rgb(0.34f,0.40f,0.42f), new Rgb(0.30f,0.34f,0.26f)),
        };

        public WorldGenerator(int seed, float amp)
        {
            ValueNoise.Seed = seed;
            heightAmp = amp;
            moistureSeed = seed * 7 + 13;
        }

        public float HeightAt(float x, float z)
        {
            float h = ValueNoise.Fbm(x, z, HeightFrequency, 3) * heightAmp;
            float d = (float)System.Math.Sqrt(x * x + z * z);
            float flat = Clamp01((d - 8f) / 30f);
            return h * flat;
        }

        public Rgb GroundColor(BiomeType biome, float x, float z, float y, float normalY)
        {
            Palette p = Palettes[(int)biome];
            int keep = ValueNoise.Seed;
            ValueNoise.Seed = moistureSeed;
            float mst = ValueNoise.Fbm(x, z, MoistureFrequency, 2) * 0.5f + 0.5f;
            ValueNoise.Seed = keep;

            Rgb c = Rgb.Lerp(p.Low, p.High, Clamp01(y / heightAmp * 0.5f + 0.5f));
            if (mst > 0.62f) c = Rgb.Lerp(c, p.Dirt, (mst - 0.62f) * 2f);
            if (normalY < 0.82f) c = p.Rock;
            return c;
        }

        static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }
    }
}
