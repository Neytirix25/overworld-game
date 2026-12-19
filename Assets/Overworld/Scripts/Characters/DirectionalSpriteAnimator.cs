using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// Plays 4-direction sprite flipbooks from a SpriteAnimationSet: walking or running while moving,
    /// and one-shot states (attack, dodge, hurt, cast) when combat code asks for them.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class DirectionalSpriteAnimator : MonoBehaviour
    {
        public SpriteAnimationSet animationSet;
        [Tooltip("Optional child renderer. Defaults to this object's SpriteRenderer.")]
        public SpriteRenderer target;
        [Tooltip("At or above this speed (tiles per second) a character with a run sheet plays it instead of walking. The player's full speed is 5.")]
        public float runFromSpeed = 3.5f;

        CharacterBody body;
        AnimState oneShot;
        float oneShotUntil;
        float oneShotStart;
        DirectionalClip lastClip;
        float clipStart;

        void Awake()
        {
            if (target == null) target = GetComponent<SpriteRenderer>();
            body = GetComponentInParent<CharacterBody>();
            health = GetComponentInParent<Health>();
            if (health != null) health.Damaged += OnDamaged;
        }

        Health health;

        void OnDestroy() { if (health != null) health.Damaged -= OnDamaged; }

        // A hit flinch, when the character's art has a hurt animation; attacks and casts aren't cut short.
        void OnDamaged(DamageInfo info, float amount)
        {
            if (animationSet == null || !animationSet.Has(AnimState.Hurt) || amount <= 0) return;
            if (Time.time < oneShotUntil && (oneShot == AnimState.Attack || oneShot == AnimState.Cast)) return;
            PlayOneShot(AnimState.Hurt, 0.25f);
        }

        public void PlayOneShot(AnimState state, float duration)
        {
            oneShot = state;
            oneShotStart = Time.time;
            oneShotUntil = Time.time + duration;
        }

        void LateUpdate()
        {
            if (animationSet == null) return;
            // Townspeople have no body: they idle facing down.
            Facing facing = body != null ? body.Facing : Facing.Down;
            float speed = body != null ? body.Velocity.magnitude : 0f;
            bool moving = speed * speed > 0.05f;
            AnimState state;
            float start;
            if (Time.time < oneShotUntil) { state = oneShot; start = oneShotStart; }
            else
            {
                // Full speed plays the run sheet (walk if there is none); slow moves, like a stick pushed
                // part way or stepping during a swing, play the walk.
                state = !moving ? AnimState.Idle
                      : speed >= runFromSpeed && animationSet.Has(AnimState.Run) ? AnimState.Run
                      : AnimState.Walk;
                start = -1;
            }

            var clip = animationSet.Find(state, facing, out bool flip);
            if (clip == null) return;
            if (clip != lastClip) { lastClip = clip; clipStart = Time.time; }
            if (start >= 0) clipStart = start;

            int frame;
            if (state == AnimState.Idle && clip.state != AnimState.Idle) frame = 0; // idle falls back to first walk frame
            else if (start >= 0 && clip.state == state && oneShotUntil > oneShotStart)
            {
                // One-shots (attack, cast, dodge, hurt) are stretched to the action's length, so every frame shows.
                float t = (Time.time - oneShotStart) / (oneShotUntil - oneShotStart);
                frame = Mathf.Min(clip.frames.Length - 1, Mathf.FloorToInt(t * clip.frames.Length));
            }
            else
            {
                int raw = Mathf.FloorToInt((Time.time - clipStart) * clip.framesPerSecond);
                frame = clip.loop ? raw % clip.frames.Length : Mathf.Min(raw, clip.frames.Length - 1);
            }
            target.sprite = clip.frames[frame];
            target.flipX = flip;
        }
    }
}
