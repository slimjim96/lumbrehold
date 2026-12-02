# LUMBREHOLD — Unity Technical Setup & HUD/UI Spec (V1)

> **Philosophy:** Start with **color-coded greybox primitives** (cubes, capsules, spheres) to lock in isometric camera feel, Warrior/Mage combat, roof cutaways, and Board 1 pacing before investing in custom 3D models or painterly shaders.

---

## 1. Recommended Unity Project Setup

- **Unity Version:** Unity 6 (6000.x) or Unity 2022.3 LTS
- **Template:** **3D (URP — Universal Render Pipeline)**
- **Packages Needed (Minimal):**
  - Universal RP *(included in URP template)*
  - Input System *(the included greybox prototype supports **both** the New Input System and Legacy Input automatically)*
  - TextMeshPro *(for final UI polish later; the rough-draft HUD runs with zero TMP setup)*
  - AI Navigation *(optional for later NavMesh upgrades; rough draft uses simple obstacle-friendly steering)*

### Clean Project Folder Structure
```text
Assets/
└── _LUMBREHOLD/
    ├── Scripts/
    │   ├── Core/        (IsoInput.cs, GameEnums.cs, QuestAndLootManager.cs)
    │   ├── Player/      (PlayerControllerIso.cs, IsoCameraFollow.cs)
    │   ├── Enemies/     (EnemyAIPrototype.cs)
    │   ├── World/       (InteriorCutawayTrigger.cs, WorldInteractable.cs, Board1GreyboxBuilder.cs)
    │   └── UI/          (PrototypeHUD.cs)
    ├── ScriptableObjects/   (Added in Phase 2: Classes, Skills, Items, Quests)
    ├── Prefabs/             (Swap greybox shapes for real art here later)
    └── Scenes/              (Board1_Bramblehearth.unity, etc.)
```

---

## 2. Isometric Camera & World Architecture

### Isometric Camera Rig
- **Angle:** Pitch `35°` (X), Yaw `45°` (Y), Roll `0°` (Z) — matches the exact 3/4 isometric diamond framing of our concept art.
- **Projection:** **Low-FOV Perspective (`FOV 22°`–`25°`)** at distance ~`24m` *(recommended: keeps crisp isometric readability while giving subtle depth parallax to tall background trees and floating sky-ruin platforms)*. Can be toggled to pure Orthographic (`Size 8.5`) anytime.
- **Camera-Relative Movement:** Pressing `W/A/S/D` maps along the camera's flattened forward/right diagonals so "Up" always moves toward the top of the screen.

### Seamless Roof-Cutaway Interiors (Tavern & Cottages)
- Place all roof & front-facing interior walls under a child `RoofAndFrontGroup` GameObject.
- Surround the interior floor with an `InteriorCutawayTrigger` box collider.
- When the Player enters the trigger, `RoofAndFrontGroup` smoothly hides (or dissolves via URP shader in final art), revealing the cozy interior ([tavern_interior_cutaway.jpg](../concept-art/tavern_interior_cutaway.jpg)) with zero loading screens.

### Greybox Color Palette (So Boxes Read Like LUMBREHOLD!)
| Color | Meaning in Greybox |
| :--- | :--- |
| **Moss Green** | Forest ground terraces & raised platforms |
| **Dark Timber Brown** | Roped-log borders, bridges, tavern walls, barricades |
| **Warm Cobble Grey** | Village plaza, stone steps, Waygate arch |
| **Glowing Amber / Gold** | Tavern hearth, blacksmith forge, lanterns, quest NPCs, secret chest |
| **Glowing Cyan** | Mage spells, Runestones, pulsing Waygate shard |
| **Crimson / Red** | Enemies, Bandit Captain, ground attack telegraphs |

---

## 3. HUD & UI Specification (Cozy-Grim Minimalist)

The UI stays tucked cleanly along screen edges so the handcrafted diorama world remains the star.

### In-Game HUD Wireframe
```text
+------------------------------------------------------------------------------+
| [Portrait | Lv.1]  HP [========--] 100/100          [Bramblehearth - Board 1]|
|   Fox-kin Warrior  SP [======----]  80/100          ACTIVE QUEST:            |
|   XP [====----------]  Gold: 55g                    * Unblock Northern Road  |
|                                                     * Side: The Cold Forge   |
|                                                                              |
|                                                                              |
|                            ( 3/4 ISOMETRIC WORLD )                           |
|                                                                              |
|                         [E] Talk to Torin (Blacksmith)                       |
|                                                                              |
|                                                                              |
|       [1: HP Pot x2] [2: Tonic x2]   |   [LMB] [RMB] [Q] [E] [Space] [R]     |
|                                      |   Combo Block Bash Leap Roll  Fury    |
+------------------------------------------------------------------------------+
```

### Core UI Panels (Only 4 Screens Needed in V1!)
1. **Character Select Overlay (Start of Run):**
   - Pick **Class:** `Warrior` or `Mage`
   - Pick **Lineage:** `Male Human`, `Female Human`, or `Sylvan Fox-kin`
   - Press **Enter Bramblehearth** → spawns directly inside *The Bramblehearth Tavern*!
2. **Hero & Skill Panel (`K` or `Tab`):**
   - Left side: **4 Equipment Slots** (`Weapon`, `Off-Hand`, `Armor`, `Ring`) + Gold / Ingots / Shards.
   - Right side: **6-Node + Capstone Skill Tree** (click a glowing node when you have an unspent Skill Point).
3. **NPC Dialogue & Shop Banner (Bottom Overlay on `F` / `E` Interact):**
   - Compact 2–3 line speech card with 2–3 clear action buttons (e.g., *Accept Quest*, *Temper Weapon (+1)*, *Buy Health Potion (25g)*, *Hear Rumor*).
4. **Pause / Controls Card (`Esc`):**
   - Quick control reminders, Resume, or Restart Prototype.

---

## 4. How to Run the Included Greybox Rough Draft in Unity

A complete, zero-dependency rough draft of **Board 1 (*Bramblehearth*)** lives in:
`LumbreHold/Assets/_Lumbrehold/`

### Quick Start
1. Open the **LumbreHold** Unity 6.3 LTS (3D URP) project.
2. Open `Assets/_Lumbrehold/Scenes/Board1_Bramblehearth.unity` (contains `GameBootstrap` with **`Board1GreyboxBuilder.cs`** attached).
3. Press **Play**!

### Controls in the Rough Draft
- **Move:** `W A S D`
- **Aim:** Mouse cursor on ground
- **Primary Attack:** `Left Click` (Warrior 3-hit cleave / Mage cyan Runic Bolt)
- **Secondary:** `Right Click` (Warrior Shield Block & Parry / Mage Arcane Ward pushback)
- **Skill 1:** `Q` (Warrior Shield Bash stun / Mage Flame Burst AoE)
- **Skill 2:** `E` (Warrior Heroic Leap / Mage Root Snare)
- **Dodge / Blink:** `Space` (Warrior Roll / Mage Arcane Blink — use to cross the gap to the floating secret chest!)
- **Interact (NPCs / Chest / Crate / Waygate):** `F`
- **Potions:** `1` (Health Potion), `2` (Stamina/Mana Tonic)
- **Skills & Gear Panel:** `K` (or `Tab`)
