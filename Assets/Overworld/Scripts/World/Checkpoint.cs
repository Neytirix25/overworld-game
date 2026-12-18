using UnityEngine;

namespace Overworld
{
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        void Reset() { GetComponent<Collider2D>().isTrigger = true; }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null) return;
            if (RespawnManager.Instance != null && RespawnManager.Instance.SetCheckpoint(transform.position))
                DebugHud.Toast("Checkpoint", transform.position);
        }
    }
}
