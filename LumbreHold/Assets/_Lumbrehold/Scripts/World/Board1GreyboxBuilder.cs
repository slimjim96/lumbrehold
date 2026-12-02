using UnityEngine;

namespace LUMBREHOLD
{
    /// <summary>
    /// ONE-CLICK BOARD 1 GREYBOX BUILDER:
    /// Drop this component on an empty GameObject in any blank Unity 3D/URP scene and press Play!
    /// Builds Bramblehearth Village, Cutaway Tavern, Forge, Lower Timber Road, Floating Secret Chest,
    /// Millstream Moss-Boar Clearing, Bandit Roadblock (Grimfang), and Whisperwood Waygate out of color-coded shapes.
    /// </summary>
    public class Board1GreyboxBuilder : MonoBehaviour
    {
        private readonly Color _mossGreen = new Color(0.24f, 0.48f, 0.22f);
        private readonly Color _timberBrown = new Color(0.36f, 0.22f, 0.12f);
        private readonly Color _cobbleGrey = new Color(0.46f, 0.48f, 0.45f);
        private readonly Color _tavernFloor = new Color(0.48f, 0.32f, 0.18f);
        private readonly Color _amberGlow = new Color(1.0f, 0.65f, 0.18f);
        private readonly Color _cyanGlow = new Color(0.18f, 0.88f, 1.0f);
        private readonly Color _npcTeal = new Color(0.22f, 0.65f, 0.58f);

        private void Start()
        {
            SetupAtmosphere();

            // Core singletons, Puzzle Overlay & HUD
            gameObject.AddComponent<QuestAndLootManager>();
            gameObject.AddComponent<WaygatePuzzleSystem>();
            gameObject.AddComponent<PrototypeHUD>();

            Transform world = new GameObject("Board1_Bramblehearth").transform;

            BuildZone1A_VillageAndTavern(world);
            BuildZone1B_LowerTimberRoadAndSecretTile(world);
            BuildZone1C_MillstreamClearing(world);
            BuildZone1D_BanditRoadblockAndWaygate(world);

            // Spawn Hero inside The Bramblehearth Tavern!
            GameObject playerObj = new GameObject("PlayerHero");
            playerObj.transform.position = new Vector3(0f, 1.2f, 0f);
            playerObj.AddComponent<CharacterController>();
            var player = playerObj.AddComponent<PlayerControllerIso>();
            player.BuildGreyboxAvatar(HeroClass.Warrior, HeroLineage.SylvanFoxkin);

            // Setup Isometric Camera
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
            }
            var isoCam = cam.gameObject.GetComponent<IsoCameraFollow>() ?? cam.gameObject.AddComponent<IsoCameraFollow>();
            isoCam.Target = playerObj.transform;
            isoCam.ApplyProjection();
        }

