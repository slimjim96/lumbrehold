using UnityEngine;

namespace LUMBREHOLD
{
    /// <summary>
    /// Zero-setup rough-draft HUD, Character Select, NPC Dialogue, and Skill/Gear Panel.
    /// Uses Unity IMGUI so you can drop scripts into any blank Unity scene and play immediately.
    /// </summary>
    public class PrototypeHUD : MonoBehaviour
    {
        public static bool IsBlockingGameplayInput { get; private set; }

        private HeroClass _pickClass = HeroClass.Warrior;
        private HeroLineage _pickLineage = HeroLineage.SylvanFoxkin;
        private bool _showSkillPanel;
        private bool _showDialogue;
        private InteractableKind _activeDialogue;

        private PlayerControllerIso _player;
        private IsoCameraFollow _camFollow;
        private WorldInteractable _nearestInteractable;

        private void Update()
        {
            var mgr = QuestAndLootManager.Instance;
            if (mgr == null) return;

            if (_player == null) _player = FindFirstObjectByType<PlayerControllerIso>();
            if (_camFollow == null) _camFollow = FindFirstObjectByType<IsoCameraFollow>();

            if (!mgr.GameStarted)
            {
                IsBlockingGameplayInput = true;
                return;
            }

            bool puzzleOpen = WaygatePuzzleSystem.Instance != null && WaygatePuzzleSystem.Instance.IsPuzzleOpen;
            if (!puzzleOpen && (IsoInput.GetKeyDown(IsoKey.K) || IsoInput.GetKeyDown(IsoKey.Tab)))
            {
                _showSkillPanel = !_showSkillPanel;
                if (_showSkillPanel) _showDialogue = false;
            }

            if (IsoInput.GetKeyDown(IsoKey.Escape))
            {
                _showSkillPanel = false;
                _showDialogue = false;
            }

            IsBlockingGameplayInput = _showSkillPanel || _showDialogue || puzzleOpen;

            // Find closest nearby interactable
            _nearestInteractable = null;
            float bestDist = float.MaxValue;
            if (_player != null)
            {
                foreach (var item in FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None))
                {
                    if (item.IsPlayerInRange())
                    {
                        float d = Vector3.Distance(_player.transform.position, item.transform.position);
                        if (d < bestDist) { bestDist = d; _nearestInteractable = item; }
                    }
                }
            }

            if (!IsBlockingGameplayInput && _nearestInteractable != null && IsoInput.GetKeyDown(IsoKey.F))
            {
                _nearestInteractable.TriggerInteract(this);
            }
        }

        public void OpenDialogue(InteractableKind kind)
        {
            _activeDialogue = kind;
            _showDialogue = true;
            _showSkillPanel = false;
        }

