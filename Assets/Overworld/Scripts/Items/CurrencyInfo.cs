namespace Overworld
{
    /// <summary>
    /// Display names for the two currencies. "Dissonant Prism" is the designer's current placeholder
    /// (deliberately not "Astral ..."): change it here and everything follows.
    /// </summary>
    public static class CurrencyInfo
    {
        public const string PrismSingular = "Dissonant Prism";
        public const string PrismPlural = "Dissonant Prisms";
        public const string PrismFlavor =
            "A small, color-shifting crystal that seems to be the dominant currency of the Astral Plane. " +
            "When your mind focuses on it, the crystals seem unusually loud, and discordant.";

        public static string Name(Currency c, int amount = 1)
        {
            if (c == Currency.Gold) return "gold";
            return amount == 1 ? PrismSingular : PrismPlural;
        }
    }
}
