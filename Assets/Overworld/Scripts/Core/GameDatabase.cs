using UnityEngine;

namespace Overworld
{
    /// <summary>Prefabs that runtime code spawns. Lives at Resources/GameDatabase (made by the setup menu).</summary>
    [CreateAssetMenu(menuName = "Overworld/Game Database", fileName = "GameDatabase")]
    public class GameDatabase : ScriptableObject
    {
        public GameObject enemyPrefab;
        public GameObject npcPrefab;
        public LootBag lootBagPrefab;
        public ItemDefinition[] allItems;
        [Tooltip("Unlit material for effect rings. Referenced here so web and phone builds include its shader.")]
        public Material fxMaterial;

        static GameDatabase cached;
        public static GameDatabase Get
        {
            get
            {
                if (cached == null) cached = Resources.Load<GameDatabase>("GameDatabase");
                return cached;
            }
        }
    }
}
