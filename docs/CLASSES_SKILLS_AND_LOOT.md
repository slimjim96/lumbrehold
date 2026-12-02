# LUMBREHOLD — Classes, Skill Trees & Loot (Scoped V1)

> **Design Rule:** Every level-up and piece of loot should feel *immediately* noticeable in combat—no "+1.5% crit chance" filler, no 12-slot inventory bloat.

---

## 1. Core Progression Curve (Levels 1–10)

The 5-board campaign spans **Levels 1 to 10** (~2 levels per board):
- **Automatic Stat Growth per Level:** Each level cleanly grants **+15 Max HP** and **+10 Max Stamina (Warrior) / +10 Max Mana (Mage)**—no manual stat spreadsheet needed.
- **1 Skill Point per Level (Starting at Level 2):** Players earn up to **9 Skill Points** across a full run, letting them fill out their class tree, unlock their capstone around Board 4, and upgrade core nodes without getting locked out of fun builds.
- **XP Sources:** Defeating enemies, completing Main & Village Quests (biggest chunks of XP), turning in Notice Board Bounties, and activating hidden Runestones.

---

## 2. Warrior — Kit & Skill Tree

**Playstyle:** Up-close brawler with weighty swings, timed shield parries, and aggressive gap-closers.

### Starter Kit (Unlocked at Level 1)
- **Primary (LMB):** *3-Hit Steel Combo* — Swing → Backhand → Heavy Cleave.
- **Secondary (RMB):** *Shield Block / Parry* — Hold to reduce incoming damage by 70%; tap right before impact to **Parry** (negates damage + staggers attacker).
- **Mobility (Space):** *Dodge-Roll* — Quick roll with brief invulnerability (costs Stamina).
- **Skill 1 (Q):** *Shield Bash* — Short forward slam that interrupts attacks and briefly stuns.
- **Skill 2 (E):** *Heroic Leap* — Jump onto target spot (closes distance or hops small terrain gaps).

### Warrior Upgrade Tree (6 Clean Nodes)
Players can mix freely across the two mini-branches (*Iron Vanguard* vs. *Woodland Cleaver*), unlocking the **Capstone** once they've spent **3 points** anywhere in the tree.

```mermaid
flowchart TD
    Base["Level 1 Base Kit (Combo, Block/Parry, Bash, Leap)"]
    Base --> V1["Vanguard 1: Staggering Parry (Timed parry stuns + restores Stamina)"]
    Base --> C1["Cleaver 1: Wide Cleave (3rd combo hit hits 360 arc + knockback)"]
    V1 --> V2["Vanguard 2: Hearthplate Grit (+25% Max HP & heal 10% HP on kill)"]
    C1 --> C2["Cleaver 2: Quake Slam (Heroic Leap triggers AoE shockwave + slow)"]
    V2 --> V3["Vanguard 3: Shatter Bash (Shield Bash breaks armor + 2x dmg vs stunned)"]
    C2 --> C3["Cleaver 3: Relentless Stride (Dodge-Roll costs less Stamina + next hit crits)"]
    V3 --> Cap["Capstone (3+ pts): Ironbark Fury (8s Battle Aura: +30% speed, uninterruptible)"]
    C3 --> Cap
```

| Node | Branch | Effect (Max Rank 1–2) |
| :--- | :--- | :--- |
| **Staggering Parry** | Vanguard | Timed parry stuns enemies for 1.5s and refunds 30% Stamina. |
| **Hearthplate Grit** | Vanguard | +25% Max HP; defeating an enemy restores a small burst of HP. |
| **Shatter Bash** | Vanguard | Shield Bash shatters enemy shields/guard and deals 2× damage to stunned foes. |
| **Wide Cleave** | Cleaver | 3rd combo hit sweeps a wide arc with knockback (great against packs & near ledges). |
| **Quake Slam** | Cleaver | Heroic Leap cracks the ground on landing, dealing AoE damage and slowing foes. |
| **Relentless Stride** | Cleaver | Dodge-Roll costs 30% less Stamina and empowers your next swing as a guaranteed crit. |
| **Ironbark Fury *(Capstone)*** | Active (R) | 8-second mythic aura: +30% attack speed, uninterruptible swings, golden glowing blade (45s cooldown). |

