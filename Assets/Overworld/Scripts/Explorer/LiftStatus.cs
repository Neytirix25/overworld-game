namespace Overworld
{
    /// <summary>
    /// What happens if Telekinesis tries to lift something. Targeting, pickup and the aim hint all use the same
    /// answer (Liftable.GetLiftStatus), so things that look alike follow the same rules.
    /// </summary>
    public enum LiftStatus
    {
        Ready,
        /// <summary>Heavier than this Telekinesis rank can lift, or below the prop's minimum rank.</summary>
        TooHeavy,
        /// <summary>Bolted or strapped down (the art should show brackets or straps).</summary>
        Secured,
        AlreadyHeld,
        /// <summary>In the air after a throw, recently dropped, or a dead creature.</summary>
        NotReady
    }
}