        private void OnGUI()
        {
            var mgr = QuestAndLootManager.Instance;
            if (mgr == null) return;

            if (!mgr.GameStarted)
            {
                DrawCharacterSelect(mgr);
                return;
            }

            DrawTopLeftStatus(mgr);
            DrawTopRightQuestTracker(mgr);
            DrawBottomActionBar(mgr);

            if (!IsBlockingGameplayInput && _nearestInteractable != null)
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 165, Screen.height - 145, 330, 34),
                    $"[F] {_nearestInteractable.PromptLabel}");
            }

            if (mgr.ToastTimer > 0f && !string.IsNullOrEmpty(mgr.ToastMessage))
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 280, 18, 560, 36), mgr.ToastMessage);
            }

            if (_showDialogue) DrawDialoguePopup(mgr);
            if (_showSkillPanel) DrawSkillAndGearPanel(mgr);
        }

        private void DrawCharacterSelect(QuestAndLootManager mgr)
        {
            float w = 480f, h = 360f;
            Rect box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.Box(box, "LUMBREHOLD — Board 1 Greybox Prototype");

            GUILayout.BeginArea(new Rect(box.x + 24, box.y + 42, w - 48, h - 56));
            GUILayout.Label("1. Choose Class:");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(_pickClass == HeroClass.Warrior ? "[X] Warrior (Steel & Shield)" : "Warrior (Steel & Shield)", GUILayout.Height(36)))
                _pickClass = HeroClass.Warrior;
            if (GUILayout.Button(_pickClass == HeroClass.Mage ? "[X] Mage (Fire & Runes)" : "Mage (Fire & Runes)", GUILayout.Height(36)))
                _pickClass = HeroClass.Mage;
            GUILayout.EndHorizontal();

            GUILayout.Space(16);
            GUILayout.Label("2. Choose Hero Lineage:");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(_pickLineage == HeroLineage.MaleHuman ? "[X] Male Human" : "Male Human", GUILayout.Height(34)))
                _pickLineage = HeroLineage.MaleHuman;
            if (GUILayout.Button(_pickLineage == HeroLineage.FemaleHuman ? "[X] Female Human" : "Female Human", GUILayout.Height(34)))
                _pickLineage = HeroLineage.FemaleHuman;
            if (GUILayout.Button(_pickLineage == HeroLineage.SylvanFoxkin ? "[X] Sylvan Fox-kin" : "Sylvan Fox-kin", GUILayout.Height(34)))
                _pickLineage = HeroLineage.SylvanFoxkin;
            GUILayout.EndHorizontal();

            GUILayout.Space(20);
            GUILayout.Label("Controls: WASD Move | LMB Attack | RMB Block/Ward | Q & E Skills | Space Dodge/Blink | F Interact | K Skills");

            GUILayout.Space(18);
            if (GUILayout.Button("ENTER BRAMBLEHEARTH TAVERN", GUILayout.Height(46)))
            {
                mgr.InitializeStarterGear(_pickClass, _pickLineage);
                if (_player != null) _player.BuildGreyboxAvatar(_pickClass, _pickLineage);
            }
            GUILayout.EndArea();
        }

        private void DrawTopLeftStatus(QuestAndLootManager mgr)
        {
            if (_player == null) return;
            GUI.Box(new Rect(14, 14, 275, 112), $"{mgr.SelectedLineage} {mgr.SelectedClass}  (Lv.{mgr.Level})");
            DrawBar(new Rect(24, 42, 255, 18), _player.CurrentHP / _player.MaxHP, new Color(0.82f, 0.2f, 0.2f), $"HP: {Mathf.CeilToInt(_player.CurrentHP)} / {Mathf.CeilToInt(_player.MaxHP)}");
            string resLabel = _player.IsWarrior ? "STAM" : "MANA";
            Color resCol = _player.IsWarrior ? new Color(0.85f, 0.62f, 0.16f) : new Color(0.18f, 0.72f, 0.92f);
            DrawBar(new Rect(24, 66, 255, 18), _player.CurrentResource / _player.MaxResource, resCol, $"{resLabel}: {Mathf.CeilToInt(_player.CurrentResource)} / {Mathf.CeilToInt(_player.MaxResource)}");
            GUI.Label(new Rect(24, 92, 260, 22), $"XP: {mgr.CurrentXP}/{mgr.XPToNextLevel}  |  Gold: {mgr.Gold}g  |  SP: {mgr.SkillPoints}");
        }

        private void DrawTopRightQuestTracker(QuestAndLootManager mgr)
        {
            float w = 310f;
            GUI.Box(new Rect(Screen.width - w - 14, 14, w, 128), "Bramblehearth — Board 1");
            GUI.Label(new Rect(Screen.width - w - 4, 40, w - 20, 74), mgr.GetQuestTrackerText());

            if (_camFollow != null && GUI.Button(new Rect(Screen.width - w - 4, 112, 160, 24),
                _camFollow.UseOrthographic ? "Cam: Ortho (Toggle)" : "Cam: Iso Persp (Toggle)"))
            {
                _camFollow.UseOrthographic = !_camFollow.UseOrthographic;
                _camFollow.ApplyProjection();
            }

            string kText = mgr.SkillPoints > 0 ? $"[K] Skills ({mgr.SkillPoints}!)" : "[K] Gear & Skills";
            if (GUI.Button(new Rect(Screen.width - 145, 112, 125, 24), kText))
            {
                _showSkillPanel = !_showSkillPanel;
            }
        }

        private void DrawBottomActionBar(QuestAndLootManager mgr)
        {
            if (_player == null) return;
            float w = 680f;
            Rect r = new Rect((Screen.width - w) * 0.5f, Screen.height - 76, w, 62);
            GUI.Box(r, "");

            string qName = _player.IsWarrior ? "Q: Bash" : "Q: Flame";
            string eName = _player.IsWarrior ? "E: Leap" : "E: Roots";
            string rmbName = _player.IsWarrior ? "RMB: Block/Parry" : "RMB: Ward";
            string spName = _player.IsWarrior ? "Space: Roll" : "Space: Blink";

            string qCd = _player.QCooldownRemaining > 0.1f ? $" ({_player.QCooldownRemaining:F1}s)" : "";
            string eCd = _player.ECooldownRemaining > 0.1f ? $" ({_player.ECooldownRemaining:F1}s)" : "";

            GUI.Label(new Rect(r.x + 16, r.y + 10, w - 32, 22),
                $"[LMB] Attack   |   [{rmbName}]   |   [{qName}{qCd}]   |   [{eName}{eCd}]   |   [{spName}]");
            GUI.Label(new Rect(r.x + 16, r.y + 34, w - 32, 22),
                $"[1] Potion x{mgr.HealthPotions}  |  [2] Tonic x{mgr.Tonics}  |  Ingots: {mgr.IronIngots}  |  Shards: {mgr.RunicShards}  |  Hint Sparks: {mgr.LanternSparks}");
        }

        private void DrawDialoguePopup(QuestAndLootManager mgr)
        {
            float w = 540f, h = 220f;
            Rect box = new Rect((Screen.width - w) * 0.5f, Screen.height - h - 92, w, h);
            GUI.Box(box, _activeDialogue.ToString());

            GUILayout.BeginArea(new Rect(box.x + 18, box.y + 34, w - 36, h - 46));
            switch (_activeDialogue)
            {
                case InteractableKind.MarenInnkeeper:
                    GUILayout.Label("Maren (Innkeeper): \"Welcome by the fire! The roots shook last night and bandits cut off the northern road. Could you clear the barricade and check the old Waygate?\"");
                    GUILayout.Space(10);
                    if (!mgr.MainQuestAccepted && GUILayout.Button("Accept Main Quest: Unblock the Northern Road"))
                    {
                        mgr.MainQuestAccepted = true;
                        mgr.ShowToast("Main Quest Accepted: Unblock the Northern Road!");
                    }
                    if (!mgr.HasWellFedBuff && GUILayout.Button("Buy Cozy Tavern Meal (15g — Regen & +15 Max HP)"))
                    {
                        if (mgr.Gold >= 15)
                        {
                            mgr.Gold -= 15;
                            mgr.HasWellFedBuff = true;
                            if (_player != null) { _player.MaxHP += 15f; _player.CurrentHP = _player.MaxHP; }
                            mgr.ShowToast("Well-Fed! (+15 Max HP & steady hearth regen)");
                        }
                    }
                    if (!mgr.MarenRumorHeard && GUILayout.Button("Ask for a Rumor (Free)"))
                    {
                        mgr.MarenRumorHeard = true;
                        mgr.ShowToast("Rumor: Jump or Blink onto the floating mossy tile off the Lower Road for a hidden chest!", 5.5f);
                    }
                    break;

                case InteractableKind.TorinBlacksmith:
                    if (!mgr.ForgeQuestAccepted)
                    {
                        GUILayout.Label("Torin (Blacksmith): \"Bandits and a foul Moss-Boar ran off with my iron crate down at the Millstream! Fetch it and I'll temper your weapon for free.\"");
                        if (GUILayout.Button("Accept Side Quest: The Cold Forge"))
                        {
                            mgr.ForgeQuestAccepted = true;
                            mgr.ShowToast("Side Quest Accepted: Recover Torin's Iron Crate at Millstream!");
                        }
                    }
                    else if (mgr.HasTorinCrate && !mgr.ForgeQuestCompleted)
                    {
                        GUILayout.Label("Torin: \"By the hearth, you got my iron back! Hand over your weapon—let's put a proper edge on it!\"");
                        if (GUILayout.Button("Turn In Crate (+65 XP & Temper Weapon to +1)"))
                        {
                            mgr.CompleteForgeQuest();
                            _showDialogue = false;
                        }
                    }
                    else
                    {
                        GUILayout.Label($"Torin: \"Your {mgr.WeaponName} is humming nicely. Bring me 2 Ingots or Shards & 50g for another temper!\"");
                        if (GUILayout.Button("Temper Weapon Again (+4 Dmg — 50g + 2 Mats)"))
                        {
                            bool canPay = mgr.Gold >= 50 && (mgr.IronIngots >= 2 || mgr.RunicShards >= 2);
                            if (canPay)
                            {
                                mgr.Gold -= 50;
                                if (mgr.IronIngots >= 2) mgr.IronIngots -= 2; else mgr.RunicShards -= 2;
                                mgr.WeaponBonusDamage += 4;
                                mgr.WeaponTemperLevel++;
                                mgr.ShowToast($"Tempered weapon to +{mgr.WeaponTemperLevel}!");
                            }
                            else mgr.ShowToast("Need 50g and 2 Iron Ingots or 2 Runic Shards.");
                        }
                    }
                    break;

                case InteractableKind.PipPeddler:
                    GUILayout.Label("Pip (Market Peddler): \"Potions, tonics, and Lantern Sparks for those weird humming stones! Look, I don't ask why the moss whispers, I just sell supplies.\"");
                    if (GUILayout.Button("Buy Health Potion (20g)"))
                    {
                        if (mgr.Gold >= 20 && mgr.HealthPotions < 5) { mgr.Gold -= 20; mgr.HealthPotions++; }
                    }
                    if (GUILayout.Button("Buy Stamina/Mana Tonic (20g)"))
                    {
                        if (mgr.Gold >= 20 && mgr.Tonics < 5) { mgr.Gold -= 20; mgr.Tonics++; }
                    }
                    if (GUILayout.Button("Buy Lantern Spark — Puzzle Hint (10g)"))
                    {
                        if (mgr.Gold >= 10) { mgr.Gold -= 10; mgr.LanternSparks++; mgr.ShowToast("Bought +1 Lantern Spark!"); }
                    }
                    break;

                case InteractableKind.NoticeBoard:
                    GUILayout.Label("Town Notice Board — Pinned Contract: \"BOUNTY: Grimfang the Bandit Captain — 100 Gold Reward!\"");
                    if (!mgr.BountyAccepted && GUILayout.Button("Take Bounty Contract"))
                    {
                        mgr.BountyAccepted = true;
                        mgr.ShowToast("Bounty Accepted: Defeat Grimfang at the Northern Roadblock!");
                    }
                    else if (mgr.BountyAccepted && mgr.GrimfangDefeated && !mgr.BountyTurnedIn && GUILayout.Button("Claim 100g Bounty Reward (+50 XP)"))
                    {
                        mgr.BountyTurnedIn = true;
                        mgr.Gold += 100;
                        mgr.AddXP(50);
                        mgr.ShowToast("Bounty Claimed! +100 Gold & +50 XP!");
                    }
                    break;

                case InteractableKind.WaygateShard:
                    GUILayout.Label("You touch the pulsing cyan Root-Shard! A mossy stone tile lifts gently into the mist. Elder Rowan calls out: \"The First Hearthstone is broken deep inside Whisperwood... and hunters say poachers trapped a silver-grey wolf nearby!\"");
                    GUILayout.Space(8);
                    GUILayout.Label("BOARD 1 COMPLETE — Ready to prototype Board 2: Deep Whisperwood & Bramble the Wolf!");
                    break;
            }

            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Close (Esc)")) _showDialogue = false;
            GUILayout.EndArea();
        }

        private void DrawSkillAndGearPanel(QuestAndLootManager mgr)
        {
            float w = 620f, h = 390f;
            Rect box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.Box(box, $"Hero Gear & Skill Tree  (Available Skill Points: {mgr.SkillPoints})");

            GUILayout.BeginArea(new Rect(box.x + 18, box.y + 36, w - 36, h - 50));
            GUILayout.BeginHorizontal();

            // Left column: 4-slot Equipment
            GUILayout.BeginVertical(GUILayout.Width(250));
            GUILayout.Label("=== 4-SLOT EQUIPMENT ===");
            GUILayout.Label($"Weapon:   {mgr.WeaponName}");
            GUILayout.Label($"Off-Hand: {mgr.OffHandName}");
            GUILayout.Label($"Armor:    {mgr.ArmorName}");
            GUILayout.Label($"Ring:     {mgr.RingName}");
            GUILayout.Space(12);
            GUILayout.Label("=== MATERIALS ===");
            GUILayout.Label($"Gold: {mgr.Gold}g | Ingots: {mgr.IronIngots} | Shards: {mgr.RunicShards}");
            GUILayout.EndVertical();

            // Right column: 6-Node + Capstone Skill Tree
            GUILayout.BeginVertical();
            GUILayout.Label(mgr.SelectedClass == HeroClass.Warrior ? "=== WARRIOR SKILLS ===" : "=== MAGE SKILLS ===");
            string[] skills = mgr.SelectedClass == HeroClass.Warrior
                ? new[] { "Staggering Parry", "Wide Cleave", "Hearthplate Grit", "Quake Slam", "Shatter Bash", "Relentless Stride", "Ironbark Fury" }
                : new[] { "Searing Embers", "Chain Spark", "Wildfire Pop", "Thornguard Roots", "Blink Nova", "Mirror Ward", "Hearthtempest" };

            for (int i = 0; i < skills.Length; i++)
            {
                string s = skills[i];
                bool owned = mgr.HasSkill(s);
                bool isCap = i == skills.Length - 1;
                bool canCap = !isCap || mgr.UnlockedSkills.Count >= 3;
                string label = owned ? $"[OWNED] {s}" : (isCap && !canCap ? $"[LOCKED - Need 3 pts] {s}" : $"Unlock: {s}");

                GUI.enabled = !owned && mgr.SkillPoints > 0 && canCap;
                if (GUILayout.Button(label, GUILayout.Height(30)))
                    mgr.UnlockSkill(s);
                GUI.enabled = true;
            }
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Close (K / Esc)", GUILayout.Height(30))) _showSkillPanel = false;
            GUILayout.EndArea();
        }

        private void DrawBar(Rect rect, float pct, Color fillCol, string text)
        {
            pct = Mathf.Clamp01(pct);
            Color prev = GUI.color;
            GUI.color = new Color(0.12f, 0.12f, 0.12f, 0.9f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = fillCol;
            GUI.DrawTexture(new Rect(rect.x + 2, rect.y + 2, (rect.width - 4) * pct, rect.height - 4), Texture2D.whiteTexture);
            GUI.color = prev;
            GUI.Label(new Rect(rect.x + 6, rect.y, rect.width, rect.height), text);
        }
    }
}
