using System.Collections;
using UnityEngine;

namespace Overworld
{
    public enum CompelDetection
    {
        /// <summary>Never realizes it.</summary>
        Never,
        /// <summary>Notices once the first use wears off (the Professor, the Princess).</summary>
        NoticesFirstUse,
        /// <summary>Overlooks one use, notices the next.</summary>
        OverlooksFirstUse
    }

    /// <summary>
    /// Compel forces a dialogue outcome where one is available. Detection can permanently close a
    /// relationship path (e.g. ends a romance questline).
    /// </summary>
    public class CompelTarget : MonoBehaviour
    {
        public string displayName = "Stranger";
        [Tooltip("Set by the dialogue system when a compel option is on offer. On for the demo.")]
        public bool compelAvailable = true;
        public CompelDetection detection = CompelDetection.Never;
        [Tooltip("How long the compulsion lasts before they can notice.")]
        public float effectDuration = 8f;
        [Tooltip("Outcome flag the forced dialogue sets, e.g. Gate_Opened.")]
        public string outcomeFlag;
        [Tooltip("Set when they notice, e.g. Romance_Professor_Closed.")]
        public string detectedFlag;
        [TextArea] public string compelledLine = "...Yes. Of course. Whatever you say.";
        [TextArea] public string detectedLine = "You were in my head. Don't ever speak to me again.";

        int uses;
        public bool Detected { get; private set; }

        public bool TryCompel(int rank, out string line)
        {
            line = null;
            if (!compelAvailable || Detected) { line = Detected ? $"{displayName} won't let you near their mind again." : null; return false; }
            uses++;
            StoryFlags.Set(outcomeFlag);
            line = compelledLine;
            bool willNotice = detection == CompelDetection.NoticesFirstUse || (detection == CompelDetection.OverlooksFirstUse && uses >= 2);
            if (willNotice) StartCoroutine(NoticeLater());
            return true;
        }

        IEnumerator NoticeLater()
        {
            yield return new WaitForSeconds(effectDuration);
            Detected = true;
            StoryFlags.Set(detectedFlag);
            DebugHud.ShowThought(displayName, detectedLine);
        }
    }
}
