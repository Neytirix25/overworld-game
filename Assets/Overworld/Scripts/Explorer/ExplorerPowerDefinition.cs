using UnityEngine;

namespace Overworld
{
    public enum ExplorerKind { MindReading, Telekinesis, Project, Compel, Other }

    /// <summary>
    /// Utility powers on the separate utility bar. The doc plans 6-8 of these; four exist so far
    /// (OPEN: the rest, and whether Levitate belongs here instead of in combat).
    /// </summary>
    [CreateAssetMenu(menuName = "Overworld/Powers/Explorer Power", fileName = "ExplorerPower")]
    public class ExplorerPowerDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        public ExplorerKind kind;
        [TextArea] public string description;
        public Sprite icon;
        public int maxRank = 4;
        [Tooltip("Optional hotkey, as an Input System path such as <Keyboard>/r. Leave empty for none.")]
        public string optionalHotkey;
    }
}
