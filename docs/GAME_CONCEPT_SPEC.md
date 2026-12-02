# LUMBREHOLD (Working Title) — Game Concept & High-Level Spec

> **Genre:** Isometric Open-Zone Action RPG  
> **Engine:** Unity (URP — Stylized 3D Isometric Diorama)  
> **Tone:** Mythic Cozy-Grim Fantasy (*Skyrim* meets *Tunic*, *Bastion*, and *Studio Ghibli*)  
> **Core Fantasy:** Roam a handcrafted diorama realm of lantern-lit woodland villages, terraced mountain castles, and levitating ancient ruins—forging your own path through real-time combat, classless progression, factions, and discovery.

---

## 1. Visual Identity & Inspiration

This concept builds directly on the tactile, hand-painted visual DNA of the project's initial reference art:
- **Reference A:** [07c203edf047b41c58c9eab5ae687ae6.webp](../07c203edf047b41c58c9eab5ae687ae6.webp) — Chunky, roped-timber isometric frames holding pebbled earth, vibrant grass, and hanging vines against a sunlit misty forest.
- **Reference B:** [7e5003999b5298cb41714c7bf6029710.webp](../7e5003999b5298cb41714c7bf6029710.webp) — Thick mossy timber stepping blocks suspended among colossal misty trunks, establishing dramatic verticality and ancient forest mystery.

### Concept Art Suite
- **Woodland Village (*Bramblehearth*):** [village_concept.jpg](../concept-art/village_concept.jpg)
- **Castle Hold (*Ironbark Citadel*):** [castle_concept.jpg](../concept-art/castle_concept.jpg)
- **Floating Sky-Ruins & Combat:** [floating_ruins_combat.jpg](../concept-art/floating_ruins_combat.jpg)
- **Four-Biome Modular Tile Kit:** [world_biomes_tiles.jpg](../concept-art/world_biomes_tiles.jpg)

### Working Title Candidates
1. **LUMBREHOLD** *(used as codename in this spec — captures warm villages + ancient forest roots)*
2. **Moss & Iron** *(evokes cozy woodlands + gritty medieval castle holds)*
3. **The Sundered Holds** *(leans into Skyrim-style regional kingdoms + floating sky-ruins)*
4. **Thornkeep** *(classic mythic fantasy, strong silhouette)*
5. **Elderwood** *(classic high-fantasy adventure)*

---

## 2. Core Design Pillars

1. **Grounded Diorama World, Magical Sky-Rifts**  
   The world feels continuous and lived-in—villages, dirt roads, rivers, and stone castles constructed from chunky, terraced isometric geometry like a living tabletop miniature. Where ancient magic fractures the land, terrain literally breaks loose into **floating mossy platforms and sky-ruins** directly echoing the reference imagery.
2. **Skyrim-Style Freedom at Isometric Scale**  
   See a watchtower or glowing ruin on the ridge? Go there. No rigid classes—swing a sword to improve Blade, fire arrows to sharpen Archery, weave flame and runes to master Magic. Talk to innkeepers for rumors, take bounties from castle stewards, pick locks, craft gear, and shape local settlements.
3. **Mythic Cozy-Grim Contrast**  
   Safe spaces feel *deeply* cozy—amber tavern windows, rain pattering on mossy thatch, crackling smithy sparks, and warm acoustic strings. Step past the village lanterns into the teal-green forest mist, and the tone shifts to ancient wonder, creeping dread, and dangerous mythic foes.
4. **Snappy Real-Time Action Combat**  
   Fluid isometric melee, archery, and spellcasting built around stamina management, crisp dodge-rolls, parrying, and terrain awareness (high-ground bonuses, knockback off ledges, igniting moss/oil, luring enemies into ancient traps).

---

## 3. World & Biome Architecture

Rather than an empty sprawling map, the world is organized into **interconnected, dense handcrafted zones** (with seamless streaming or quick regional transitions) anchored by major holds and landmarks.

| Biome / Zone | Visual Signature | Landmarks & Activities |
| :--- | :--- | :--- |
| **Whisperwood & Hearthvale** *(Starting Valley)* | Roped-timber terraces, pebbled dirt roads, giant trunks, dappled gold sunlight, lush ferns & hanging vines. | *Bramblehearth* village, timber mills, roadside shrines, bandit hideouts, foraging & hunting trails. |
| **Ironbark Reach & Frostcrag** *(Highland Castle Holds)* | Layered mossy granite & alpine slate, massive timber-braced battlements, fluttering banners, crisp snowdrifts, iron braziers. | *Ironbark Citadel*, mountain watchtowers, drawbridges over misty ravines, garrison camps, jarl/lord courts. |
| **The Sundered Canopy** *(Floating Sky-Ruins)* | Hovering thick mossy-timber & carved stone platforms suspended high in emerald mist; glowing cyan runestones. | Dash/bridge traversal puzzles, ancient shrine trials, rare arcane loot, mythic guardian boss arenas. |
| **The Runedelves** *(Underground Crypts & Barrows)* | Cracked dark basalt choked with bioluminescent cyan roots, Nordic-inspired runic carvings, dusty urns, deep shadows. | Multi-room dungeons beneath castles & woods, puzzle doors, undead hordes, ancient *Runestone Powers*. |