---

## 3. Mage — Kit & Skill Tree

**Playstyle:** Agile ranged spellcaster controlling space with fire, mossy roots, glowing wards, and short-range blinks.

### Starter Kit (Unlocked at Level 1)
- **Primary (LMB):** *Runic Bolt* — Fast cyan arcane projectile (low Mana cost; slight Mana regen on every 3rd hit).
- **Secondary (RMB):** *Arcane Ward* — Raise a glowing rune barrier that absorbs a hit and pushes nearby enemies back.
- **Mobility (Space):** *Arcane Blink* — Instant short-range teleport in move direction (great for dodging charges & crossing floating gaps).
- **Skill 1 (Q):** *Flame Burst* — Lob an amber fireball that explodes in a tight AoE.
- **Skill 2 (E):** *Root Snare* — Summon glowing forest vines that lock enemies in place for 2.5s.

### Mage Upgrade Tree (6 Clean Nodes)
Split into *Pyromancy* (burst damage) and *Runecraft* (control & trickery), leading to the **Capstone** once **3 points** are spent.

```mermaid
flowchart TD
    Base["Level 1 Base Kit (Runic Bolt, Arcane Ward, Flame Burst, Root Snare)"]
    Base --> P1["Pyro 1: Searing Embers (Flame Burst leaves burning patch for 4s)"]
    Base --> R1["Rune 1: Chain Spark (Runic Bolt forks to 1 nearby enemy)"]
    P1 --> P2["Pyro 2: Wildfire Pop (Killing burning foes triggers a mini blast)"]
    R1 --> R2["Rune 2: Thornguard Roots (Root Snare deals DoT + refunds Mana on hit)"]
    P2 --> P3["Pyro 3: Blink Nova (Arcane Blink leaves a decoy ember that explodes)"]
    R2 --> R3["Rune 3: Mirror Ward (Timed Arcane Ward reflects projectiles back)"]
    P3 --> Cap["Capstone (3+ pts): Hearthtempest (Call down amber fire & cyan rune storm)"]
    R3 --> Cap
```

| Node | Branch | Effect (Max Rank 1–2) |
| :--- | :--- | :--- |
| **Searing Embers** | Pyromancy | Flame Burst leaves glowing coals on the ground for 4s, burning enemies who cross it. |
| **Wildfire Pop** | Pyromancy | Enemies defeated while burning explode in a small amber shockwave. |
| **Blink Nova** | Pyromancy | Arcane Blink leaves behind a crackling rune-spark that explodes after 0.6s. |
| **Chain Spark** | Runecraft | Runic Bolt chains to 1 additional nearby enemy for 60% damage. |
| **Thornguard Roots** | Runecraft | Root Snare deals thorn damage over time and restores Mana when you hit snared foes. |
| **Mirror Ward** | Runecraft | Timed Arcane Ward reflects enemy arrows/spells back for bonus damage. |
| **Hearthtempest *(Capstone)*** | Active (R) | Summon a 5-second storm of amber fire & cyan runes in a targeted zone (45s cooldown). |

---

## 4. Mid-Game Companion Upgrades (*Bramble the Timber Wolf*)

Unlocked in **Board 2** via the *"A Wolf in Iron"* quest. Rather than giving Bramble a full inventory, upgrade him simply at the village/castle Blacksmith across **3 Collar Tiers**:
1. **Leather Harness *(Base — Board 2)*:** Attacks targets near you, draws light aggro, and barks softly near hidden chests/runestones.
2. **Ironbark Collar *(Board 3 — 150 Gold + 2 Iron Ingots)*:** +40% HP and unlocks **Taunt Bark** (pulls nearby enemy attention every 15s).
3. **Runic Fang Collar *(Board 4 — 300 Gold + 2 Runic Shards)*:** Bramble's lunge glows cyan, marking enemies to take +25% bonus damage for 5s.

