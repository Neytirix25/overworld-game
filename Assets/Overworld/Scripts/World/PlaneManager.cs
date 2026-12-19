using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Overworld
{
    /// <summary>
    /// Real kingdom vs Astral Plane. Each plane has its own tiles and palette; this also swaps the
    /// global 2D light and blends in an astral color-grade volume so the two read differently at a glance.
    /// </summary>
    public class PlaneManager : MonoBehaviour
    {
        public static PlaneManager Instance { get; private set; }
        public static WorldPlane CurrentPlane => Instance != null ? Instance.current : WorldPlane.Real;

        public Light2D globalLight;
        public Color realLightColor = Color.white;
        public float realLightIntensity = 1f;
        public Color astralLightColor = new Color(0.92f, 0.9f, 1f);
        public float astralLightIntensity = 1f;
        public Volume astralVolume;
        public GameObject astralParticles;
        public float blendSpeed = 4f;

        WorldPlane current = WorldPlane.Real;
        public event Action<WorldPlane> PlaneChanged;

        void Awake() { Instance = this; }

        public void SetPlane(WorldPlane plane)
        {
            if (plane == current) return;
            current = plane;
            if (astralParticles != null) astralParticles.SetActive(plane == WorldPlane.Astral);
            var player = FindFirstObjectByType<PlayerController>();
            if (player != null) SpriteFx.PlaneShift(player.transform);
            PlaneChanged?.Invoke(plane);
        }

        void Update()
        {
            float t = current == WorldPlane.Astral ? 1f : 0f;
            if (astralVolume != null) astralVolume.weight = Mathf.MoveTowards(astralVolume.weight, t, blendSpeed * Time.deltaTime);
            if (globalLight != null)
            {
                float w = astralVolume != null ? astralVolume.weight : t;
                globalLight.color = Color.Lerp(realLightColor, astralLightColor, w);
                globalLight.intensity = Mathf.Lerp(realLightIntensity, astralLightIntensity, w);
            }
        }
    }
}