---

## 4. Villages, Castles & Living World Systems

### Woodland Villages (e.g., *Bramblehearth*, *Millhollow*)
- **The Tavern / Inn:** Social hub where players rest (granting a *Well-Rested* XP buff), listen to local rumors that unlock map markers, hire/chat with companions, and buy cooked meals.
- **The Forge & Workbench:** Craft weapons/armor from mined ore, monster parts, and ancient timber; temper existing gear to keep favorite items viable.
- **Notice Board & Market:** Rotating regional bounties (bandit leaders, rogue beasts) plus traveling merchants carrying rare schematics and potions.
- **Seamless Roof-Cutaway Interiors:** Walking up to a village cottage or tavern smoothly dissolves the roof and front wall—zero loading screens for everyday village life.

### Castles & Holds (e.g., *Ironbark Citadel*)
- **Multi-Tiered Isometric Fortresses:** Outer bailey (stables, smithy, barracks), fortified gatehouse with drawbridge, central keep (throne hall, steward, war map), and subterranean dungeon/vault.
- **Hold Renown & Law:** Helping a hold's lord and citizens raises your **Renown**, unlocking unique gear, faction promotions, and the ability to purchase & decorate a cozy cottage or tower quarters. Committing crimes (theft, assault) accrues a regional bounty—pay it off, talk your way out, or break out of the castle dungeon.
- **NPC Daily Routines:** Lightweight time-of-day schedules—villagers tend stalls and fields by day, gather around warm tavern hearths at dusk, and retreat indoors during storms.

---

## 5. Story Premise, Factions & Quest Structure

### High-Level Premise: *The Unmooring*
Long ago, the realm was anchored by colossal **World-Roots** woven beneath the earth and mountains. Now those roots are fracturing. Patches of forest floor and ancient ruins are tearing free to hover in the mist, stirring dormant stone guardians and drawing opportunists to the exposed arcane relics. Whether you mend the roots, harness their power, or simply carve out a legend among the warring holds is up to you.

### Three Joinable Factions
1. **The Ironbark Wardens (Knights & Rangers)**  
   Sworn protectors of the mountain holds and trade roads. Focuses on martial bounties, monster hunts, castle defense, and political intrigue between rival lords.
2. **The Hollow Lanterns (Scouts, Smugglers & Thieves)**  
   A secretive network operating out of root-cellars and misty tree-bridges. Focuses on stealth heists inside castle vaults, fence networks, lockpicking, and morally gray contracts.
3. **The Mossbinders (Runemages & Lorekeepers)**  
   Scholars dwelling near the Sundered Canopy who study the floating ruins. Focuses on dungeon delving, arcane rituals, unlocking ancient *Runestone Powers*, and uncovering the truth of the Unmooring.