        private void SetupAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.08f, 0.19f, 0.20f); // misty emerald-teal forest haze
            RenderSettings.fogDensity = 0.015f;
            RenderSettings.ambientLight = new Color(0.32f, 0.42f, 0.40f);

            if (FindFirstObjectByType<Light>() == null)
            {
                GameObject sunObj = new GameObject("SunLight");
                Light sun = sunObj.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.color = new Color(1f, 0.92f, 0.78f);
                sun.intensity = 1.25f;
                sunObj.transform.rotation = Quaternion.Euler(48f, -25f, 0f);
            }
        }

        private void BuildZone1A_VillageAndTavern(Transform root)
        {
            Transform z1a = new GameObject("Zone1A_VillageHub").transform;
            z1a.SetParent(root, false);

            // Main Village Terrace + Roped-Timber Frame
            CreateTerrace(z1a, "VillagePlaza", new Vector3(0f, 0f, 0f), new Vector3(22f, 1.5f, 22f), _cobbleGrey);

            // The Bramblehearth Tavern (Cutaway Building around x:-3..3, z:-3..3)
            GreyboxVisuals.CreateBox("TavernFloor", new Vector3(0f, 0.06f, 0f), new Vector3(8.5f, 0.12f, 7.5f), _tavernFloor, z1a);
            GreyboxVisuals.CreateBox("TavernWallBackN", new Vector3(0f, 2.0f, 3.7f), new Vector3(8.5f, 4.0f, 0.4f), _timberBrown, z1a);
            GreyboxVisuals.CreateBox("TavernWallBackW", new Vector3(-4.2f, 2.0f, 0f), new Vector3(0.4f, 4.0f, 7.5f), _timberBrown, z1a);
            GreyboxVisuals.CreateBox("HearthFireplace", new Vector3(-3.3f, 1.1f, 2.5f), new Vector3(1.2f, 2.0f, 1.8f), _cobbleGrey, z1a);
            GreyboxVisuals.CreateBox("HearthFireGlow", new Vector3(-2.7f, 0.7f, 2.5f), new Vector3(0.4f, 0.7f, 1.0f), _amberGlow, z1a, true, false);
            AddWarmLight(z1a, new Vector3(-2.0f, 2.5f, 2.0f), 11f);

            // Cutaway Roof Group (hides automatically while player is inside!)
            GameObject roofGroup = new GameObject("TavernRoofCutaway");
            roofGroup.transform.SetParent(z1a, false);
            GreyboxVisuals.CreateBox("MossyRoof", new Vector3(0f, 4.25f, 0f), new Vector3(9.4f, 0.7f, 8.4f), _mossGreen, roofGroup.transform, false, false);
            GreyboxVisuals.CreateBox("FrontWallS", new Vector3(0f, 2.0f, -3.7f), new Vector3(8.5f, 3.8f, 0.3f), _timberBrown, roofGroup.transform, false, false);

            GameObject trigObj = new GameObject("TavernCutawayTrigger");
            trigObj.transform.SetParent(z1a, false);
            trigObj.transform.position = new Vector3(0f, 1.5f, 0f);
            BoxCollider bc = trigObj.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(8.2f, 3.5f, 7.2f);
            var cutaway = trigObj.AddComponent<InteriorCutawayTrigger>();
            cutaway.RoofGroup = roofGroup;
            roofGroup.SetActive(false); // Player spawns inside tavern

            // Maren (Innkeeper inside Tavern)
            CreateNPC(z1a, "Maren_Innkeeper", new Vector3(2.2f, 0f, 2.0f), InteractableKind.MarenInnkeeper, "Talk to Maren (Innkeeper)");

            // Blacksmith Forge Terrace (West across short log bridge)
            CreateTerrace(z1a, "ForgeTerrace", new Vector3(-16f, 0f, 2f), new Vector3(9f, 1.5f, 9f), _mossGreen);
            GreyboxVisuals.CreateBox("LogBridge", new Vector3(-11.2f, -0.05f, 2f), new Vector3(3.6f, 0.35f, 3.0f), _timberBrown, z1a);
            GreyboxVisuals.CreateBox("ForgeHearth", new Vector3(-17.5f, 1.0f, 3.5f), new Vector3(2.2f, 2.0f, 1.8f), _cobbleGrey, z1a);
            GreyboxVisuals.CreateBox("ForgeFire", new Vector3(-17.0f, 1.2f, 3.0f), new Vector3(0.9f, 0.6f, 0.9f), _amberGlow, z1a, true, false);
            AddWarmLight(z1a, new Vector3(-16.5f, 2.8f, 3.0f), 9f);
            CreateNPC(z1a, "Torin_Blacksmith", new Vector3(-15.5f, 0f, 1.2f), InteractableKind.TorinBlacksmith, "Talk to Torin (Blacksmith)");

            // Pip's Market Stall & Town Notice Board
            GreyboxVisuals.CreateBox("MarketStall", new Vector3(7.2f, 1.1f, -5.5f), new Vector3(2.8f, 2.2f, 2.0f), _timberBrown, z1a);
            CreateNPC(z1a, "Pip_Peddler", new Vector3(5.8f, 0f, -5.5f), InteractableKind.PipPeddler, "Shop with Pip (Potions)");

            GameObject board = GreyboxVisuals.CreateBox("NoticeBoard", new Vector3(6.5f, 1.2f, 4.5f), new Vector3(2.0f, 2.0f, 0.35f), _amberGlow, z1a);
            var nbInt = board.AddComponent<WorldInteractable>();
            nbInt.Kind = InteractableKind.NoticeBoard;
            nbInt.PromptLabel = "Read Town Notice Board";

            // Witcher-style Clue Stone #1 (Bramblehearth Plaza)
            GameObject clue1 = GreyboxVisuals.CreateBox("ClueStone_Village", new Vector3(3.6f, 0.95f, 8.2f), new Vector3(0.9f, 1.9f, 0.7f), _cyanGlow, z1a, true);
            var c1Int = clue1.AddComponent<WorldInteractable>();
            c1Int.Kind = InteractableKind.ClueStoneVillage;
            c1Int.PromptLabel = "Inspect Carved Clue Stone (Plaza)";

            // Side Puzzle: Eerily Symmetrical Black-and-Cyan Obelisk on East Village Edge
            GameObject obelisk = GreyboxVisuals.CreateBox("SymmetricalObelisk", new Vector3(9.2f, 1.5f, 1.2f), new Vector3(1.1f, 3.0f, 1.1f), new Color(0.14f, 0.16f, 0.20f), z1a);
            GreyboxVisuals.CreateBox("ObeliskRuneCore", new Vector3(0f, 0.3f, 0f), new Vector3(1.18f, 0.45f, 1.18f), _cyanGlow, obelisk.transform, true, false);
            var obInt = obelisk.AddComponent<WorldInteractable>();
            obInt.Kind = InteractableKind.SymmetricalObelisk;
            obInt.PromptLabel = "Examine Symmetrical Moss Obelisk (Puzzle)";

            // Background giant misty tree trunks around village edges
            CreateGiantTree(z1a, new Vector3(-23f, 0f, 14f));
            CreateGiantTree(z1a, new Vector3(17f, 0f, -12f));
            CreateGiantTree(z1a, new Vector3(18f, 0f, 14f));
        }

        private void BuildZone1B_LowerTimberRoadAndSecretTile(Transform root)
        {
            Transform z1b = new GameObject("Zone1B_LowerTimberRoad").transform;
            z1b.SetParent(root, false);

            // North road stretching out of Bramblehearth
            CreateTerrace(z1b, "TimberRoadNorth", new Vector3(0f, 0f, 20f), new Vector3(9f, 1.5f, 19f), _mossGreen);

            // 2 Warm-up Highway Bandits
            SpawnEnemy(EnemyKind.Bandit, new Vector3(-1.5f, 0.1f, 20f));
            SpawnEnemy(EnemyKind.Bandit, new Vector3(2.0f, 0.1f, 22f));

            // Floating Secret Mossy Tile off the East side (Jump with Heroic Leap or Arcane Blink!)
            CreateTerrace(z1b, "FloatingSecretTile", new Vector3(9.5f, 0.25f, 21f), new Vector3(5.2f, 1.2f, 5.2f), _mossGreen);
            GameObject chest = GreyboxVisuals.CreateBox("SecretChest", new Vector3(9.5f, 0.7f, 21f), new Vector3(1.1f, 0.8f, 0.8f), _amberGlow, z1b, true);
            var chestInt = chest.AddComponent<WorldInteractable>();
            chestInt.Kind = InteractableKind.SecretChest;
            chestInt.PromptLabel = "Open Secret Chest";
        }

        private void BuildZone1C_MillstreamClearing(Transform root)
        {
            Transform z1c = new GameObject("Zone1C_MillstreamClearing").transform;
            z1c.SetParent(root, false);

            // Branch West off the road into Millstream Clearing
            GreyboxVisuals.CreateBox("MillFootbridge", new Vector3(-8.5f, -0.05f, 24f), new Vector3(8.5f, 0.35f, 3.6f), _cobbleGrey, z1c);
            CreateTerrace(z1c, "MillClearing", new Vector3(-19f, 0f, 25f), new Vector3(14f, 1.5f, 13f), _mossGreen);

            // Witcher-style Clue Stone #2 (Millstream Crossing)
            GameObject clue2 = GreyboxVisuals.CreateBox("ClueStone_Millstream", new Vector3(-13.8f, 0.95f, 21.5f), new Vector3(0.9f, 1.9f, 0.7f), _cyanGlow, z1c, true);
            var c2Int = clue2.AddComponent<WorldInteractable>();
            c2Int.Kind = InteractableKind.ClueStoneMillstream;
            c2Int.PromptLabel = "Inspect Mossy Clue Stone (Millstream)";

            // Torin's Stolen Iron Crate
            GameObject crate = GreyboxVisuals.CreateBox("TorinIronCrate", new Vector3(-22f, 0.75f, 26.5f), new Vector3(1.3f, 1.1f, 1.3f), _amberGlow, z1c, true);
            var crateInt = crate.AddComponent<WorldInteractable>();
            crateInt.Kind = InteractableKind.IronCrate;
            crateInt.PromptLabel = "Pick Up Torin's Iron Crate";

            // Guarded by 1 Bandit + 1 Giant Moss-Boar!
            SpawnEnemy(EnemyKind.Bandit, new Vector3(-17f, 0.1f, 23f));
            SpawnEnemy(EnemyKind.MossBoar, new Vector3(-20f, 0.1f, 26f));
        }

        private void BuildZone1D_BanditRoadblockAndWaygate(Transform root)
        {
            Transform z1d = new GameObject("Zone1D_RoadblockAndWaygate").transform;
            z1d.SetParent(root, false);

            // Wider Boss Arena Terrace North of Timber Road
            CreateTerrace(z1d, "BossArena", new Vector3(0f, 0f, 39f), new Vector3(18f, 1.5f, 19f), _mossGreen);

            // Wooden Bandit Barricade props
            GreyboxVisuals.CreateBox("BarricadeL", new Vector3(-5.5f, 0.9f, 33f), new Vector3(4.5f, 1.6f, 0.9f), _timberBrown, z1d);
            GreyboxVisuals.CreateBox("BarricadeR", new Vector3(5.5f, 0.9f, 33f), new Vector3(4.5f, 1.6f, 0.9f), _timberBrown, z1d);
            GreyboxVisuals.CreateBox("CampfireGlow", new Vector3(0f, 0.45f, 36.5f), new Vector3(1.1f, 0.6f, 1.1f), _amberGlow, z1d, true, false);
            AddWarmLight(z1d, new Vector3(0f, 2.5f, 36.5f), 10f);

            // Grimfang the Bandit Captain!
            SpawnEnemy(EnemyKind.GrimfangBoss, new Vector3(0f, 0.1f, 40.5f));

            // Whisperwood Waygate Arch & Pulsing Cyan Root-Shard
            GreyboxVisuals.CreateBox("WaygatePillarL", new Vector3(-3.2f, 2.6f, 46.5f), new Vector3(1.2f, 5.2f, 1.2f), _cobbleGrey, z1d);
            GreyboxVisuals.CreateBox("WaygatePillarR", new Vector3(3.2f, 2.6f, 46.5f), new Vector3(1.2f, 5.2f, 1.2f), _cobbleGrey, z1d);
            GreyboxVisuals.CreateBox("WaygateLintle", new Vector3(0f, 5.4f, 46.5f), new Vector3(7.8f, 1.1f, 1.4f), _cobbleGrey, z1d);

            GameObject shard = GreyboxVisuals.CreateBox("RootShard", new Vector3(0f, 1.6f, 46.5f), new Vector3(0.9f, 2.2f, 0.9f), _cyanGlow, z1d, true);
            var gateInt = shard.AddComponent<WorldInteractable>();
            gateInt.Kind = InteractableKind.WaygateShard;
            gateInt.PromptLabel = "Inspect Pulsing Waygate Shard";
            gateInt.InteractRadius = 4.2f;
        }

        private void CreateTerrace(Transform parent, string name, Vector3 center, Vector3 size, Color topColor)
        {
            // Main walkable slab (top surface sits neatly at y = center.y)
            GreyboxVisuals.CreateBox(name, new Vector3(center.x, center.y - size.y * 0.5f, center.z), size, topColor, parent);
            // Chunky roped-timber trim underneath to echo the reference webp aesthetic
            GreyboxVisuals.CreateBox(name + "_LogTrim", new Vector3(center.x, center.y - size.y * 0.55f, center.z),
                new Vector3(size.x + 0.55f, size.y * 0.65f, size.z + 0.55f), _timberBrown, parent, false, false);
        }

        private void CreateNPC(Transform parent, string name, Vector3 pos, InteractableKind kind, string prompt)
        {
            GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = name;
            npc.transform.SetParent(parent, false);
            npc.transform.position = pos + Vector3.up * 0.95f;
            npc.transform.localScale = new Vector3(0.75f, 0.85f, 0.75f);
            npc.GetComponent<Renderer>().sharedMaterial = GreyboxVisuals.MakeMaterial(_npcTeal);

            // Golden exclamation marker cube floating overhead
            GreyboxVisuals.CreateBox("QuestMarker", new Vector3(0f, 1.8f, 0f), new Vector3(0.28f, 0.55f, 0.28f), _amberGlow, npc.transform, true, false);

            var interactable = npc.AddComponent<WorldInteractable>();
            interactable.Kind = kind;
            interactable.PromptLabel = prompt;
        }

        private void SpawnEnemy(EnemyKind kind, Vector3 pos)
        {
            GameObject go = new GameObject($"Enemy_{kind}");
            var ai = go.AddComponent<EnemyAIPrototype>();
            ai.Init(kind, pos);
        }

        private void CreateGiantTree(Transform parent, Vector3 pos)
        {
            GreyboxVisuals.CreateBox("GiantTrunk", pos + Vector3.up * 8f, new Vector3(3.4f, 18f, 3.4f), _timberBrown, parent, false, false);
            GreyboxVisuals.CreateBox("GiantCanopy", pos + Vector3.up * 16f, new Vector3(10f, 4f, 10f), _mossGreen, parent, false, false);
        }

        private void AddWarmLight(Transform parent, Vector3 pos, float range)
        {
            GameObject lObj = new GameObject("WarmLanternLight");
            lObj.transform.SetParent(parent, false);
            lObj.transform.position = pos;
            Light l = lObj.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.72f, 0.35f);
            l.intensity = 4.5f;
            l.range = range;
        }
    }
}
