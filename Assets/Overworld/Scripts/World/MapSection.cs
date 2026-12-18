using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// One connected map section. Its trigger polygon is both how the game knows the player arrived
    /// (the moment to check for an encounter) and the edge the section's camera stops at.
    /// </summary>
    [RequireComponent(typeof(PolygonCollider2D))]
    public class MapSection : MonoBehaviour
    {
        public string displayName = "Section";
        public ZoneDefinition zone;
        public WorldPlane plane = WorldPlane.Real;
        public bool suppressEncounters;
        [Tooltip("The Cinemachine camera for this section, confined to this polygon. Only one is enabled at a time.")]
        public Behaviour sectionCamera;
        [Tooltip("'Start of the area' respawn point.")]
        public Transform areaStart;
        public List<Transform> spawnPoints = new List<Transform>();

        PolygonCollider2D bounds;
        Transform encounterContainer;

        public PolygonCollider2D Bounds => bounds;

        public Transform EncounterContainer
        {
            get
            {
                if (encounterContainer == null)
                {
                    encounterContainer = new GameObject("Encounters").transform;
                    encounterContainer.SetParent(transform, false);
                }
                return encounterContainer;
            }
        }

        void Awake()
        {
            bounds = GetComponent<PolygonCollider2D>();
            bounds.isTrigger = true;
            if (sectionCamera != null) sectionCamera.enabled = false;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponentInParent<PlayerController>();
            if (p != null && WorldManager.Instance != null) WorldManager.Instance.PlayerEntered(this);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var p = other.GetComponentInParent<PlayerController>();
            if (p != null && WorldManager.Instance != null) WorldManager.Instance.PlayerExited(this);
        }

        public bool Contains(Vector2 point) => bounds != null && bounds.OverlapPoint(point);

        public Vector2 PickSpawnPoint(Vector2 playerPos, float minDistance)
        {
            var far = new List<Transform>();
            foreach (var s in spawnPoints) if (s != null && Vector2.Distance(s.position, playerPos) >= minDistance) far.Add(s);
            if (far.Count > 0) return far[Random.Range(0, far.Count)].position;
            if (spawnPoints.Count > 0) return spawnPoints[Random.Range(0, spawnPoints.Count)].position;
            return bounds.bounds.center;
        }

        /// <summary>Encounter parties don't persist: next visit rolls again or finds the usual inhabitants.</summary>
        public void ClearEncounters()
        {
            if (encounterContainer == null) return;
            for (int i = encounterContainer.childCount - 1; i >= 0; i--) Destroy(encounterContainer.GetChild(i).gameObject);
        }
    }
}