### Three-Tier Quest Design
- **Main & Faction Arcs:** Handcrafted, multi-stage quests with meaningful choices (e.g., spare a bandit captain to recruit them as an informant, or deliver their crest to Ironbark's Steward).
- **Village Stories:** Memorable 10–20 minute character-driven side quests (a haunted watermill, a missing blacksmith's apprentice, a cursed heirloom hidden in a mossy barrow).
- **Dynamic Rumors & Bounties:** Lightweight repeatable contracts pointing players toward unexplored camps, dens, and sky-ruins so exploration stays rewarding.

---

## 6. Combat, Progression & Companions

### Dual-Hand Isometric Action Combat
Adapted directly from *Skyrim*'s flexible hands system into fast isometric ARPG controls:
- **Primary Hand (LMB / Right Trigger):** Light & heavy melee combos (swords, axes, spears), bow draw-and-aim, or staff strikes.
- **Off-Hand (RMB / Left Trigger):** Shield block/parry, quick-cast spell (fireball, root-snare, ward), off-hand dagger, or a **Lantern/Torch** (illuminates dark crypts, burns cobwebs, ignites oil).
- **Quick-Swap Presets:** Toggle seamlessly between two loadouts (e.g., *Bow + Root Snare* for opening stealth shots → *Rune Sword + Flame Burst* up close).
- **Mobility & Stamina:** Crisp dodge-roll/dash with brief i-frames, plus a short-range **Leap/Dash** used both in combat and to cross gaps between floating sky-ruin platforms.

### Classless "Use It to Level It" Progression
Performing actions naturally raises six streamlined skill trees (deep enough for *Skyrim* builds, focused enough for an indie scope):
1. **Arms & Bulwark** — Melee weapons, shields, heavy armor, stagger/parry perks.
2. **Marksmanship** — Bows, crossbows, weak-point crits, trick arrows (fire/frost/vine).
3. **Runecraft** — Elemental spells, arcane wards, ancient Runestone abilities.
4. **Shadowcraft** — Sneak attacks, lockpicking, pickpocketing, traps, agility.
5. **Artisan** — Smithing, alchemy, cooking, weapon enchanting/tempering.
6. **Wayfarer** — Speech persuasion, barter prices, companion buffs, stamina/exploration.

Leveling skills fills your overall Hero Level, awarding **Attribute Points** (Health / Stamina / Mana) and **Perk Points** that unlock build-defining mechanics (e.g., *Parry unleashes a shockwave*, *Arrows pin foes to timber/walls*, *Campfire meals grant elemental resistance*).

### Solo Hero + Optional Companion
Play completely solo for a quiet, atmospheric journey—or recruit **one active companion** at a time:
- **Timber Wolf (*Bramble*):** Agile flanker that pins fleeing archers and sniffs out hidden caches.
- **Ironbark Shield-Maiden (*Astrid*):** Tanky frontline warrior who taunts heavy foes and shares castle lore.
- **Lantern Rogue (*Vex*):** Ranged skirmisher who unlocks trapped chests and comments wryly on quests.

### Bestiary Overview
- **Humanoids:** Highway Bandits, Poachers, Rogue Runemages, Corrupt Hold Soldiers.
- **Woodland & Highland Beasts:** Moss-Boars, Bramble Wolves, Canopy Stalkers (ambush from mist), Frost-Trolls.
- **Ancient & Arcane:** Moss-Stone Forest Sentinels (mini-boss golems), Runedelve Draugr & Wraiths, Hovering Ruin Constructs, and Regional Apex Bosses (e.g., *The Root-Bound Colossus*, *Frostcrag Wyrm*).

---

## 7. Unity Technical & Production Blueprint

### Recommended Visual Pipeline: Stylized 3D URP Isometric
Rather than pure 2D sprites (which make dynamic torchlight, elevation, and roof cutaways much harder), build in **Unity 6 / URP 3D** with a **fixed-angle isometric camera** (Orthographic or very low-FOV 15°–20° perspective tilted ~35° down, rotated 45° on Y):
- **Modular Chunky Diorama Kits:** Build 3D modular terrain blocks (2m × 2m and 4m × 4m) with beveled roped-log edges, sculpted overhanging moss skirts, and mossy stone cliff faces—matching the exact silhouette of the reference `.webp` tiles and [world_biomes_tiles.jpg](../concept-art/world_biomes_tiles.jpg).
- **Hand-Painted + Stylized Shader Pass:** Hand-painted albedo textures paired with a custom URP painterly/toon lighting ramp, subtle dark crevice/outline post-processing, height-based teal-emerald exponential fog, and warm point-light halos on lanterns/torches.
- **Atmospheric Depth:** Place giant stylized background tree silhouettes and parallax mist cards below/around floating ruin edges to recreate the deep forest mood seen in both `.webp` references.
- **Roof Cutaway System:** Tag building roofs/upper walls with a dissolve shader driven by player screen-space proximity so walking inside taverns and cottages feels effortless.

### Core Unity Architecture (Suggested Modules)
- **Character & Combat:** `CharacterController` or kinematic `Rigidbody` + Input System + ScriptableObject-driven `WeaponData`, `SpellData`, and `AbilityRunner`.
- **Modular World & Interiors:** Scene Additive Loading for regions/dungeons; NavMeshSurface baked per chunk/zone (with OffMeshLinks for floating platform dashes).
- **RPG Data Layer:** ScriptableObjects for `ItemData`, `QuestGraph` (state-based nodes), `DialogueAsset`, `SkillTreeData`, and `FactionData` with JSON save serialization.
- **AI & Schedules:** Lightweight Behavior Tree / Utility AI for combat enemies and simple Time-of-Day waypoint schedules for village NPCs.

---

## 8. Suggested Vertical Slice (First Playable Milestone)

Before building an entire kingdom, prove the fun and visual magic with a tight **30-minute Vertical Slice**:
1. **One Cozy Village (*Bramblehearth*):** 1 Tavern (enterable via roof cutaway), 1 Blacksmith, 1 Quest Board, 5–6 NPCs with basic routines, warm dusk lighting.
2. **One Connected Wilds Zone (*Whisperwood Outskirts*):** Handcrafted terraced paths, a bandit camp, foraging herbs, and an atmospheric day/dusk lighting shift.
3. **One Floating Sky-Ruin Mini-Dungeon:** 4–5 floating mossy-timber stepping platforms over mist, a dash traversal gap, a glowing Runestone Shrine, and a **Moss-Stone Forest Sentinel** boss fight.
4. **Core Gameplay Loop:** Movement + dodge + sword/bow/fireball + 1 recruitable wolf companion + 3 working skills (Arms, Marksmanship, Runecraft) + 1 multi-step village quest leading into the sky-ruin.
