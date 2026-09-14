using UnityEngine;

namespace Halcyon.Core
{
    /// <summary>Builds the entire scene at runtime: no .unity scenes or prefabs needed in the repo.</summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Spawn()
        {
            Application.targetFrameRate = 60;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.60f, 0.65f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.40f, 0.50f, 0.60f);
            RenderSettings.fogDensity = 0.0045f;

            GameObject sunGo = new GameObject("Sun");
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.95f, 0.85f);
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject terrainGo = new GameObject("Terrain");
            Gameplay.TerrainBuilder terrain = terrainGo.AddComponent<Gameplay.TerrainBuilder>();
            terrain.biome = BiomeType.Temperate;
            terrain.seed = 1337;
            terrain.Build();

            GameObject playerGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerGo.name = "Player";
            Collider col = playerGo.GetComponent<Collider>();
            if (col != null) { col.enabled = false; Object.Destroy(col); }
            CharacterController cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            playerGo.AddComponent<Gameplay.PlayerController>();
            playerGo.transform.position = new Vector3(0f, terrain.HeightAt(0f, 0f) + 1.2f, 0f);

            GameObject camGo = new GameObject("Main Camera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            camGo.AddComponent<Gameplay.TopDownCamera>().target = playerGo.transform;
            camGo.transform.position = playerGo.transform.position + new Vector3(0f, 9f, -6.5f);
        }
    }
}
