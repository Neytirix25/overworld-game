using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// A gear upgrader at a fixed spot in the world, the main currency sink. Ordinary and random gear
    /// (and found equipment early on) upgrades with gold; special drops and relics upgrade with prisms.
    /// Interact (F) opens the upgrade list in the play-test HUD.
    /// </summary>
    public class GearUpgrader : MonoBehaviour
    {
        public string displayName = "Gear Upgrader";
        [Tooltip("Some upgraders may only handle gold work, or only prism work. OPEN.")]
        public bool acceptsGoldWork = true;
        public bool acceptsPrismWork = true;

        public static Currency CurrencyFor(ItemInstance item)
        {
            if (item.definition is RelicDefinition r) return r.upgradeCurrency;
            if (item.definition is EquipmentDefinition e) return e.upgradeCurrency;
            return Currency.Gold;
        }

        public bool Handles(ItemInstance item)
        {
            var c = CurrencyFor(item);
            return c == Currency.Gold ? acceptsGoldWork : acceptsPrismWork;
        }

        public static int CostFor(ItemInstance item)
        {
            var b = GameBalance.Get;
            return CurrencyFor(item) == Currency.Gold
                ? b.upgradeGoldBase + b.upgradeGoldPerLevel * item.upgradeLevel
                : b.upgradePrismBase + b.upgradePrismPerLevel * item.upgradeLevel;
        }

        public bool TryUpgrade(ItemInstance item, Wallet wallet, Equipment equipment)
        {
            if (item == null || wallet == null || !Handles(item)) return false;
            if (item.upgradeLevel >= GameBalance.Get.maxUpgradeLevel) return false;
            if (!wallet.TrySpend(CurrencyFor(item), CostFor(item))) return false;
            item.upgradeLevel++;
            equipment?.Reapply(item);
            return true;
        }
    }
}
