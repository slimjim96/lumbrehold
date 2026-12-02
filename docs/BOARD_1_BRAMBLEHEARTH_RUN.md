# Board 1 Walkthrough — Bramblehearth Village & Whisperwood Outskirts

> **Target Playtime:** 15–20 minutes (ideal Unity Vertical Slice!)  
> **Starting Level:** Level 1 (Solo Hero — Warrior or Mage; Male, Female, or Fox-kin)  
> **Ending State:** Level 2 (first Skill Point spent, upgraded starter gear, Board 1 Boss cleared, road to **Board 2: Deep Whisperwood** unlocked)

---

## 1. Board 1 Spatial Layout (4 Connected Diorama Zones)

Everything on Board 1 lives on **one seamless isometric diorama map** built from roped-timber terraces, mossy stone steps, and misty forest drop-offs (matching [village_concept.jpg](../concept-art/village_concept.jpg) and [tavern_interior_cutaway.jpg](../concept-art/tavern_interior_cutaway.jpg)):

```mermaid
flowchart LR
    Z1["Zone 1A: Bramblehearth Village (Tavern, Forge, Market, Notice Board)"] --> Z2["Zone 1B: Lower Timber Road (Warm-up Bandits, Crates & Hidden Chest)"]
    Z2 --> Z3["Zone 1C: Millstream Clearing (Sub-Quest: The Cold Forge + Moss-Boar)"]
    Z2 --> Z4["Zone 1D: Old Roadblock & Root-Waygate (Mini-Boss: Grimfang + Shattered Shard)"]
    Z4 --> B2["Exit Bridge to Board 2: Deep Whisperwood"]
```

---

## 2. The Village Cast (4 Scoped NPCs)

Keep dialogue crisp (2–4 short lines per beat) with classic RPG flavor:
1. **Maren the Innkeeper** *(Inside The Bramblehearth Tavern)*
   - **Role:** Warm welcome, gives the **Main Quest** (*"Clear the Roadblock & Check the Waygate"*), sells **Tavern Meals**, and offers 1 rumor pointing to the hidden chest in Zone 1B.
2. **Torin the Blacksmith** *(At the glowing Forge terrace across the log bridge)*
   - **Role:** Gives **Sub-Quest #1: *The Cold Forge*** (bandits stole his Iron Ingot crate near the Millstream). Once completed, unlocks **Weapon Tempering (+1)** and gifts your first upgrade!
3. **Pip the Peddler** *(At the lower Market Stall)*
   - **Role:** Sells **Health Potions** & **Tonics**, buys spare bandit loot for Gold.
4. **Elder Rowan** *(Standing near the Town Notice Board)*
   - **Role:** Retired Mossbinder who explains *The Three Hearthstones* and posts the first **Notice Board Bounty**: *Grimfang the Bandit Captain*.

---

## 3. Beat-by-Beat Board 1 Run

### Beat 1: Cozy Arrival & Village Exploration (~3–4 min)
- **Opening Moment:** Camera fades in over the warm amber glow of **The Bramblehearth Tavern** cutaway interior ([tavern_interior_cutaway.jpg](../concept-art/tavern_interior_cutaway.jpg)). Rain-mist drifts outside in the towering forest; a bard strums quietly by the fireplace.
- **First Interaction:** Talk to **Maren the Innkeeper**. She mentions the earth trembled last night, strange glowing roots cracked the northern road, and highway bandits set up a barricade cutting off the village from *Deep Whisperwood*.
  - **Main Quest Added:** *"Unblock the Northern Road"*
- **Walk Outside (Roof-Fade Moment!):** Step through the tavern door—the cutaway roof smoothly reappears behind you as you enter the bustling lantern-lit village plaza ([village_concept.jpg](../concept-art/village_concept.jpg)).
- **Optional Quick Stops (Player Freedom!):**
  - Check the **Town Notice Board** → Pick up **Bounty: Grimfang the Bandit Captain** (100 Gold + Iron/Rune reward).
  - Cross the short log bridge to **Torin's Forge** → Pick up **Sub-Quest: *The Cold Forge*** (recover his stolen Iron Ingot crate from the Millstream).
  - Chat with **Pip** to see potion prices (start with 2 free Health Potions in your pack).

### Beat 2: The Lower Timber Road — Combat Warm-Up (~4 min)
- Descend the mossy stone steps from the village square onto a winding roped-timber trail framed by giant dark trunks and soft dappled sunbeams.
- **Encounter 1 (Safe Tutorial Fight):** **2 Woodland Highway Bandits** rummaging through a tipped wagon.
  - Teaches basic attack combo / Runic Bolt, Shield Block / Arcane Ward, and Dodge-Roll / Arcane Blink.
  - Drops: 25 Gold + 1 Health Potion.
