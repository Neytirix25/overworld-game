namespace Overworld
{
    public enum Facing { Down, Up, Left, Right }

    /// <summary>The two explorable maps.</summary>
    public enum WorldPlane { Real, Astral }

    public enum DamageType
    {
        Bludgeoning, Slashing, Piercing, Force, Psychic, Fire, Cold, Lightning, Acid, Radiant, Necrotic, Astral
    }

    public enum Discipline { Telekinesis, Telepathy, Biokinesis, AstralShaping, MartialPsionics }

    /// <summary>Order matters: Project breaks every tier up to its rank's tier.</summary>
    public enum MaterialTier { Wood = 1, Stone = 2, Metal = 3, Psycrystal = 4 }

    public enum ConsumableCategory { Health = 0, Combat = 1, Utility = 2 }

    public enum Rarity { Common, Uncommon, Rare, Artifact }

    /// <summary>Gold, and the second currency (placeholder name: Dissonant Prism). See CurrencyInfo.</summary>
    public enum Currency { Gold, Prism }

    public enum EquipSlot { Focus, Necklace, Ring1, Ring2, Back, Circlet, Belt, Boots }
}
