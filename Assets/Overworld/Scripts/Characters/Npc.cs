using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>A talkable character. Pair with MindReadable and CompelTarget. A dialogue system comes later.</summary>
    public class Npc : MonoBehaviour
    {
        public string displayName = "Villager";
        [TextArea] public List<string> lines = new List<string> { "Good day." };
        int next;

        public void Talk()
        {
            if (lines.Count == 0) return;
            DebugHud.ShowThought(displayName, lines[next % lines.Count], false);
            next++;
        }
    }
}