- **First Exploration Reward (Secret Side-Ledge):** Just off the road sits a slightly detached floating mossy-timber tile (early foreshadowing of Board 3!).
  - Players use **Heroic Leap / Dodge** (Warrior) or **Arcane Blink** (Mage) across the narrow misty gap to open a mossy chest containing:
    - **Miller's Copper Band** *(Fine Ring: +10% Move Speed)* + 1 Runic Shard + 30 Gold.
  - *(If the player talked to Maren for a rumor, this chest has a soft sparkle marker on their mini-map!)*

### Beat 3: Millstream Clearing — Sub-Quest Detour (~4 min)
- Branch left off the main road across a mossy stone footbridge to a ruined timber loading dock beside a babbling stream.
- **Encounter 2 (Mixed Enemies):** **2 Bandits + 1 Angry Giant Moss-Boar** guarding Torin's overturned supply crate.
  - Shows how enemies differ: Bandits swing/block while the Moss-Boar telegraphs a glowing red ground-line charge (easy and fun to Dodge/Blink out of, or stun with Shield Bash / Root Snare!).
- **Sub-Quest Objective:** Grab **Torin's Iron Crate** (3 Iron Ingots).
- **Optional Loop Back to Bramblehearth (Classic RPG Feeling!):**
  - Returning to **Torin** completes *The Cold Forge* → **XP Award pushes you to Level 2!**
  - **Level 2 Milestone:** Spend your **first Skill Point** (e.g., *Wide Cleave* or *Staggering Parry* for Warrior; *Searing Embers* or *Chain Spark* for Mage!).
  - Torin tempers your starter weapon to **+1** (*Bramblehearth Broadsword +1* or *Moss-Carved Staff +1*) and gives you a choice of a **Fine Shield** or **Lantern Focus**.

### Beat 4: The Bandit Roadblock — Mini-Boss Climax (~5 min)
- Follow the main road north to a fortified timber barricade built right in front of an ancient moss-covered stone archway (**The Whisperwood Waygate**).
- **Mini-Boss Arena:** A wider terraced clearing with a glowing campfire, wooden barricades, and a faint cyan crack pulsing beneath the Waygate stones.
- **Boss Fight — Grimfang the Bandit Captain** *(assisted by 2 bandit minions that spawn at 50% HP)*:
  - **Telegraphed Moveset (Clean & Fair):**
    1. *Heavy Overhead Cleave* (clear wind-up → parry, ward, or dodge behind him).
    2. *Shoulder Charge* (linear dash → sidestep or snare with roots).
    3. *Whistle for Reinforcements* (at 50% HP, calls 2 weak bandits → perfect moment to test your new Level 2 skill!).
- **Victory Drops:**
  - **Grimfang's Crest** (turn in at Notice Board for 100 Gold)
  - Class Upgrade Drop: **Fine Iron Buckler / Cleaver** *(Warrior)* OR **Fine Emberwood Focus / Staff** *(Mage)*
  - 2 Iron Ingots / 2 Runic Shards

### Beat 5: The Hook & Transition to Board 2 (~2 min)
- Walk past the broken barricade to inspect the pulsing **Shattered Root-Shard** embedded in the Waygate arch.
- **Story Beat:** Touching the shard triggers a brief cyan pulse—a nearby stone tile lifts two inches off the ground and hovers eerily in the mist! **Elder Rowan** jogs up (or greets you back in town) confirming that the **First Hearthstone** has been displaced deep within the woods, and rumors say poachers near the eastern thicket have cornered a strange silver-grey timber wolf *(teasing Bramble's rescue in Board 2!)*.
- **Board 1 Complete!** The **Whisperwood Waygate** lights up permanently as a fast-travel stone—players can step straight into **Board 2: Deep Whisperwood** or return anytime to *Bramblehearth* to rest, shop, and temper gear.

---

## 4. Board 1 Asset & Enemy Checklist (Unity Scope Check)

Look how lean and realistic Board 1 is to actually build in Unity:
- **Environments:** 1 Village Terrace Kit (roped-log + mossy cobble), 1 Tavern Cutaway Prefab, 1 Forge + 1 Market Stall + 1 Notice Board, 1 Waygate Arch, 1 Modular Forest Road Kit.
- **NPCs:** 4 static/simple-idle village NPCs (Maren, Torin, Pip, Elder Rowan).
- **Enemy Prefabs:** Only **3 enemy types** (Bandit, Giant Moss-Boar, Bandit Captain [scaled Bandit with cape + 2 special attacks]).
- **Quests:** 1 Main Quest (*Unblock the Northern Road*), 1 Village Side Quest (*The Cold Forge*), 1 Notice Board Bounty (*Grimfang*), 1 Secret Chest.
