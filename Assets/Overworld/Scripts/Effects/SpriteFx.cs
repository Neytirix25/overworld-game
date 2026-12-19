using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Plays a strip of effect frames once and removes itself. The frames come from the
    /// Fx strips in Art/Fx (see ART_SPEC.md), cut by Build Everything into the GameDatabase.
    /// </summary>
    public class SpriteFx : MonoBehaviour
    {
        Sprite[] frames;
        float fps;
        float start;
        SpriteRenderer sr;
        Transform follow;
        Vector3 offset;

        /// <summary>A weapon swing, drawn for a swing to the right and turned to face <paramref name="dir"/>.</summary>
        public static void SwordArc(Vector2 at, Vector2 dir, float duration)
        {
            var db = GameDatabase.Get;
            if (db == null) return;
            float angle = 0; bool flip = false;
            if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.y)) flip = dir.x < 0;
            else angle = dir.y > 0 ? 90f : -90f;
            Play(db.swordArc, at, duration, angle, flip);
        }

        public static void HitSpark(Vector2 at) { var db = GameDatabase.Get; if (db != null) Play(db.hitSpark, at, 0.2f); }

        public static void PsionicCast(Vector2 at, Vector2 dir)
        {
            var db = GameDatabase.Get;
            if (db != null) Play(db.psionicCast, at + dir * 0.3f, 0.35f, 0, dir.x < -0.01f);
        }

        public static void PlaneShift(Transform who)
        {
            var db = GameDatabase.Get;
            if (db == null || who == null) return;
            var fx = Play(db.planeShift, Chest(who), 0.5f);
            if (fx != null) { fx.follow = who; fx.offset = fx.transform.position - who.position; }
        }

        /// <summary>About chest height on a 56 to 64 px character standing on <paramref name="t"/>.</summary>
        public static Vector2 Chest(Transform t) => (Vector2)t.position + Vector2.up * 0.9f;

        /// <summary>Shows <paramref name="frames"/> once over <paramref name="duration"/> seconds. Does nothing without frames.</summary>
        public static SpriteFx Play(Sprite[] frames, Vector2 at, float duration, float angle = 0, bool flipX = false)
        {
            if (frames == null || frames.Length == 0 || frames[0] == null) return null;
            var go = new GameObject("Fx");
            go.transform.position = at;
            go.transform.rotation = Quaternion.Euler(0, 0, angle);
            var fx = go.AddComponent<SpriteFx>();
            fx.sr = go.AddComponent<SpriteRenderer>();
            var db = GameDatabase.Get;
            if (db != null && db.fxMaterial != null) fx.sr.sharedMaterial = db.fxMaterial;
            fx.sr.sortingLayerName = "Overhead";
            fx.sr.flipX = flipX;
            fx.sr.sprite = frames[0];
            fx.frames = frames;
            fx.fps = frames.Length / Mathf.Max(0.05f, duration);
            fx.start = Time.time;
            return fx;
        }

        void Update()
        {
            int i = Mathf.FloorToInt((Time.time - start) * fps);
            if (i >= frames.Length) { Destroy(gameObject); return; }
            sr.sprite = frames[i];
        }

        void LateUpdate()
        {
            if (follow != null) transform.position = follow.position + offset;
        }
    }
}
