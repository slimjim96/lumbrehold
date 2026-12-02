# LUMBREHOLD — Characters, Companion & Quest Architecture (Scoped V1)

> **Goal:** Keep the core RPG loop deep, charming, and unmistakably *Skyrim-inspired* while ruthlessly avoiding feature creep. Every system below is sized to be cleanly buildable in Unity.

---

## 1. Playable Characters (2 Classes × 3 Lineages)

Instead of an overwhelming classless spreadsheet, players make **two clear, exciting choices** at character creation: **Who you are** (Appearance/Lineage) and **How you fight** (Class).

### Playable Lineages (Visual Identity + Minor Flavor Passive)
1. **Human — Male** *(Balanced, classic northern adventurer)*
2. **Human — Female** *(Balanced, classic northern adventurer)*
3. **Beastfolk — Sylvan Fox-kin (Vulpine)** *(Pointed ears, bushy tail, unmistakable silhouette at isometric camera distance — nods to Skyrim's Khajiit/beast races while fitting our misty woodland aesthetic)*
   - *Optional light flavor bonus:* Slightly faster out-of-combat sprint or keener loot/shrine sense (keeps balance simple so any lineage excels at either class).

> **Unity Production Win:** Sharing a unified humanoid rig across Male, Female, and Fox-kin (with swappable head/ear/tail/armor meshes) means you only build **2 combat animation sets** (Warrior + Mage) instead of 6+ separate rigs!

### Playable Classes (2 Distinct Playstyles)

| Feature | **Warrior** | **Mage** |
| :--- | :--- | :--- |
| **Fantasy** | Frontline knight, sellsword, or woodland ranger-fighter. | Arcane scholar, root-weaver, or wandering pyromancer. |
| **Primary Attack (LMB)** | 3-hit Sword/Axe combo with sweeping cleave. | Ranged Runic Bolt / Firebolt projectile. |
| **Secondary (RMB)** | **Shield Block & Parry** (staggers attackers on timed block). | **Arcane Ward / Cone Blast** (pushes enemies back & slows). |
| **Signature Skill 1 (Q)** | **Shield Bash / Heavy Slam** — breaks enemy guard & stuns. | **Flame Burst (AoE)** — scorches ground/oil and burns packs. |
| **Signature Skill 2 (E)** | **Heroic Leap / Cleave** — closes distance or crosses small gaps. | **Root Snare / Frost Nova** — locks melee foes in place. |
| **Mobility (Space)** | Stamina Dodge-Roll (brief invulnerability). | Arcane Blink-Step (short teleport, great on floating platforms). |
| **Resource** | **Stamina** (fast regen, fuels blocks/rolls/heavy blows). | **Mana** (regen + potions, fuels spells & wards). |
| **Upgrade Path** | Better swords/axes, sturdier shields, forged armor, simple 6-node Warrior talent tree. | Stronger staffs, elemental focus rings, enchanted robes, simple 6-node Mage talent tree. |

---

## 2. Unlockable Mid-Game Companion

Keeping the opening board strictly **solo** lets players learn movement, combat, and village quests without UI clutter. Around **Board 2 or 3 (Mid-Game)**, a memorable rescue quest unlocks your loyal companion:

- **Bramble — The Armored Timber Wolf** *(unlocked by freeing him from poachers/bandits in the Whisperwood)*
- **Why a Beast Companion Works Great in V1:**
  - Zero inventory/armor-micromanagement needed (upgrade him simply via treats/collars from the blacksmith!).
  - **Simple 2-Toggle Behavior:** *Follow & Attack* (default) or *Stay / Guard*.
  - **Tactical Synergy:**
    - For a **Mage**, Bramble tanks aggressive melee foes while you cast from safety.
    - For a **Warrior**, Bramble flanks archers and pins fleeing enemies.
  - **Exploration Charm:** Bramble barks softly near hidden treasure chests or buried shrines.

*(Future Expansion Idea: If V1 succeeds, you can easily add a second optional companion in Ironbark Citadel, like an Ironbark Shield-Maiden or Lantern Scout.)*

---

## 3. High-Level Main Quest — *"The Three Hearthstones"*

To give the game a classic epic RPG spine without sprawling 100-hour bloat, the main campaign spans **5 interconnected handcrafted isometric "Boards" (Zones/Levels)**.

### The Premise
For generations, three ancient **Hearthstones** anchored the realm's ley-roots—keeping the forest fertile, the mountain holds safe, and the ancient crypts sealed. Recently, a shadowy **Corrupted Root-Warden** shattered the ley-network, causing chunks of earth to tear free into floating sky-ruins and unleashing bandits, enraged woodland beasts, and ancient draugr.

### Board-by-Board Main Quest Flow

| Board / Act | Location | Main Goal | Unlock / Reward |
| :--- | :--- | :--- | :--- |
| **Board 1: The Hearth** | **Bramblehearth Village & Outskirts** | Arrive at the tavern, learn of the trembling roots, clear a nearby bandit blockade cutting off the village road, and recover the **Shattered Shard** clue. | Village Hub unlocked (Tavern, Forge, Notice Board). |
| **Board 2: The Wilds** | **Deep Whisperwood** | Track the root-corruption into the misty timberlands, fight Moss-Boars & Poachers, and unlock the ancient forest gate. | **Unlock Companion (*Bramble the Timber Wolf*)** via a side/story rescue! |
| **Board 3: The Sky-Rift** | **The Sundered Canopy (Floating Ruins)** | Cross levitating mossy-timber platforms (your original `.webp` art brought to life!), activate 3 Runestones, and defeat the **Moss-Stone Forest Sentinel**. | Claim **Hearthstone #1 (Root Stone)** + new Dash/Blink upgrade. |
| **Board 4: The Hold** | **Ironbark Citadel & Highland Pass** | Travel up to the mountain castle hold, earn the Lord's trust by lifting a siege/bandit threat, and gain entry to the sealed crypt beneath the keep. | Claim **Hearthstone #2 (Iron Stone)** + Castle Forge & Elite Gear. |
| **Board 5: The Finale** | **The Runedelve Sanctum** | Descend into the glowing cyan root-choked barrows beneath Ironbark, battle Runedelve Draugr, and confront the **Corrupted Root-Warden** to restore the final Hearthstone. | Claim **Hearthstone #3 (Flame Stone)** — Realm restored (open post-game for remaining bounties). |

---

## 4. Sub-Quest System (3 Clean, Reusable Templates)

To feel rich like *Skyrim* without requiring 50 bespoke one-off scripts in Unity, organize all sub-quests into **3 clear, reusable quest archetypes**:

### Type A: Village Story Quests (Heart & Worldbuilding)
Handcrafted 5–10 minute personal quests picked up in **The Bramblehearth Tavern** or village stalls:
1. **The Cold Forge (Board 1):** The Bramblehearth blacksmith lost his crate of dwarven-iron ingots to highway bandits on the lower road. *Reward:* Free weapon upgrade + unlocks gear tempering.
2. **A Wolf in Iron (Board 2):** A hunter begs you to stop poachers trapping a rare silver-grey timber wolf in the misty woods. *Reward:* **Bramble joins you permanently as your companion!**
3. **The Haunted Watermill (Board 2):** Strange cyan lights flicker inside the old mossy river mill at dusk—clear out the awakened wraiths and lay the miller's heirloom to rest. *Reward:* Unique Mana/Stamina Ring.
4. **The Castle Vault Rumor (Board 4):** A shady regular at the tavern hints at a secret mossy passage beneath Ironbark Citadel's drawbridge. *Reward:* Rare Weapon / Spell Staff + Gold.

### Type B: Town Notice Board Bounties (Combat & Loot Loop)
Posted on the wooden **Town Notice Board** in *Bramblehearth* and *Ironbark Citadel*—players can grab these anytime for gold, XP, and crafting materials:
- *Bounty: Grimfang the Bandit Captain* (Camp boss in Board 1/2)
- *Bounty: The Tusked Terror* (Alpha Giant Moss-Boar in Board 2)
- *Bounty: Barrow-Lord Kael* (Elite Runedelve Draugr in Board 4/5)

### Type C: Exploration & Shrine Secrets (Pure Skyrim Discovery)
Unmarked or rumor-hinted discoveries tucked onto side ledges and floating side-platforms:
- **Ancient Runestones:** Find and activate hidden mossy obelisks across the 5 boards to earn permanent +Health, +Stamina, or +Mana blessings.
- **Hidden Chests:** Tucked behind breakable brambles or across optional floating stepping-stones (Bramble the Wolf helps sniff these out!).
- **Innkeeper Rumors:** Buying a mug at the tavern lets the innkeeper mark one undiscovered secret or treasure cache on your board map.

---

## 5. Concept Art Assets (Phase 2)
- **Playable Hero Roster (2 Classes × 3 Lineages):** [heroes_character_sheet.jpg](../concept-art/heroes_character_sheet.jpg)
- **Enemies & Companion Lineup:** [enemies_and_companion.jpg](../concept-art/enemies_and_companion.jpg)
- **Tavern Quest Hub Cutaway Interior:** [tavern_interior_cutaway.jpg](../concept-art/tavern_interior_cutaway.jpg)
