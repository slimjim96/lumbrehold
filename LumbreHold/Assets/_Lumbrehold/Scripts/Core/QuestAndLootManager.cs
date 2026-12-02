using System.Collections.Generic;
using UnityEngine;

namespace LUMBREHOLD
{
    /// <summary>
    /// Lightweight central state for Board 1 quests, 4-slot equipment,
    /// simple materials, and Level 1-10 progression.
    /// </summary>
    public class QuestAndLootManager : MonoBehaviour
    {
        public static QuestAndLootManager Instance { get; private set; }

        [Header("Hero Meta")]
        public HeroClass SelectedClass = HeroClass.Warrior;
        public HeroLineage SelectedLineage = HeroLineage.SylvanFoxkin;
        public bool GameStarted;

        [Header("Progression")]
        public int Level = 1;
        public int CurrentXP = 0;
        public int XPToNextLevel = 100;
        public int SkillPoints = 0;
        public HashSet<string> UnlockedSkills = new HashSet<string>();

        [Header("4-Slot Equipment")]
        public string WeaponName = "Weathered Broadsword";
        public int WeaponBonusDamage = 0;
        public int WeaponTemperLevel = 0;
        public string OffHandName = "Roped Oak Shield";
        public string ArmorName = "Traveler's Tunic";
        public string RingName = "(Empty Ring Slot)";
        public float MoveSpeedBonus = 0f;

        [Header("Bag & Economy")]
        public int Gold = 40;
        public int HealthPotions = 2;
        public int Tonics = 2;
        public int IronIngots = 0;
        public int RunicShards = 0;
        public int LanternSparks = 2; // Hint currency (like Puzzle Agent gum / hint coins!)
        public bool HasWellFedBuff = false;

        [Header("Board 1 Quest & Mystery Flags")]
        public bool MainQuestAccepted = false;
        public bool GrimfangDefeated = false;
        public bool WaygateInspected = false;
        public bool ClueVillageFound = false;
        public bool ClueMillstreamFound = false;
        public bool ObeliskPuzzleSolved = false;

        public bool ForgeQuestAccepted = false;
        public bool HasTorinCrate = false;
        public bool ForgeQuestCompleted = false;

        public bool BountyAccepted = false;
        public bool BountyTurnedIn = false;

        public bool SecretChestOpened = false;
        public bool MarenRumorHeard = false;

        [Header("Transient Toast Message")]
        public string ToastMessage = "";
        public float ToastTimer = 0f;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            if (ToastTimer > 0f) ToastTimer -= Time.deltaTime;
        }

        public void InitializeStarterGear(HeroClass heroClass, HeroLineage lineage)
        {
            SelectedClass = heroClass;
            SelectedLineage = lineage;
            GameStarted = true;

            if (heroClass == HeroClass.Warrior)
            {
                WeaponName = "Bramblehearth Broadsword";
                OffHandName = "Roped Oak Shield";
                ArmorName = "Iron-Studded Brigandine";
            }
            else
            {
                WeaponName = "Moss-Carved Staff";
                OffHandName = "Lantern of Warmth";
                ArmorName = "Whisperwood Robes";
            }

            ShowToast($"Welcome to Bramblehearth, {lineage} {heroClass}! Talk to Maren (F).");
        }

        public void ShowToast(string msg, float duration = 4f)
        {
            ToastMessage = msg;
            ToastTimer = duration;
            Debug.Log($"[LUMBREHOLD] {msg}");
        }

        public void AddXP(int amount)
        {
            CurrentXP += amount;
            while (CurrentXP >= XPToNextLevel && Level < 10)
            {
                CurrentXP -= XPToNextLevel;
                Level++;
                SkillPoints++;
                XPToNextLevel = Mathf.RoundToInt(XPToNextLevel * 1.4f);

                var player = FindFirstObjectByType<PlayerControllerIso>();
                if (player != null) player.OnLevelUp();

                ShowToast($"LEVEL UP! Reached Level {Level} (+1 Skill Point — Press K)!", 5f);
            }
        }

        public bool UnlockSkill(string skillId)
        {
            if (SkillPoints <= 0 || UnlockedSkills.Contains(skillId)) return false;
            SkillPoints--;
            UnlockedSkills.Add(skillId);
            ShowToast($"Unlocked Skill: {skillId}!");
            return true;
        }

        public bool HasSkill(string skillId) => UnlockedSkills.Contains(skillId);

        public void OnEnemyKilled(string enemyType, int xpReward, int goldReward)
        {
            Gold += goldReward;
            AddXP(xpReward);

            if (enemyType == "Grimfang")
            {
                GrimfangDefeated = true;
                if (SelectedClass == HeroClass.Warrior)
                {
                    OffHandName = "Fine Iron Buckler (+Guard)";
                    IronIngots += 2;
                }
                else
                {
                    OffHandName = "Fine Emberwood Focus (+Spell)";
                    RunicShards += 2;
                }
                ShowToast("Grimfang defeated! Inspect the pulsing cyan Waygate ahead (F).", 5.5f);
            }
        }

        public void CompleteForgeQuest()
        {
            ForgeQuestCompleted = true;
            HasTorinCrate = false;
            WeaponTemperLevel = 1;
            WeaponBonusDamage += 6;
            if (!WeaponName.Contains("+1")) WeaponName += " +1";
            IronIngots += 1;
            RunicShards += 1;
            AddXP(65);
            ShowToast($"The Cold Forge Complete! Torin tempered {WeaponName} (+6 Dmg)!", 5f);
        }

        public void OpenSecretChest()
        {
            if (SecretChestOpened) return;
            SecretChestOpened = true;
            RingName = "Miller's Copper Band (+15% Speed)";
            MoveSpeedBonus = 1.2f;
            RunicShards += 1;
            LanternSparks += 1;
            Gold += 30;
            AddXP(35);
            ShowToast("Secret Chest! Found Miller's Copper Band (+15% Speed), +1 Lantern Spark & 30g!", 5f);
        }

        public string GetQuestTrackerText()
        {
            int clues = (ClueVillageFound ? 1 : 0) + (ClueMillstreamFound ? 1 : 0);
            string mainObj;
            if (!MainQuestAccepted) mainObj = "• Talk to Maren inside the Tavern (F)";
            else if (!GrimfangDefeated) mainObj = $"• Clear Bandit Roadblock & gather Clues ({clues}/2)";
            else if (!WaygateInspected) mainObj = $"• Solve the Waygate Totem Seal (F) [Clues: {clues}/2]";
            else mainObj = "• Board 1 Complete! Ready for Board 2: Deep Whisperwood";

            string sideObj = "";
            if (ForgeQuestAccepted && !ForgeQuestCompleted)
            {
                sideObj = HasTorinCrate
                    ? "\n• [Side] Return Iron Crate to Torin at the Forge"
                    : "\n• [Side] Recover Torin's Iron Crate at Millstream";
            }
            if (BountyAccepted && !BountyTurnedIn)
            {
                sideObj += GrimfangDefeated
                    ? "\n• [Bounty] Turn in Grimfang's Crest at Notice Board"
                    : "\n• [Bounty] Defeat Grimfang the Bandit Captain";
            }

            return mainObj + sideObj;
        }
    }
}
