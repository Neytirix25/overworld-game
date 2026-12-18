using UnityEngine;

namespace Overworld
{
    /// <summary>On death, the player picks the last checkpoint or the start of the area. No other penalty.</summary>
    public class RespawnManager : MonoBehaviour
    {
        public static RespawnManager Instance { get; private set; }

        Vector2? checkpoint;
        Vector2? areaStart;
        string areaName = "";

        public bool AwaitingChoice { get; private set; }
        public bool HasCheckpoint => checkpoint.HasValue;
        public string AreaName => areaName;

        void Awake() { Instance = this; }

        void Start()
        {
            var p = PlayerController.Instance;
            if (p != null) p.GetComponent<Health>().Died += _ => AwaitingChoice = true;
        }

        public bool SetCheckpoint(Vector2 pos)
        {
            bool isNew = !checkpoint.HasValue || Vector2.Distance(checkpoint.Value, pos) > 0.5f;
            checkpoint = pos;
            return isNew;
        }

        public void SetAreaStart(MapSection s)
        {
            areaName = s.displayName;
            areaStart = s.areaStart != null ? (Vector2)s.areaStart.position : (Vector2)s.Bounds.bounds.center;
        }

        public void RespawnAtCheckpoint() => Respawn(checkpoint ?? areaStart ?? Vector2.zero);
        public void RespawnAtAreaStart() => Respawn(areaStart ?? checkpoint ?? Vector2.zero);

        void Respawn(Vector2 at)
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            AwaitingChoice = false;
            WorldManager.Instance?.Teleport(at);
            p.GetComponent<Health>().ResetFull();
            p.GetComponent<Stamina>()?.Refill();
            p.GetComponent<TelekinesisGrab>()?.Release();
        }
    }
}
