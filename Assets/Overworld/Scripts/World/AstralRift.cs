using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// A crossing between the kingdom and the Astral Plane at a place of psionic importance.
    /// Walk in to cross. (Astral Shaping powers can replace or add to this later.)
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AstralRift : MonoBehaviour
    {
        public Transform destination;
        public float reuseDelay = 1.5f;
        static float readyAt;

        void Reset() { GetComponent<Collider2D>().isTrigger = true; }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (destination == null || Time.time < readyAt) return;
            if (other.GetComponentInParent<PlayerController>() == null) return;
            readyAt = Time.time + reuseDelay;
            WorldManager.Instance?.Teleport(destination.position);
        }
    }
}
