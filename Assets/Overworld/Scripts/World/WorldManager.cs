using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Tracks which section the player is in, switches the section camera (Cinemachine blends between them,
    /// so walking across an edge scrolls smoothly), asks the EncounterDirector to roll, and handles teleports.
    /// </summary>
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager Instance { get; private set; }

        public MapSection startingSection;
        public CinemachineBrain brain;

        readonly List<MapSection> overlapping = new List<MapSection>();
        public MapSection Current { get; private set; }
        bool cutNext;

        void Awake()
        {
            Instance = this;
            if (brain == null && Camera.main != null) brain = Camera.main.GetComponent<CinemachineBrain>();
        }

        void Start()
        {
            if (Current == null && startingSection != null)
            {
                cutNext = true;
                SetCurrent(startingSection, false);
            }
        }

        public void PlayerEntered(MapSection s)
        {
            if (!overlapping.Contains(s)) overlapping.Add(s);
            if (s != Current) SetCurrent(s, true);
        }

        public void PlayerExited(MapSection s)
        {
            overlapping.Remove(s);
            if (s != Current) { s.ClearEncounters(); return; }
            if (overlapping.Count > 0) SetCurrent(overlapping[overlapping.Count - 1], true);
        }

        void SetCurrent(MapSection s, bool rollEncounter)
        {
            var previous = Current;
            Current = s;
            if (previous != null && previous.sectionCamera != null) previous.sectionCamera.enabled = false;

            CinemachineBlendDefinition savedBlend = default;
            if (cutNext && brain != null)
            {
                savedBlend = brain.DefaultBlend;
                brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            }
            if (s.sectionCamera != null) s.sectionCamera.enabled = true;
            if (cutNext && brain != null) StartCoroutine(RestoreBlend(savedBlend));
            cutNext = false;

            if (previous != null && !overlapping.Contains(previous)) previous.ClearEncounters();
            if (PlaneManager.Instance != null) PlaneManager.Instance.SetPlane(s.plane);
            RespawnManager.Instance?.SetAreaStart(s);

            var player = PlayerController.Instance;
            if (rollEncounter && player != null && EncounterDirector.Instance != null)
                EncounterDirector.Instance.OnSectionEntered(s, player.transform);
        }

        System.Collections.IEnumerator RestoreBlend(CinemachineBlendDefinition blend)
        {
            yield return null;
            yield return null;
            brain.DefaultBlend = blend;
        }

        /// <summary>Moves the player instantly (rifts, respawns) with a camera cut instead of a scroll.</summary>
        public void Teleport(Vector2 position)
        {
            var player = PlayerController.Instance;
            if (player == null) return;
            cutNext = true;
            var body = player.GetComponent<CharacterBody>();
            body.Stop();
            body.Rigidbody.position = position;
            player.transform.position = position;
            DebugHud.Fade(0.35f);
            StartCoroutine(ClearCutFlag());
        }

        System.Collections.IEnumerator ClearCutFlag()
        {
            yield return new WaitForSeconds(0.25f); // a teleport within the same section shouldn't make the next walk cut
            cutNext = false;
        }
    }
}
