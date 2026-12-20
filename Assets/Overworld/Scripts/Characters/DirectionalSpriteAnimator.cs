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
        [Tooltip("The speed (tiles per second) the walk sheet's stride was drawn for. The walk plays faster or slower to match the real speed, so planted feet stay put.")]
        public float authoredWalkSpeed = 2.5f;
        [Tooltip("The speed the run sheet's stride was drawn for: the player's full speed of 5 tiles a second (160 pixels).")]
        public float authoredRunSpeed = 5f;
        [Tooltip("Below this real speed (tiles per second) the character idles.")]
        public float idleBelowSpeed = 0.15f;
        float phase;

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
            // The real distance moved, not the requested speed: walking into a wall stops the cycle.
            float speed = body != null ? body.ActualSpeed : 0f;
            bool moving = speed > idleBelowSpeed;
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
            if (clip != lastClip) { lastClip = clip; clipStart = Time.time; phase = 0; }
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
                // Walk and run play at a rate that matches the real speed to the speed their stride was drawn for.
                float rate = 1f;
                if (clip.state == AnimState.Walk && state == AnimState.Walk) rate = Mathf.Clamp(speed / Mathf.Max(0.1f, authoredWalkSpeed), 0.5f, 1.6f);
                else if (clip.state == AnimState.Run && state == AnimState.Run) rate = Mathf.Clamp(speed / Mathf.Max(0.1f, authoredRunSpeed), 0.5f, 1.3f);
                phase += Time.deltaTime * clip.framesPerSecond * rate;
                int raw = Mathf.FloorToInt(phase);
                frame = clip.loop ? raw % clip.frames.Length : Mathf.Min(raw, clip.frames.Length - 1);
            }
            target.sprite = clip.frames[frame];
            target.flipX = flip;
        }
    }
}