---

## 5. Simple Loot, Gear & Economy System

### Only 4 Equipment Slots (Zero Inventory Fatigue)
1. **Main Weapon** — Warrior: *Sword / Battleaxe* | Mage: *Runic Staff*
2. **Off-Hand** — Warrior: *Shield* | Mage: *Spell Focus / Lantern*
3. **Armor / Robe** — Single unified outfit slot (updates character look + gives HP/Defense)
4. **Ring / Charm** — 1 accessory slot granting a fun passive perk

### 3 Clean Rarity Tiers
- **Common (Weathered — White):** Solid baseline gear from shops or regular foes.
- **Fine (Tempered / Runed — Blue):** Better stats + 1 simple bonus (e.g., *+10% Stamina Regen*, *Flame Burst +15% radius*).
- **Mythic (Relic — Gold):** Unique named rewards from Bosses, Secret Shrines, or Castle Vaults with a signature effect.

### Minimal Consumables & Crafting Loop
- **Health Potion** (instant heal, quick-slot `1`, max carry 5 — keeps combat tense!)
- **Tonic** (restores Stamina or Mana, quick-slot `2`, max carry 5)
- **Tavern Meal** (bought/eaten at *The Bramblehearth Tavern* — grants a cozy 15-minute *Well-Fed* buff: +15% Max HP & slow out-of-combat regen)
- **2 Simple Upgrade Materials:**
  - **Iron Ingots** (found in bandit crates, mines, bounties → Blacksmith tempers Warrior gear up to +3)
  - **Runic Shards** (found in floating ruins, shrines, draugr → Blacksmith/Mossbinder enchants Mage gear up to +3)

### Iconic Sample Loot Across the 5 Boards

| Board | Warrior Highlights | Mage Highlights | Shared Ring / Charm |
| :--- | :--- | :--- | :--- |
| **Board 1** | *Bramblehearth Broadsword*, *Roped Oak Shield* | *Moss-Carved Staff*, *Lantern of Warmth* | *Miller's Copper Band* (+10% Move Speed) |
| **Board 2** | *Boar-Tusk Cleaver*, *Hunter's Fur Brigandine* | *Whisperwood Emberstaff*, *Sylvan Hooded Robe* | *Wolf-Tooth Charm* (+15% Crit Damage) |
| **Board 3** | *Sky-Forged Runeblade* (Mythic — swings send a small wave) | *Aether-Root Staff* (Mythic — Blink cools down 30% faster) | *Floating Stone Signet* (+15% Dash/Blink distance) |
| **Board 4** | *Ironbark Tower Shield*, *Warden's Plate* | *Citadel Battlemage Vestments*, *Frostcrag Focus* | *Signet of the Hold* (+20% Gold & Potion heal) |
| **Board 5** | *Hearthbreaker Greatsword* (Mythic) | *Staff of the Unmooring* (Mythic) | *Heart of the Root* (All cooldowns -20%) |

---

## 6. Unity Data Architecture (4 ScriptableObjects)

To make prototyping effortless later, this entire system maps cleanly to **4 lightweight Unity ScriptableObject assets**:
- `ClassConfigSO` — Base stats, starter abilities, and references to the 7 `SkillNodeSO` assets.
- `SkillNodeSO` — Icon, name, description, prerequisite nodes, stat/ability modifier ID.
- `ItemDataSO` — Slot enum (`Weapon`, `OffHand`, `Armor`, `Ring`, `Consumable`, `Material`), class restriction, rarity, base stats, optional passive perk ID, prefab/mesh reference.
- `LootTableSO` — Weighted drops for enemies, chests, and bosses.
