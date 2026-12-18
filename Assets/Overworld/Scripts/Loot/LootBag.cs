using UnityEngine;

namespace Overworld
{
    /// <summary>The bag a defeated enemy leaves behind. Walk over it to collect.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class LootBag : MonoBehaviour
    {
        public LootRoll contents = new LootRoll();
        public float lifetime = 120f;

        void Start() { GetComponent<Collider2D>().isTrigger = true; Destroy(gameObject, lifetime); }

        void OnTriggerEnter2D(Collider2D other)
        {
            var h = other.GetComponentInParent<Health>();
            if (h == null || !h.IsPlayer) return;
            var wallet = h.GetComponent<Wallet>();
            var inv = h.GetComponent<Inventory>();
            if (wallet != null)
            {
                if (contents.gold > 0) wallet.Add(Currency.Gold, contents.gold);
                if (contents.prisms > 0) wallet.Add(Currency.Prism, contents.prisms);
            }
            if (inv != null)
            {
                foreach (var i in contents.items) inv.Add(i);
                foreach (var e in contents.equipment) inv.AddEquipment(e);
            }
            string msg = $"+{contents.gold} gold";
            if (contents.prisms > 0) msg += $", +{contents.prisms} {CurrencyInfo.Name(Currency.Prism, contents.prisms)}";
            foreach (var e in contents.equipment) msg += ", " + e.Label;
            DebugHud.Toast(msg, transform.position);
            Destroy(gameObject);
        }
    }
}
