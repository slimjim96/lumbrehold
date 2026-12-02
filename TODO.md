# Lumbrehold — Next Session Pickup Checklist (`TODO.md`)

Welcome back to **Lumbrehold**! Everything from our concept, art, design specs, and playable Board 1 greybox prototype is ready to go. Follow this checklist whenever you pick the project back up.

---

## Quick Project Map
- **Concept Art (`concept-art/`):**
  - `village_concept.jpg` — *Bramblehearth* woodland village
  - `castle_concept.jpg` — *Ironbark Citadel* mountain castle hold
  - `floating_ruins_combat.jpg` — Floating sky-ruins & combat encounter
  - `world_biomes_tiles.jpg` — 4-biome modular diorama tile kit
  - `heroes_character_sheet.jpg` — 2 Classes (Warrior, Mage) × 3 Lineages (Male, Female, Sylvan Fox-kin)
  - `enemies_and_companion.jpg` — *Bramble the Armored Timber Wolf* + enemies & final boss
  - `tavern_interior_cutaway.jpg` — *The Bramblehearth Tavern* cutaway quest hub
- **Design Specs (`docs/`):**
  - `GAME_CONCEPT_SPEC.md` — High-level vision, biomes, factions, Unity URP direction
  - `CHARACTERS_AND_QUESTS_SPEC.md` — Scoped 2×3 hero roster, Bramble companion, 5-board campaign
  - `CLASSES_SKILLS_AND_LOOT.md` — 6-node + Capstone skill trees, 4-slot gear, economy
  - `BOARD_1_BRAMBLEHEARTH_RUN.md` — Beat-by-beat Board 1 walkthrough
  - `PUZZLES_AND_MYSTERY_SPEC.md` — *Puzzle Agent* / *Witcher* / *Lynch-Kubrick-Coen* puzzle system
  - `UNITY_TECH_AND_UI_SPEC.md` — Unity URP setup, camera rig, HUD wireframes
- **Playable Greybox Code:** `LumbreHold/Assets/_Lumbrehold/`

---

## Step 1: Create the Unity Project & Boot Board 1 Greybox
- [x] Open Unity Hub and create a new **3D (URP)** project (Unity 6.3 LTS `6000.3.16f1`) in `LumbreHold/`.
- [x] Copy `_Lumbrehold` into `LumbreHold/Assets/_Lumbrehold/`.
- [x] Open `LumbreHold/Assets/_Lumbrehold/Scenes/Board1_Bramblehearth.unity`.
- [x] Create one empty GameObject named **`GameBootstrap`** and attach **`Board1GreyboxBuilder.cs`** (`LumbreHold/Assets/_Lumbrehold/Scripts/World/Board1GreyboxBuilder.cs`).
- [ ] Press **Play**! *(Works under both Unity's New Input System and Legacy Input—zero extra wiring required.)*

*(Unity CLI & MCP Setup — Enabled):*
- [x] Unity CLI (`v1.0.1`) + `com.unity.pipeline` (`1.0.1`) installed in `LumbreHold/Packages/manifest.json` and configured for Antigravity (`unity mcp configure antigravity`).

---

## Step 2: Playtest the Board 1 Rough Draft (15–20 Min)
### Controls Quick Reference
- **Move / Aim:** `W A S D` + Mouse cursor
- **Attack / Block-Ward:** `Left Click` / `Right Click`
- **Skills:** `Q` (Shield Bash / Flame Burst) & `E` (Heroic Leap / Root Snare) & `R` (Capstone)
- **Dodge / Blink:** `Space`
- **Interact:** `F` | **Skills & 4-Slot Gear:** `K` (or `Tab`) | **Potions:** `1` & `2`

### Playtest Checklist
- [ ] **Character Select:** Try both **Warrior** and **Mage** (and check out the **Sylvan Fox-kin** ears/tail avatar).
- [ ] **Tavern Cutaway:** Talk to **Maren** (`F`) inside *The Bramblehearth Tavern*, accept the Main Quest, then walk outside to see the roof automatically reappear.
- [ ] **Camera Feel:** Test the top-right **Cam: Iso Persp / Ortho Toggle** button and note which projection feels better to you.
- [ ] **Side Puzzle #1 (Village Edge):** Inspect the black-and-cyan **Symmetrical Moss Obelisk** (`F`) and test the 3×3 rune alignment puzzle + Lantern Spark hints.
- [ ] **Village Errands:** Grab **Torin's** Forge sub-quest across the log bridge, read the **Town Notice Board** bounty, and inspect **Clue Stone #1** in the plaza.
- [ ] **Lower Road & Floating Secret Chest:** Fight the 2 warm-up bandits, then use **Heroic Leap (`E`)** or **Arcane Blink (`Space`)** to cross the misty gap to the floating chest (*Miller's Copper Band*).
- [ ] **Millstream Clearing:** Inspect **Clue Stone #2**, dodge the **Giant Moss-Boar's** red telegraph charge, recover Torin's **Iron Crate**, and return to Torin to temper your weapon to **+1** and hit **Level 2** (`K` to spend your first Skill Point).
- [ ] **Board 1 Climax (Steel + Wit):** Defeat **Grimfang the Bandit Captain** (watch for his 50% HP bandit reinforcements!), then inspect the pulsing cyan **Waygate Shard** (`F`) to solve **The Whispering Totems** 3-dial puzzle and earn your Investigator Seal.

---

## Step 3: Tune & Decide Next Milestone (Pick Up Here Next Time!)
- [ ] **Write down feel notes** from your playtest (movement speed, camera distance/FOV, Warrior vs. Mage damage/cooldowns, puzzle difficulty).
- [ ] **Next Build Goals (choose 1–2):**
  1. **Combat & Feel Polish:** Add hit-stop, screen shake, floating damage numbers, basic sound effects, and proper Unity UI Canvas / TextMeshPro HUD replacing the IMGUI draft.
  2. **Board 2 (*Deep Whisperwood*) + Companion:** Build the next greybox board, add the *"A Wolf in Iron"* rescue quest, and implement **Bramble the Armored Timber Wolf** AI companion + Board 2's *Hollow Root Circuit* puzzle.
  3. **Data Architecture:** Convert hardcoded items, skills, and quests into the 4 clean Unity ScriptableObjects (`ClassConfigSO`, `SkillNodeSO`, `ItemDataSO`, `LootTableSO`).
  4. **Art Blockout Pass:** Start replacing greybox cubes with modular roped-timber & mossy stone 3D tiles + stylized painterly URP shader/fog matching `concept-art/`.
  5. *(Optional)* Check `lumbrehold.com` / USPTO trademark if you plan to publish commercially later.
