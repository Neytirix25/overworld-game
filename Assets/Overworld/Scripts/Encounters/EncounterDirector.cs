using System.Collections.Generic;
using UnityEngine;

namespace Overworld
{
    /// <summary>
    /// The doc's proposed sequence, run whenever the player enters another map section:
    /// 1) check eligibility, 2) roll the zone's chance (+ pity from earlier misses, with a cooldown after a hit),
    /// 3) choose hostile or friendly, then a faction by local weight, 4) pick and vary a party,
    /// 5) place it where the player can spot, avoid, ambush it or watch it clash with others.
    /// </summary>
    public class EncounterDirector : MonoBehaviour
    {
        public static EncounterDirector Instance { get; private set; }

        float pity;
        float cooldownUntil;

        public float LastChance { get; private set; }
        public float LastRoll { get; private set; }
        public string LastResult { get; private set; } = "-";

        void Awake() { Instance = this; }

        public void OnSectionEntered(MapSection section, Transform player)
        {
            var zone = section.zone;
            if (zone == null || section.suppressEncounters) { LastResult = "no encounters here"; return; }
            if (Time.time < cooldownUntil) { LastResult = $"cooldown {cooldownUntil - Time.time:0}s"; return; }

            var b = GameBalance.Get;
            LastChance = Mathf.Clamp01(zone.encounterChance + pity);
            LastRoll = Random.value;
            if (LastRoll >= LastChance)
            {
                pity += b.encounterPityPerMiss;
                LastResult = "miss (usual inhabitants)";
                return;
            }

            bool friendly = Random.value < zone.friendlyShare;
            var entry = Choose(zone, friendly) ?? Choose(zone, !friendly);
            if (entry == null) { LastResult = "hit, but nothing eligible"; return; }

            pity = 0;
            cooldownUntil = Time.time + b.encounterCooldown;
            var party = ChooseParty(entry.faction);
            if (party == null) { LastResult = $"hit: {entry.faction.displayName} has no party templates"; return; }

            int count = Spawn(section, player, entry.faction, party, zone);
            LastResult = $"{entry.faction.displayName} {party.name} x{count}";
        }

        static EncounterEntry Choose(ZoneDefinition zone, bool friendly)
        {
            var pool = new List<EncounterEntry>();
            float total = 0;
            foreach (var e in zone.entries)
            {
                if (!e.Eligible || e.faction.hostileToPlayer == friendly) continue;
                float w = e.CurrentWeight;
                if (w <= 0) continue;
                pool.Add(e); total += w;
            }
            float r = Random.value * total;
            foreach (var e in pool) { r -= e.CurrentWeight; if (r <= 0) return e; }
            return pool.Count > 0 ? pool[pool.Count - 1] : null;
        }

        static PartyTemplate ChooseParty(FactionDefinition f)
        {
            float total = 0;
            foreach (var p in f.partyTemplates) total += Mathf.Max(0, p.weight);
            float r = Random.value * total;
            foreach (var p in f.partyTemplates) { r -= Mathf.Max(0, p.weight); if (r <= 0) return p; }
            return f.partyTemplates.Count > 0 ? f.partyTemplates[0] : null;
        }

        static EnemyDefinition ChooseMember(PartyTemplate p)
        {
            float total = 0;
            foreach (var m in p.members) total += Mathf.Max(0, m.weight);
            float r = Random.value * total;
            foreach (var m in p.members) { r -= Mathf.Max(0, m.weight); if (r <= 0) return m.enemy; }
            return p.members.Count > 0 ? p.members[0].enemy : null;
        }

        int Spawn(MapSection section, Transform player, FactionDefinition faction, PartyTemplate party, ZoneDefinition zone)
        {
            Vector2 anchor = section.PickSpawnPoint(player.position, GameBalance.Get.encounterMinSpawnDistance);
            int size = Random.Range(party.sizeRange.x, party.sizeRange.y + 1);
            int spawned = 0;
            for (int i = 0; i < size; i++)
            {
                var def = ChooseMember(party);
                if (def == null) continue;
                var prefab = def.prefab != null ? def.prefab : GameDatabase.Get?.enemyPrefab;
                if (prefab == null) continue;
                Vector2 pos = anchor + Random.insideUnitCircle * 1.5f;
                var go = Instantiate(prefab, pos, Quaternion.identity, section.EncounterContainer);
                int level = Random.Range(zone.levelRange.x, zone.levelRange.y + 1);
                go.GetComponent<EnemyController>()?.Init(def, level, faction, section.plane);
                spawned++;
            }
            return spawned;
        }
    }
}
