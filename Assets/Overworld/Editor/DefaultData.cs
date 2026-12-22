using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Creates the starting ScriptableObject data: balance, weapon forms, Foci, the example relic, magic items,
    /// consumables, combat and explorer powers, enemies, factions, zones and loot tables.
    /// Assets that already exist are left alone, so tuning survives a re-run.
    /// Names of factions other than the Ulum, and every zone and enemy, are demo placeholders.
    /// </summary>
    public static class DefaultData
    {
        const string D = EditorUtil.Root + "/Data";

        public class Set
        {
            public GameBalance balance;
            public GameDatabase database;
            public WeaponFormDefinition fists, rapier, greatsword;
            public FocusDefinition greatswordFocus, rapierFocus, emberFocus;
            public RelicDefinition shard;
            public List<ConsumableDefinition> consumables = new List<ConsumableDefinition>();
            public PowerDefinition push, pull, crush, mindSpike, sleep, stagger, charm, aegis, teleport, massHavoc;
            public ExplorerPowerDefinition mindReading, telekinesis, project, compel;
            public SpriteAnimationSet playerAnim, enemyAnim, npcAnim;
            public EnemyDefinition banditCutthroat, banditBrute, ulumSeeker, ulumThrall, sentinel, wisp, stalker, traveler, boar;
            public FactionDefinition bandits, ulum, astralNatives, travelers, wildlife;
            public ZoneDefinition monastery, capitalRoad, astralCourtyard;
            public LootTable banditLoot, ulumLoot, astralLoot, animalLoot, chestLoot, barricadeLoot;
            public MaterialItemDefinition animalParts;
            public Projectile projectilePrefab;
        }

        static Sprite Icon(string name) => PlaceholderArt.Sprite($"Icons/{name}.png");

        static StatModifier Mod(StatType s, ModifierKind k, float v, string tag = "") => new StatModifier(s, k, v, tag);
        static ScaledModifier Scaled(StatType s, float v, float perLevel) =>
            new ScaledModifier { modifier = Mod(s, ModifierKind.AdditivePercent, v), perItemLevel = perLevel };

        public static Set Generate()
        {
            ArtSheets.BeginBuild();
            var s = new Set();
            EditorUtil.EnsureFolder(EditorUtil.Root + "/Resources");
            s.balance = EditorUtil.Asset<GameBalance>(EditorUtil.Root + "/Resources/GameBalance.asset", null);

            Animations(s);
            Forms(s);
            Items(s);
            Powers(s);
            Explorer(s);
            Loot(s);
            Enemies(s);
            Factions(s);
            Zones(s);

            AssetDatabase.SaveAssets();
            Debug.Log("[Overworld] Data assets ready under Assets/Overworld/Data.");
            return s;
        }

        // ------------------------------------------------------------------ animation sets
        static void Animations(Set s)
        {
            s.playerAnim = AnimSet("Player");
            s.enemyAnim = AnimSet("Enemy");
            s.npcAnim = AnimSet("Npc");
        }

        // Hand-made sheets in Art/Sheets/<who>/ (see ART_SPEC.md) replace the single frames every time
        // Build Everything runs; without sheets the set keeps the single-frame art.
        internal static SpriteAnimationSet AnimSet(string who)
        {
            var set = SingleFrameAnimSet(who);
            ArtSheets.Fill(set, who);
            // Nicole, Dec 22: Lilith keeps only her own winged shadow, so the game's oval stays off her (every form).
            bool own = who.StartsWith("Lilith");
            if (set.ownShadow != own) { set.ownShadow = own; EditorUtility.SetDirty(set); }
            return set;
        }

        static SpriteAnimationSet SingleFrameAnimSet(string who)
        {
            return EditorUtil.Asset<SpriteAnimationSet>($"{D}/Animation/{who}Anim.asset", a =>
            {
                foreach (Facing f in Enum.GetValues(typeof(Facing)))
                {
                    Sprite Frame(int i) => PlaceholderArt.Sprite($"Characters/{who}/{who}_{f}_{PlaceholderArt.FrameName(i)}.png");
                    a.clips.Add(new DirectionalClip { state = AnimState.Walk, facing = f, frames = new[] { Frame(0), Frame(1) }, framesPerSecond = 6, loop = true });
                    a.clips.Add(new DirectionalClip { state = AnimState.Attack, facing = f, frames = new[] { Frame(2) }, framesPerSecond = 1, loop = false });
                    a.clips.Add(new DirectionalClip { state = AnimState.Cast, facing = f, frames = new[] { Frame(2) }, framesPerSecond = 1, loop = false });
                    a.clips.Add(new DirectionalClip { state = AnimState.Dodge, facing = f, frames = new[] { Frame(1) }, framesPerSecond = 1, loop = false });
                }
            });
        }

        // ------------------------------------------------------------------ weapon forms
        static void Forms(Set s)
        {
            s.fists = EditorUtil.Asset<WeaponFormDefinition>($"{D}/WeaponForms/TelekineticFists.asset", f =>
            {
                f.displayName = "Telekinetic Fists"; f.page = MartialPage.Fists; f.branch = WeaponBranch.TelekineticFists;
                f.damageType = DamageType.Bludgeoning;
                string[] tags = { "tk_fist", "telekinesis", "melee" };
                f.lightCombo = new[]
                {
                    new AttackStep { name = "Jab", damage = 8, reach = 0.9f, width = 0.9f, windup = 0.06f, recovery = 0.14f, knockback = 2, tags = tags },
                    new AttackStep { name = "Cross", damage = 9, reach = 0.9f, width = 0.9f, windup = 0.06f, recovery = 0.14f, knockback = 2, tags = tags },
                    new AttackStep { name = "Force Palm", damage = 14, reach = 1.2f, width = 1.1f, windup = 0.1f, recovery = 0.25f, knockback = 6, tags = tags },
                };
                f.heavyCombo = new[] { new AttackStep { name = "Telekinetic Fist", damage = 24, reach = 1.4f, width = 1.2f, windup = 0.22f, recovery = 0.3f, knockback = 9, tags = tags } };
            });
            s.rapier = EditorUtil.Asset<WeaponFormDefinition>($"{D}/WeaponForms/Rapier.asset", f =>
            {
                f.displayName = "Rapier"; f.page = MartialPage.OneHanded; f.branch = WeaponBranch.Rapier; f.damageType = DamageType.Piercing;
                string[] tags = { "rapier", "melee" };
                f.lightCombo = new[]
                {
                    new AttackStep { name = "Thrust", damage = 10, reach = 1.6f, width = 0.5f, windup = 0.07f, recovery = 0.14f, knockback = 1.5f, tags = tags },
                    new AttackStep { name = "Thrust", damage = 10, reach = 1.6f, width = 0.5f, windup = 0.07f, recovery = 0.14f, knockback = 1.5f, tags = tags },
                    new AttackStep { name = "Lunge", damage = 16, reach = 2f, width = 0.6f, windup = 0.12f, recovery = 0.24f, knockback = 3, tags = tags },
                };
                f.heavyCombo = new[] { new AttackStep { name = "Riposte", damage = 26, reach = 1.8f, width = 0.7f, windup = 0.25f, recovery = 0.3f, knockback = 4, tags = tags } };
            });
            s.greatsword = EditorUtil.Asset<WeaponFormDefinition>($"{D}/WeaponForms/Greatsword.asset", f =>
            {
                f.displayName = "Greatsword"; f.page = MartialPage.TwoHanded; f.branch = WeaponBranch.Greatsword; f.damageType = DamageType.Slashing;
                string[] tags = { "greatsword", "melee" };
                f.lightCombo = new[]
                {
                    new AttackStep { name = "Cleave", damage = 16, reach = 1.4f, width = 1.8f, windup = 0.16f, recovery = 0.26f, knockback = 4, tags = tags },
                    new AttackStep { name = "Backswing", damage = 18, reach = 1.4f, width = 1.8f, windup = 0.16f, recovery = 0.3f, knockback = 5, tags = tags },
                };
                f.heavyCombo = new[] { new AttackStep { name = "Overhead", damage = 38, reach = 1.6f, width = 1.4f, windup = 0.4f, recovery = 0.45f, knockback = 10, tags = tags } };
            });
        }

        // ------------------------------------------------------------------ items
        static void Items(Set s)
        {
            s.greatswordFocus = EditorUtil.Asset<FocusDefinition>($"{D}/Items/Foci/GreatswordFocus.asset", f =>
            { f.id = "focus_greatsword"; f.icon = Icon("focus_greatsword"); f.displayName = "Greatsword Focus"; f.slot = EquipSlot.Focus; f.weaponForm = s.greatsword; });
            s.rapierFocus = EditorUtil.Asset<FocusDefinition>($"{D}/Items/Foci/RapierFocus.asset", f =>
            { f.id = "focus_rapier"; f.icon = Icon("focus_rapier"); f.displayName = "Rapier Focus"; f.slot = EquipSlot.Focus; f.weaponForm = s.rapier; });
            s.emberFocus = EditorUtil.Asset<FocusDefinition>($"{D}/Items/Foci/EmberFocus.asset", f =>
            {
                f.id = "focus_ember"; f.icon = Icon("focus_ember"); f.displayName = "Ember Focus"; f.slot = EquipSlot.Focus; f.rarity = Rarity.Rare;
                f.description = "Neutral Focus: keeps your default moveset and turns its damage to fire.";
                f.convertsDamageType = true; f.damageType = DamageType.Fire; f.upgradeCurrency = Currency.Prism;
                f.modifiers.Add(Scaled(StatType.Damage, 10, 1));
            });

            s.shard = EditorUtil.Asset<RelicDefinition>($"{D}/Items/Relics/ShardOfOverwhelmingForce.asset", r =>
            {
                r.id = "relic_shard_overwhelming_force"; r.icon = Icon("relic_shard"); r.displayName = "Shard of Overwhelming Force"; r.rarity = Rarity.Artifact;
                r.description = "Doubles damage from telekinetically thrown objects. Telekinetic Fist deals +500% damage, " +
                                "but has a 4-second cooldown that Cooldown Reduction can't shorten.";
                r.modifiers.Add(Mod(StatType.Damage, ModifierKind.Multiplier, 2f, "throw"));
                r.modifiers.Add(Mod(StatType.Damage, ModifierKind.AdditivePercent, 500f, "tk_fist"));
                r.cooldownOverrides.Add(new CooldownOverride { tag = "tk_fist", cooldownSeconds = 4f, ignoresCooldownReduction = true });
            });

            EditorUtil.Asset<EquipmentDefinition>($"{D}/Items/Magic/RingOfVigor.asset", e =>
            { e.id = "ring_vigor"; e.icon = Icon("ring"); e.displayName = "Ring of Vigor"; e.slot = EquipSlot.Ring1; e.modifiers.Add(Scaled(StatType.MaxHealth, 5, 0.5f)); });
            EditorUtil.Asset<EquipmentDefinition>($"{D}/Items/Magic/NecklaceOfRuin.asset", e =>
            { e.id = "necklace_ruin"; e.icon = Icon("necklace"); e.displayName = "Necklace of Ruin"; e.slot = EquipSlot.Necklace; e.modifiers.Add(Scaled(StatType.Damage, 10, 0.5f)); });
            EditorUtil.Asset<EquipmentDefinition>($"{D}/Items/Magic/CircletOfClarity.asset", e =>
            { e.id = "circlet_clarity"; e.icon = Icon("circlet"); e.displayName = "Circlet of Clarity"; e.slot = EquipSlot.Circlet; e.modifiers.Add(Scaled(StatType.CooldownReduction, 3, 0.2f)); });
            EditorUtil.Asset<EquipmentDefinition>($"{D}/Items/Magic/StriderBoots.asset", e =>
            { e.id = "boots_strider"; e.icon = Icon("boots"); e.displayName = "Strider Boots"; e.slot = EquipSlot.Boots; e.modifiers.Add(Scaled(StatType.MoveSpeed, 5, 0.2f)); });
            EditorUtil.Asset<EquipmentDefinition>($"{D}/Items/Magic/WardingCloak.asset", e =>
            {
                e.id = "cloak_warding"; e.icon = Icon("cloak"); e.displayName = "Warding Cloak"; e.slot = EquipSlot.Back;
                e.modifiers.Add(new ScaledModifier { modifier = Mod(StatType.Armor, ModifierKind.Flat, 5), perItemLevel = 1 });
                e.resistances.Add(new ResistanceModifier { type = DamageType.Psychic, percent = 10 });
            });
            EditorUtil.Asset<EquipmentDefinition>($"{D}/Items/Magic/StaminaBelt.asset", e =>
            { e.id = "belt_stamina"; e.icon = Icon("belt"); e.displayName = "Belt of Second Wind"; e.slot = EquipSlot.Belt; e.modifiers.Add(Scaled(StatType.MaxStamina, 10, 0.5f)); });

            s.consumables.Add(EditorUtil.Asset<ConsumableDefinition>($"{D}/Items/Consumables/HealingDraught.asset", c =>
            { c.id = "hp_potion"; c.icon = Icon("potion_health"); c.displayName = "Healing Draught"; c.category = ConsumableCategory.Health; c.effect = ConsumableEffect.Heal; c.magnitude = 40; }));
            s.consumables.Add(EditorUtil.Asset<ConsumableDefinition>($"{D}/Items/Consumables/DraughtOfFury.asset", c =>
            { c.id = "damage_potion"; c.icon = Icon("potion_fury"); c.displayName = "Draught of Fury"; c.category = ConsumableCategory.Combat; c.effect = ConsumableEffect.DamageBuff; c.magnitude = 25; c.duration = 20; }));
            s.consumables.Add(EditorUtil.Asset<ConsumableDefinition>($"{D}/Items/Consumables/ShadowTonic.asset", c =>
            { c.id = "stealth_potion"; c.icon = Icon("potion_shadow"); c.displayName = "Shadow Tonic"; c.category = ConsumableCategory.Utility; c.effect = ConsumableEffect.Stealth; c.duration = 15; }));

            s.animalParts = EditorUtil.Asset<MaterialItemDefinition>($"{D}/Items/Materials/AnimalParts.asset", m =>
            { m.id = "animal_parts"; m.icon = Icon("animal_parts"); m.displayName = "Animal Parts"; m.goldValue = 3; m.description = "Hide, bone and sinew. Vendors pay a little for it."; });
        }

        // ------------------------------------------------------------------ combat powers
        static PowerRank R(float cd, float dmg, float radius, float range, float dur, float force = 0, float mag = 0) =>
            new PowerRank { cooldown = cd, damage = dmg, radius = radius, range = range, duration = dur, force = force, magnitude = mag };

        static void Powers(Set s)
        {
            var push = EditorUtil.Asset<RadialForceEffect>($"{D}/Powers/Effects/PushEffect.asset", e => { e.pull = false; e.centeredOnCaster = true; });
            var pull = EditorUtil.Asset<RadialForceEffect>($"{D}/Powers/Effects/PullEffect.asset", e => { e.pull = true; e.centeredOnCaster = true; });
            var crush = EditorUtil.Asset<AreaDamageEffect>($"{D}/Powers/Effects/CrushEffect.asset", e => { e.shredArmor = true; });
            s.projectilePrefab = MakeProjectilePrefab();
            var spike = EditorUtil.Asset<ProjectileEffect>($"{D}/Powers/Effects/MindSpikeEffect.asset", e =>
            { e.prefab = s.projectilePrefab; e.speed = 13; e.appliesStatus = true; e.status = StatusKind.Stagger; });
            var sleep = EditorUtil.Asset<StatusPowerEffect>($"{D}/Powers/Effects/SleepEffect.asset", e => { e.status = StatusKind.Sleep; e.affectAllInRadius = false; });
            var stagger = EditorUtil.Asset<StatusPowerEffect>($"{D}/Powers/Effects/StaggerEffect.asset", e => { e.status = StatusKind.Stagger; e.affectAllInRadius = true; });
            var charm = EditorUtil.Asset<StatusPowerEffect>($"{D}/Powers/Effects/CharmEffect.asset", e => { e.status = StatusKind.Charm; e.affectAllInRadius = false; });
            var havoc = EditorUtil.Asset<StatusPowerEffect>($"{D}/Powers/Effects/MassHavocEffect.asset", e => { e.status = StatusKind.Charm; e.affectAllInRadius = true; e.fxColor = new Color(1f, 0.4f, 0.7f); });
            var aegis = EditorUtil.Asset<AegisEffect>($"{D}/Powers/Effects/AegisEffect.asset", null);
            var tele = EditorUtil.Asset<TeleportEffect>($"{D}/Powers/Effects/TeleportEffect.asset", e => { e.blockingLayers = EditorUtil.LayerMaskOf("Obstacle", "Props"); });

            PowerDefinition P(string file, string id, string name, Discipline d, PowerEffect fx, DamageType type, string desc, bool ult, params PowerRank[] ranks) =>
                EditorUtil.Asset<PowerDefinition>($"{D}/Powers/{file}.asset", p =>
                { p.id = id; p.icon = Icon("power_" + (file.ToLowerInvariant() switch { "mindspike" => "mind_spike", "masshavoc" => "mass_havoc", var x => x })); p.displayName = name; p.discipline = d; p.effect = fx; p.damageType = type; p.description = desc; p.isUltimate = ult; p.ranks = ranks; });

            s.push = P("Push", "tk_push", "Push", Discipline.Telekinesis, push, DamageType.Force, "Shove nearby enemies away.", false,
                R(5, 8, 2.2f, 0, 0, 12), R(4.5f, 12, 2.6f, 0, 0, 15));
            s.pull = P("Pull", "tk_pull", "Pull", Discipline.Telekinesis, pull, DamageType.Force, "Drag enemies toward you.", false,
                R(6, 0, 3.5f, 0, 0, 10), R(5, 4, 4.2f, 0, 0, 12));
            s.crush = P("Crush", "tk_crush", "Crush", Discipline.Telekinesis, crush, DamageType.Force, "Crush a spot and weaken physical resistance.", false,
                R(7, 18, 1.2f, 6, 4, 0, 30), R(6, 26, 1.5f, 7, 5, 0, 40));
            s.aegis = P("Aegis", "tk_aegis", "Aegis", Discipline.Telekinesis, aegis, DamageType.Force, "A barrier that blunts incoming damage.", false,
                R(14, 0, 0, 0, 4, 0, 40), R(12, 0, 0, 0, 5, 0, 50));
            s.mindSpike = P("MindSpike", "tp_mind_spike", "Mind Spike", Discipline.Telepathy, spike, DamageType.Psychic, "A piercing bolt of thought. Briefly staggers.", false,
                R(2.5f, 16, 0, 8, 0.3f), R(2.2f, 22, 0, 9, 0.4f));
            s.sleep = P("Sleep", "tp_sleep", "Sleep", Discipline.Telepathy, sleep, DamageType.Psychic, "Put one mind to sleep. Damage wakes it.", false,
                R(12, 0, 1.5f, 6, 6), R(10, 0, 1.8f, 7, 8));
            s.stagger = P("Stagger", "tp_stagger", "Stagger", Discipline.Telepathy, stagger, DamageType.Psychic, "A shockwave that staggers minds nearby.", false,
                R(8, 6, 2, 5, 1.2f), R(7, 10, 2.4f, 5, 1.5f));
            s.charm = P("Charm", "tp_charm", "Charm", Discipline.Telepathy, charm, DamageType.Psychic, "Turn one enemy to your side for a while.", false,
                R(18, 0, 1.5f, 6, 6), R(16, 0, 1.8f, 7, 8));
            s.teleport = P("Teleport", "as_teleport", "Teleport", Discipline.AstralShaping, tele, DamageType.Astral, "Blink toward the cursor. Stops at walls.", false,
                R(6, 0, 0, 5, 0), R(5, 0, 0, 6, 0));
            s.massHavoc = P("MassHavoc", "tp_mass_havoc", "Mass Havoc", Discipline.Telepathy, havoc, DamageType.Psychic, "Ultimate: every mind nearby turns on its allies.", true,
                R(60, 0, 3.5f, 6, 6));
        }

        static Projectile MakeProjectilePrefab()
        {
            string path = $"{EditorUtil.Root}/Prefabs/MindSpikeProjectile.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<Projectile>(path);
            if (existing != null) return existing;
            EditorUtil.EnsureFolder($"{EditorUtil.Root}/Prefabs");
            var go = new GameObject("MindSpikeProjectile");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderArt.Sprite("Fx/projectile.png");
            sr.sortingLayerName = "Objects";
            var p = go.AddComponent<Projectile>();
            p.wallLayers = EditorUtil.LayerMaskOf("Obstacle");
            go.layer = OverworldSetup.ProjectileLayer;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path).GetComponent<Projectile>();
            UnityEngine.Object.DestroyImmediate(go);
            return prefab;
        }

        // ------------------------------------------------------------------ explorer powers
        static void Explorer(Set s)
        {
            s.mindReading = EditorUtil.Asset<ExplorerPowerDefinition>($"{D}/Powers/Explorer/MindReading.asset", e =>
            {
                e.id = "ex_mind_reading"; e.icon = Icon("explorer_mind_reading"); e.displayName = "Mind Reading"; e.kind = ExplorerKind.MindReading; e.maxRank = 4;
                e.description = "Hear private thoughts: flavor, passwords, hidden places. Higher ranks open more minds and raise telepathy damage.";
            });
            s.telekinesis = EditorUtil.Asset<ExplorerPowerDefinition>($"{D}/Powers/Explorer/Telekinesis.asset", e =>
            {
                e.id = "ex_telekinesis"; e.icon = Icon("explorer_telekinesis"); e.displayName = "Telekinesis"; e.kind = ExplorerKind.Telekinesis; e.maxRank = 4;
                e.description = "Lift heavier things with each rank, throw objects and enemies. Each rank also raises telekinetic damage.";
            });
            s.project = EditorUtil.Asset<ExplorerPowerDefinition>($"{D}/Powers/Explorer/Project.asset", e =>
            {
                e.id = "ex_project"; e.icon = Icon("explorer_project"); e.displayName = "Project"; e.kind = ExplorerKind.Project; e.maxRank = 4;
                e.description = "Break wood, then stone, metal and finally psycrystal.";
                e.optionalHotkey = "<Keyboard>/r";
            });
            s.compel = EditorUtil.Asset<ExplorerPowerDefinition>($"{D}/Powers/Explorer/Compel.asset", e =>
            {
                e.id = "ex_compel"; e.icon = Icon("explorer_compel"); e.displayName = "Compel"; e.kind = ExplorerKind.Compel; e.maxRank = 3;
                e.description = "Force a dialogue outcome. Some people notice afterwards, and that can close a relationship for good.";
            });
        }

        // ------------------------------------------------------------------ loot
        static void Loot(Set s)
        {
            var magic = new List<EquipmentDefinition>();
            foreach (var guid in AssetDatabase.FindAssets("t:EquipmentDefinition", new[] { $"{D}/Items/Magic" }))
                magic.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>(AssetDatabase.GUIDToAssetPath(guid)));

            void AddMagic(LootTable t) { foreach (var m in magic) t.randomEquipment.Add(new WeightedItem { item = m, weight = 1 }); }

            // Bandits and the like drop coin.
            s.banditLoot = EditorUtil.Asset<LootTable>($"{D}/Loot/BanditLoot.asset", t =>
            { t.goldRange = new Vector2Int(4, 12); t.prismChance = 0; t.equipmentChance = 0.15f; AddMagic(t); });
            // Ulum usually drop no coin, only the second currency.
            s.ulumLoot = EditorUtil.Asset<LootTable>($"{D}/Loot/UlumLoot.asset", t =>
            { t.goldRange = new Vector2Int(0, 0); t.prismChance = 0.7f; t.prismRange = new Vector2Int(1, 2); t.equipmentChance = 0.1f; AddMagic(t); });
            s.astralLoot = EditorUtil.Asset<LootTable>($"{D}/Loot/AstralLoot.asset", t =>
            { t.goldRange = new Vector2Int(0, 0); t.prismChance = 0.5f; t.prismRange = new Vector2Int(1, 1); t.equipmentChance = 0.05f; });
            // Animals drop generic animal parts rather than unique parts.
            s.animalLoot = EditorUtil.Asset<LootTable>($"{D}/Loot/AnimalLoot.asset", t =>
            { t.goldRange = new Vector2Int(0, 0); t.prismChance = 0; t.equipmentChance = 0; t.guaranteedItems.Add(s.animalParts); });
            // Chests can hold both currencies.
            s.chestLoot = EditorUtil.Asset<LootTable>($"{D}/Loot/ChestLoot.asset", t =>
            { t.goldRange = new Vector2Int(20, 40); t.prismChance = 0.5f; t.prismRange = new Vector2Int(1, 3); t.equipmentChance = 0.6f; AddMagic(t); });
            s.barricadeLoot = EditorUtil.Asset<LootTable>($"{D}/Loot/HiddenCache.asset", t =>
            { t.goldRange = new Vector2Int(30, 60); t.prismChance = 1f; t.prismRange = new Vector2Int(2, 3); t.equipmentChance = 1f; AddMagic(t); });
        }

        // ------------------------------------------------------------------ enemies
        static EnemyDefinition E(string file, Action<EnemyDefinition> init)
        {
            var def = EditorUtil.Asset<EnemyDefinition>($"{D}/Enemies/{file}.asset", init);
            // An enemy with its own sheets (Art/Sheets/<file>) uses them, also when they're added after
            // the first build; otherwise it keeps the tintable generic set.
            if (ArtSheets.HasAny(file))
            {
                def.animationSet = AnimSet(file);
                def.tint = Color.white;
                EditorUtility.SetDirty(def);
            }
            return def;
        }

        static void Enemies(Set s)
        {
            s.banditCutthroat = E("BanditCutthroat", e =>
            { e.displayName = "Bandit Cutthroat"; e.animationSet = s.enemyAnim; e.tint = new Color(0.85f, 0.45f, 0.4f); e.maxHealth = 30; e.damage = 6; e.moveSpeed = 3f; e.loot = s.banditLoot; e.xp = 20; });
            s.banditBrute = E("BanditBrute", e =>
            { e.displayName = "Bandit Brute"; e.animationSet = s.enemyAnim; e.tint = new Color(0.65f, 0.3f, 0.3f); e.maxHealth = 60; e.damage = 11; e.moveSpeed = 2.2f; e.attackWindup = 0.5f; e.weight = 4; e.size = 1.5f; e.armor = 15; e.loot = s.banditLoot; e.xp = 35; });
            s.ulumSeeker = E("UlumSeeker", e =>
            { e.displayName = "Ulum Seeker"; e.animationSet = s.enemyAnim; e.tint = new Color(0.55f, 0.85f, 0.75f); e.maxHealth = 35; e.damage = 8; e.damageType = DamageType.Psychic; e.moveSpeed = 3.2f; e.aggroRange = 7; e.loot = s.ulumLoot; e.xp = 30; });
            s.ulumThrall = E("UlumThrall", e =>
            { e.displayName = "Ulum Thrall"; e.animationSet = s.enemyAnim; e.tint = new Color(0.4f, 0.6f, 0.55f); e.maxHealth = 45; e.damage = 9; e.moveSpeed = 2.4f; e.weight = 2.5f; e.loot = s.ulumLoot; e.xp = 25; });
            s.sentinel = E("ClockworkSentinel", e =>
            { e.displayName = "Clockwork Sentinel"; e.animationSet = s.enemyAnim; e.tint = new Color(0.7f, 0.72f, 0.8f); e.maxHealth = 70; e.damage = 10; e.damageType = DamageType.Bludgeoning; e.moveSpeed = 1.8f; e.armor = 30; e.weight = 8; e.size = 2; e.mindless = true; e.loot = s.banditLoot; e.xp = 40; });
            s.wisp = E("AstralWisp", e =>
            { e.displayName = "Astral Wisp"; e.animationSet = s.enemyAnim; e.tint = new Color(0.55f, 0.95f, 1f); e.maxHealth = 20; e.damage = 5; e.damageType = DamageType.Astral; e.moveSpeed = 4f; e.weight = 0.5f; e.astralNative = true; e.loot = s.astralLoot; e.xp = 18; });
            s.stalker = E("AstralStalker", e =>
            { e.displayName = "Astral Stalker"; e.animationSet = s.enemyAnim; e.tint = new Color(0.6f, 0.45f, 1f); e.maxHealth = 45; e.damage = 10; e.damageType = DamageType.Astral; e.moveSpeed = 3f; e.astralNative = true; e.aggroRange = 7; e.loot = s.astralLoot; e.xp = 35; });
            s.traveler = E("Traveler", e =>
            { e.displayName = "Traveling Merchant"; e.tint = Color.white; e.maxHealth = 25; e.damage = 0; e.moveSpeed = 1.6f; e.xp = 0; e.loot = null; });
            s.boar = E("WildBoar", e =>
            { e.displayName = "Wild Boar"; e.animationSet = s.enemyAnim; e.tint = new Color(0.6f, 0.45f, 0.3f); e.maxHealth = 28; e.damage = 7; e.damageType = DamageType.Piercing; e.moveSpeed = 3.4f; e.aggroRange = 3.5f; e.weight = 2; e.loot = s.animalLoot; e.xp = 12; });
        }

        // ------------------------------------------------------------------ factions
        static void Factions(Set s)
        {
            s.ulum = EditorUtil.Asset<FactionDefinition>($"{D}/Factions/Ulum.asset", f =>
            {
                f.displayName = "Ulum"; f.factionLeader = "(OPEN: Ulum lore not written yet)"; f.levelRange = new Vector2Int(2, 5);
                f.partyTemplates.Add(new PartyTemplate { name = "Scouting party", weight = 2, sizeRange = new Vector2Int(2, 3),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.ulumSeeker, weight = 1 } } });
                f.partyTemplates.Add(new PartyTemplate { name = "Raiding party", weight = 1, sizeRange = new Vector2Int(3, 5),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.ulumSeeker, weight = 1 }, new WeightedEnemy { enemy = s.ulumThrall, weight = 2 } } });
            });
            s.bandits = EditorUtil.Asset<FactionDefinition>($"{D}/Factions/Bandits.asset", f =>
            {
                f.displayName = "Road Bandits"; f.factionLeader = "(placeholder)"; f.levelRange = new Vector2Int(1, 3);
                f.partyTemplates.Add(new PartyTemplate { name = "Ambush", weight = 2, sizeRange = new Vector2Int(2, 3),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.banditCutthroat, weight = 3 }, new WeightedEnemy { enemy = s.banditBrute, weight = 1 } } });
                f.partyTemplates.Add(new PartyTemplate { name = "Toll gang", weight = 1, sizeRange = new Vector2Int(3, 4),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.banditCutthroat, weight = 1 }, new WeightedEnemy { enemy = s.banditBrute, weight = 1 } } });
            });
            s.astralNatives = EditorUtil.Asset<FactionDefinition>($"{D}/Factions/AstralNatives.asset", f =>
            {
                f.displayName = "Astral Natives"; f.levelRange = new Vector2Int(2, 4);
                f.partyTemplates.Add(new PartyTemplate { name = "Wisp swarm", weight = 2, sizeRange = new Vector2Int(3, 5),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.wisp, weight = 1 } } });
                f.partyTemplates.Add(new PartyTemplate { name = "Stalker pack", weight = 1, sizeRange = new Vector2Int(1, 2),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.stalker, weight = 1 } } });
            });
            s.travelers = EditorUtil.Asset<FactionDefinition>($"{D}/Factions/Travelers.asset", f =>
            {
                f.displayName = "Travelers"; f.hostileToPlayer = false;
                f.partyTemplates.Add(new PartyTemplate { name = "Merchants", weight = 1, sizeRange = new Vector2Int(1, 2),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.traveler, weight = 1 } } });
            });
            s.wildlife = EditorUtil.Asset<FactionDefinition>($"{D}/Factions/Wildlife.asset", f =>
            {
                f.displayName = "Wildlife";
                f.partyTemplates.Add(new PartyTemplate { name = "Boars", weight = 1, sizeRange = new Vector2Int(1, 3),
                    members = new List<WeightedEnemy> { new WeightedEnemy { enemy = s.boar, weight = 1 } } });
            });
            // Bandits and Ulum fight each other on sight, so the player can watch parties clash.
            if (!s.bandits.hostileTo.Contains(s.ulum)) s.bandits.hostileTo.Add(s.ulum);
            if (!s.ulum.hostileTo.Contains(s.bandits)) s.ulum.hostileTo.Add(s.bandits);
            EditorUtility.SetDirty(s.bandits); EditorUtility.SetDirty(s.ulum);
        }

        // ------------------------------------------------------------------ zones (rates are OPEN placeholders)
        static EncounterEntry Entry(FactionDefinition f, float w, string boostFlag = null, float boost = 0)
        {
            var e = new EncounterEntry { faction = f, weight = w };
            if (!string.IsNullOrEmpty(boostFlag)) e.weightModifiers.Add(new FlagWeight { flag = boostFlag, addWeight = boost });
            return e;
        }

        static void Zones(Set s)
        {
            s.monastery = EditorUtil.Asset<ZoneDefinition>($"{D}/Zones/Monastery.asset", z =>
            { z.displayName = "Monastery"; z.encounterChance = 0f; z.levelRange = new Vector2Int(1, 1); });
            s.capitalRoad = EditorUtil.Asset<ZoneDefinition>($"{D}/Zones/CapitalRoad.asset", z =>
            {
                z.displayName = "Road to the Capital"; z.encounterChance = 0.25f; z.friendlyShare = 0.2f; z.levelRange = new Vector2Int(1, 3);
                z.entries.Add(Entry(s.bandits, 3));
                z.entries.Add(Entry(s.wildlife, 2));
                z.entries.Add(Entry(s.ulum, 0.5f, "UlumAware", 3f)); // Ulum start hunting the player once aware
                z.entries.Add(Entry(s.travelers, 1));
            });
            s.astralCourtyard = EditorUtil.Asset<ZoneDefinition>($"{D}/Zones/AstralMonastery.asset", z =>
            {
                z.displayName = "Astral Monastery"; z.plane = WorldPlane.Astral; z.encounterChance = 0.8f; z.friendlyShare = 0f; z.levelRange = new Vector2Int(2, 4);
                z.entries.Add(Entry(s.astralNatives, 4));
                z.entries.Add(Entry(s.ulum, 1, "UlumAware", 2f));
            });
            foreach (var z in new[] { s.capitalRoad, s.astralCourtyard })
                foreach (var e in z.entries)
                    if (!e.faction.zonesFoundIn.Contains(z)) { e.faction.zonesFoundIn.Add(z); EditorUtility.SetDirty(e.faction); }
        }
    }
}
