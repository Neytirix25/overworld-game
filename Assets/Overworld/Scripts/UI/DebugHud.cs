using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Overworld
{
    /// <summary>
    /// A play-test HUD drawn with IMGUI so it works with no UI art: bars, cooldowns, the utility bar (Tab),
    /// the level-up choice (L), the death choice, thought popups and test tools.
    /// Replace with a real UI Toolkit or uGUI HUD once the look is decided.
    /// </summary>
    public class DebugHud : MonoBehaviour
    {
        static DebugHud instance;

        [Header("Test tools")]
        public RelicDefinition testRelic;
        public FocusDefinition[] testFoci;

        struct ToastMsg { public string text; public Vector2 world; public float until; }
        readonly List<ToastMsg> toasts = new List<ToastMsg>();
        string thoughtTitle, thoughtText;
        bool thoughtIsMind;
        float thoughtUntil;
        float fadeUntil, fadeLength;
        bool utilityOpen, levelOpen;
        GearUpgrader upgrader;
        StatType? pickA, pickB;
        GUIStyle box, small, title;
        Texture2D white;

        public static bool MenuOpen => instance != null && (instance.utilityOpen || instance.levelOpen || instance.upgrader != null ||
                                                             (RespawnManager.Instance != null && RespawnManager.Instance.AwaitingChoice));

        void Awake() { instance = this; }

        public static void Toast(string text, Vector2 world)
        {
            if (instance == null) { Debug.Log(text); return; }
            instance.toasts.Add(new ToastMsg { text = text, world = world, until = Time.time + 2f });
        }

        public static void ShowThought(string who, string text, bool isMind = true)
        {
            if (instance == null) { Debug.Log($"{who}: {text}"); return; }
            instance.thoughtTitle = who; instance.thoughtText = text; instance.thoughtIsMind = isMind;
            instance.thoughtUntil = Time.time + 5f + text.Length * 0.03f;
        }

        public static void Fade(float seconds) { if (instance != null) { instance.fadeLength = seconds; instance.fadeUntil = Time.time + seconds; } }
        public static void ToggleUtilityBar() { if (instance != null) { instance.utilityOpen = !instance.utilityOpen; instance.levelOpen = false; instance.upgrader = null; } }
        public static void OpenUpgrader(GearUpgrader g) { if (instance != null) { instance.upgrader = g; instance.utilityOpen = false; instance.levelOpen = false; } }
        public static void ToggleLevelMenu() { if (instance != null) { instance.levelOpen = !instance.levelOpen; instance.utilityOpen = false; } }

        void Styles()
        {
            if (box != null) return;
            white = Texture2D.whiteTexture;
            box = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, wordWrap = true, fontSize = 12 };
            box.normal.textColor = Color.white;
            small = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            small.normal.textColor = Color.white;
            title = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold };
            title.normal.textColor = Color.white;
        }

        void Bar(Rect r, float frac, Color c, string label)
        {
            GUI.color = new Color(0, 0, 0, 0.6f); GUI.DrawTexture(r, white);
            GUI.color = c; GUI.DrawTexture(new Rect(r.x + 1, r.y + 1, (r.width - 2) * Mathf.Clamp01(frac), r.height - 2), white);
            GUI.color = Color.white; GUI.Label(new Rect(r.x + 4, r.y, r.width, r.height), label, small);
        }

        /// <summary>
        /// Temporary on-screen check for "can't move" (Dec 19): what the game sees from the keyboard and what
        /// the player body does with it. F1 hides it. Remove once movement is confirmed on the web build.
        /// </summary>
        static bool showMovementCheck = true;
        void MovementCheck(PlayerController player, float W)
        {
            var kb = Keyboard.current;
            if (kb != null && kb.f1Key.wasPressedThisFrame) showMovementCheck = !showMovementCheck;
            if (!showMovementCheck) return;
            var input = GameInput.Instance;
            var body = player.GetComponent<CharacterBody>();
            var rb = body != null ? body.Rigidbody : null;
            string keys = kb == null ? "no keyboard found" : (kb.anyKey.isPressed ? "a key is down" : "no key down");
            string wasd = kb == null ? "-" : $"{(kb.wKey.isPressed || kb.upArrowKey.isPressed ? "up " : "")}{(kb.sKey.isPressed || kb.downArrowKey.isPressed ? "down " : "")}{(kb.aKey.isPressed || kb.leftArrowKey.isPressed ? "left " : "")}{(kb.dKey.isPressed || kb.rightArrowKey.isPressed ? "right" : "")}";
            string text =
                $"Build {Application.version}   (F1 hides this)\n" +
                $"Keyboard: {keys}, move keys: {(wasd.Length > 0 ? wasd : "none")}\n" +
                $"Controls on: {(input != null && input.Gameplay != null && input.Gameplay.enabled ? "yes" : "NO")}   move input {player.LastMoveInput.x:0.00},{player.LastMoveInput.y:0.00}   speed {player.LastMoveSpeed:0.0}\n" +
                $"Body: {(rb == null ? "none" : rb.bodyType + (rb.simulated ? "" : " NOT simulated") + $" vel {rb.linearVelocity.x:0.0},{rb.linearVelocity.y:0.0}")}   pos {player.transform.position.x:0.0},{player.transform.position.y:0.0}\n" +
                $"Time scale {Time.timeScale:0.##}   focused {(Application.isFocused ? "yes" : "no")}   touch mode {(TouchControls.Active ? "yes" : "no")}";
            var r = new Rect(W - 480, 80, 470, 76);
            GUI.color = new Color(0, 0, 0, 0.65f); GUI.DrawTexture(r, white); GUI.color = Color.white;
            GUI.Label(new Rect(r.x + 6, r.y + 3, r.width - 12, r.height), text, small);
        }

        void OnGUI()
        {
            Styles();
            float scale = Screen.height / 540f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float W = Screen.width / scale, H = 540f;

            var player = PlayerController.Instance;
            if (player == null) return;
            var health = player.GetComponent<Health>();
            var stamina = player.GetComponent<Stamina>();
            var level = player.GetComponent<LevelProgression>();
            var wallet = player.GetComponent<Wallet>();
            var abilities = player.GetComponent<AbilityLoadout>();
            var explorer = player.GetComponent<ExplorerPowers>();
            var consumables = player.GetComponent<ConsumableUser>();
            var inventory = player.GetComponent<Inventory>();
            var tk = player.GetComponent<TelekinesisGrab>();

            // Vitals
            Bar(new Rect(10, 10, 200, 16), health.Fraction, new Color(0.85f, 0.2f, 0.25f), $"HP {health.Current:0}/{health.Max:0}");
            Bar(new Rect(10, 30, 200, 12), stamina.Current / Mathf.Max(0.01f, stamina.Max), new Color(0.3f, 0.85f, 0.4f), $"Stamina {stamina.Current:0.0}/{stamina.Max:0.0}");
            if (level != null) Bar(new Rect(10, 46, 200, 10), level.Xp / level.XpToNext, new Color(0.5f, 0.6f, 1f),
                $"Lv {level.Level}" + (level.UnspentLevelUps > 0 ? $"  ({level.UnspentLevelUps} level-up, press L)" : ""));
            if (wallet != null) GUI.Label(new Rect(10, 58, 260, 18), $"Gold {wallet.Gold}   {CurrencyInfo.Name(Currency.Prism, 2)} {wallet.Prisms}", small);

            // Where am I
            var wm = WorldManager.Instance;
            var ed = EncounterDirector.Instance;
            string where = (wm != null && wm.Current != null ? wm.Current.displayName : "?") + $"  [{PlaneManager.CurrentPlane}]";
            GUI.Label(new Rect(W - 330, 10, 320, 18), where, title);
            if (ed != null && !TouchControls.Active) GUI.Label(new Rect(W - 330, 28, 320, 32), $"Encounter: {ed.LastResult}\nchance {ed.LastChance:P0}, roll {ed.LastRoll:0.00}", small);
            if (ed != null && TouchControls.Active) GUI.Label(new Rect(W - 330, 28, 320, 18), $"Encounter: {ed.LastResult}", small);
            if (tk != null && tk.Held != null) GUI.Label(new Rect(W - 330, 60, 320, 18), $"Holding {tk.Held.name} (click to throw)", small);

            MovementCheck(player, W);

            if (!TouchControls.Active && Time.realtimeSinceStartup < 30f)
                GUI.Label(new Rect(10, 78, 360, 18), "Move: WASD or arrow keys. Click the game first if keys do nothing.", small);

            if (TouchControls.Portrait) return; // the rotate prompt covers the screen

            // Ability row (moves up under the vitals on phones, out of the way of the touch buttons)
            float x = W / 2 - 250, y = TouchControls.Active ? 82 : H - 52;
            if (abilities != null)
            {
                for (int i = 0; i < AbilityLoadout.Slots; i++) Slot(ref x, y, (i + 1).ToString(), abilities.equipped[i], abilities);
                Slot(ref x, y, "5", abilities.ultimate, abilities);
            }
            if (explorer != null)
            {
                x += 10;
                SlotText(ref x, y, "Q", explorer.quickA != null ? explorer.quickA.displayName : "-", 0);
                SlotText(ref x, y, "E", explorer.quickB != null ? explorer.quickB.displayName : "-", 0);
            }
            if (consumables != null && inventory != null)
            {
                x += 10;
                string[] keys = { "Z", "X", "C" };
                for (int i = 0; i < 3; i++)
                {
                    var c = inventory.FirstConsumable((ConsumableCategory)i);
                    string n = c != null ? $"{c.displayName} x{inventory.Count(c)}" : ((ConsumableCategory)i).ToString();
                    SlotText(ref x, y, keys[i], n, consumables.CooldownRemaining((ConsumableCategory)i));
                }
            }

            // Thought / dialogue popup
            if (Time.time < thoughtUntil && !string.IsNullOrEmpty(thoughtText))
            {
                var r = new Rect(W / 2 - 220, TouchControls.Active ? 130 : H - 150, 440, 88);
                GUI.color = thoughtIsMind ? new Color(0.7f, 0.6f, 1f) : Color.white;
                GUI.Box(r, "", box);
                GUI.color = Color.white;
                GUI.Label(new Rect(r.x + 8, r.y + 4, r.width - 16, 18), thoughtIsMind ? $"{thoughtTitle}'s thoughts" : thoughtTitle, title);
                GUI.Label(new Rect(r.x + 8, r.y + 24, r.width - 16, r.height - 28), thoughtText, small);
            }

            // Toasts in world space
            var cam = Camera.main;
            toasts.RemoveAll(t => Time.time > t.until);
            if (cam != null)
                foreach (var t in toasts)
                {
                    Vector3 sp = cam.WorldToScreenPoint(t.world + Vector2.up * (1.4f + (2f - (t.until - Time.time)) * 0.4f));
                    GUI.Label(new Rect(sp.x / scale - 120, (Screen.height - sp.y) / scale, 240, 20), t.text, small);
                }

            if (utilityOpen) UtilityPanel(W, explorer, player, inventory);
            if (levelOpen && level != null) LevelPanel(W, level, player.GetComponent<CharacterStats>());
            if (upgrader != null) UpgradePanel(W, player);
            if (RespawnManager.Instance != null && RespawnManager.Instance.AwaitingChoice) DeathPanel(W, H);

            if (Time.time < fadeUntil)
            {
                GUI.color = new Color(0, 0, 0, (fadeUntil - Time.time) / Mathf.Max(0.01f, fadeLength));
                GUI.DrawTexture(new Rect(0, 0, W, H), white);
                GUI.color = Color.white;
            }
        }

        void Slot(ref float x, float y, string key, PowerDefinition p, AbilityLoadout a)
            => SlotText(ref x, y, key, p != null ? p.displayName : "-", p != null ? a.CooldownRemaining(p) : 0);

        void SlotText(ref float x, float y, string key, string label, float cooldown)
        {
            var r = new Rect(x, y, 56, 42);
            GUI.Box(r, "", box);
            GUI.Label(new Rect(r.x + 3, r.y + 1, 20, 14), key, title);
            GUI.Label(new Rect(r.x + 3, r.y + 15, 52, 28), label, small);
            if (cooldown > 0)
            {
                GUI.color = new Color(0, 0, 0, 0.6f); GUI.DrawTexture(r, white); GUI.color = Color.white;
                GUI.Label(new Rect(r.x + 18, r.y + 12, 40, 20), cooldown.ToString("0.0"), title);
            }
            x += 60;
        }

        Vector2 utilScroll;
        void UtilityPanel(float W, ExplorerPowers explorer, PlayerController player, Inventory inventory)
        {
            var r = new Rect(W / 2 - 230, 70, 460, 330);
            GUI.Box(r, "", box);
            GUILayout.BeginArea(new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 12));
            utilScroll = GUILayout.BeginScrollView(utilScroll);
            GUILayout.Label("Utility bar (Tab to close)", title);
            if (explorer != null)
                foreach (var k in explorer.known)
                {
                    if (k.power == null) continue;
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"{k.power.displayName}  rank {k.rank}", small, GUILayout.Width(170));
                    if (GUILayout.Button("Set Q")) explorer.quickA = k.power;
                    if (GUILayout.Button("Set E")) explorer.quickB = k.power;
                    if (GUILayout.Button("rank -")) explorer.SetRank(k.power, k.rank - 1);
                    if (GUILayout.Button("rank +")) explorer.SetRank(k.power, k.rank + 1);
                    GUILayout.EndHorizontal();
                }

            GUILayout.Space(6);
            GUILayout.Label("Test tools", title);
            var talents = player.GetComponent<MartialTalents>();
            var tk = player.GetComponent<TelekinesisGrab>();
            var equipment = player.GetComponent<Equipment>();
            GUILayout.BeginHorizontal();
            if (talents != null && GUILayout.Button($"Shield node rank {talents.shieldRank} (+1)")) talents.SetShieldRank((talents.shieldRank + 1) % 4);
            if (tk != null && GUILayout.Button($"Choking Grasp {tk.chokingGraspRank} (+1)")) tk.chokingGraspRank = (tk.chokingGraspRank + 1) % 3;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (equipment != null && testRelic != null)
            {
                bool on = equipment.GetRelic(0)?.definition == testRelic;
                if (GUILayout.Button(on ? $"Remove {testRelic.displayName}" : $"Equip {testRelic.displayName}"))
                {
                    if (on) equipment.UnequipRelic(0); else equipment.EquipRelic(new ItemInstance(testRelic, 1, Rarity.Artifact), 0);
                }
            }
            if (equipment != null && GUILayout.Button($"Unlock relic slot ({equipment.UnlockedRelicSlots}/3)")) equipment.UnlockRelicSlot();
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(StoryFlags.Has("UlumAware") ? "Ulum aware: yes" : "Ulum aware: no"))
            {
                if (StoryFlags.Has("UlumAware")) StoryFlags.Clear("UlumAware"); else StoryFlags.Set("UlumAware");
            }
            if (GUILayout.Button("+100 XP")) player.GetComponent<LevelProgression>()?.AddXp(100);
            GUILayout.EndHorizontal();
            if (equipment != null && testFoci != null)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("Focus:", small, GUILayout.Width(40));
                if (GUILayout.Button("None")) equipment.Unequip(EquipSlot.Focus);
                foreach (var f in testFoci) if (f != null && GUILayout.Button(f.displayName)) equipment.Equip(new ItemInstance(f, 1, f.rarity));
                GUILayout.EndHorizontal();
            }
            if (inventory != null && inventory.equipmentBag.Count > 0 && equipment != null)
            {
                GUILayout.Label("Bag", title);
                for (int i = inventory.equipmentBag.Count - 1; i >= 0; i--)
                {
                    var it = inventory.equipmentBag[i];
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(it.Label, small, GUILayout.Width(300));
                    if (GUILayout.Button("Equip"))
                    {
                        inventory.equipmentBag.RemoveAt(i);
                        var old = equipment.Equip(it);
                        if (old != null) inventory.AddEquipment(old);
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void LevelPanel(float W, LevelProgression level, CharacterStats stats)
        {
            var r = new Rect(W / 2 - 180, 90, 360, 250);
            GUI.Box(r, "", box);
            GUILayout.BeginArea(new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 12));
            GUILayout.Label($"Level {level.Level}: {level.UnspentLevelUps} level-up(s) to spend (L to close)", title);
            GUILayout.Label("Pick two different stats for +1% each.", small);
            foreach (var s in LevelProgression.PickableStats)
            {
                bool chosen = pickA == s || pickB == s;
                GUILayout.BeginHorizontal();
                if (GUILayout.Toggle(chosen, $"{s} (picked {stats.LevelPicks(s)}x)") != chosen)
                {
                    if (chosen) { if (pickA == s) pickA = null; else pickB = null; }
                    else if (pickA == null) pickA = s; else pickB = s;
                }
                GUILayout.EndHorizontal();
            }
            GUI.enabled = level.UnspentLevelUps > 0 && pickA != null && pickB != null;
            if (GUILayout.Button("Confirm") && level.TrySpend(pickA.Value, pickB.Value)) { pickA = null; pickB = null; }
            GUI.enabled = true;
            GUILayout.Label($"Max HP {stats.MaxHealth:0}  Stamina {stats.MaxStamina:0.0}  Damage x{stats.DamageMultiplier():0.00}\n" +
                            $"CDR {stats.CooldownReductionPercent:0.#}%  Crit {stats.CritChancePercent:0.#}%", small);
            GUILayout.EndArea();
        }

        void UpgradePanel(float W, PlayerController player)
        {
            if (Vector2.Distance(player.transform.position, upgrader.transform.position) > 2.5f) { upgrader = null; return; }
            var equipment = player.GetComponent<Equipment>();
            var wallet = player.GetComponent<Wallet>();
            var r = new Rect(W / 2 - 210, 90, 420, 260);
            GUI.Box(r, "", box);
            GUILayout.BeginArea(new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 12));
            GUILayout.BeginHorizontal();
            GUILayout.Label(upgrader.displayName, title);
            if (GUILayout.Button("Close", GUILayout.Width(60))) upgrader = null;
            GUILayout.EndHorizontal();
            if (upgrader == null || equipment == null) { GUILayout.EndArea(); return; }
            bool any = false;
            foreach (var item in new List<ItemInstance>(equipment.AllEquipped()))
            {
                any = true;
                var cur = GearUpgrader.CurrencyFor(item);
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{item.Label} +{item.upgradeLevel}", small, GUILayout.Width(250));
                GUI.enabled = upgrader.Handles(item) && item.upgradeLevel < GameBalance.Get.maxUpgradeLevel;
                if (GUILayout.Button($"Upgrade ({GearUpgrader.CostFor(item)} {CurrencyInfo.Name(cur, GearUpgrader.CostFor(item))})"))
                    if (!upgrader.TryUpgrade(item, wallet, equipment)) Toast("Not enough " + CurrencyInfo.Name(cur, 2), player.transform.position);
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
            if (!any) GUILayout.Label("Nothing equipped to upgrade.", small);
            GUILayout.EndArea();
        }

        void DeathPanel(float W, float H)
        {
            var rm = RespawnManager.Instance;
            var r = new Rect(W / 2 - 150, H / 2 - 60, 300, 120);
            GUI.Box(r, "", box);
            GUI.Label(new Rect(r.x + 10, r.y + 8, 280, 20), "You fell. Where do you want to return?", title);
            GUI.enabled = rm.HasCheckpoint;
            if (GUI.Button(new Rect(r.x + 10, r.y + 40, 280, 30), "Last checkpoint")) rm.RespawnAtCheckpoint();
            GUI.enabled = true;
            if (GUI.Button(new Rect(r.x + 10, r.y + 78, 280, 30), $"Start of {rm.AreaName}")) rm.RespawnAtAreaStart();
        }
    }
}
