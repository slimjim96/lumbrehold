using UnityEngine;

namespace LUMBREHOLD
{
    public enum PuzzleKind
    {
        WhisperingTotemsWaygate,
        SymmetricalMossObelisk
    }

    /// <summary>
    /// Playable Puzzle Agent / Skyrim-inspired puzzle overlay system for Board 1:
    /// 1) Whispering Totems (Deductive 3-dial lock using Witcher-style clues + deadpan hints)
    /// 2) Symmetrical Moss Obelisk (3x3 Kubrick-style rune alignment grid for bonus loot)
    /// Includes Lantern Spark progressive hints and Gold/Silver/Bronze Investigator Stamps.
    /// </summary>
    public class WaygatePuzzleSystem : MonoBehaviour
    {
        public static WaygatePuzzleSystem Instance { get; private set; }
        public bool IsPuzzleOpen { get; private set; }

        private PuzzleKind _activePuzzle;
        private string _feedbackText = "";
        private int _hintsRevealed = 0;
        private int _wrongAttempts = 0;
        private bool _justSolved = false;
        private string _stampResult = "";

        // Puzzle 1: 3-Dial Totem Lock (Solution: WOLF [0], OWL [1], MOTH [2])
        private readonly string[] _totemSymbols = { "WOLF", "OWL", "MOTH", "ROOT" };
        private readonly int[] _dialIndices = { 3, 3, 3 }; // Start all on ROOT

        // Puzzle 2: 3x3 Symmetrical Rune Grid (Lights-out style — make all 9 tiles glow CYAN!)
        private bool[,] _grid = new bool[3, 3];

        private void Awake()
        {
            Instance = this;
            ResetGridPuzzle();
        }

        private void ResetGridPuzzle()
        {
            // Solvable in 2 clean moves (clicking center + top-center, or experimenting freely)
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    _grid[r, c] = true;

            // Apply 2 reverse toggles so the starting pattern looks eerily symmetrical!
            ToggleGridCell(1, 1);
            ToggleGridCell(0, 1);
        }

        public void OpenPuzzle(PuzzleKind kind)
        {
            _activePuzzle = kind;
            IsPuzzleOpen = true;
            _justSolved = false;
            _feedbackText = "";
            _hintsRevealed = 0;
            _wrongAttempts = 0;
            _stampResult = "";

            if (kind == PuzzleKind.SymmetricalMossObelisk && !QuestAndLootManager.Instance.ObeliskPuzzleSolved)
            {
                ResetGridPuzzle();
            }
        }

        public void ClosePuzzle()
        {
            IsPuzzleOpen = false;
        }

        private void Update()
        {
            if (IsPuzzleOpen && IsoInput.GetKeyDown(IsoKey.Escape))
            {
                ClosePuzzle();
            }
        }

        private void OnGUI()
        {
            if (!IsPuzzleOpen) return;
            var mgr = QuestAndLootManager.Instance;
            if (mgr == null) return;

            // Darken backdrop slightly so puzzle feels like a tactile Puzzle Agent parchment/stone overlay
            Color prev = GUI.color;
            GUI.color = new Color(0.04f, 0.08f, 0.09f, 0.78f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = prev;

            float w = 640f, h = 470f;
            Rect box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

            string title = _activePuzzle == PuzzleKind.WhisperingTotemsWaygate
                ? "WAYGATE SEAL — THE WHISPERING TOTEMS"
                : "ANCIENT ANOMALY — THE SYMMETRICAL MOSS OBELISK";

            GUI.Box(box, title);
            GUILayout.BeginArea(new Rect(box.x + 24, box.y + 38, w - 48, h - 52));

            if (_activePuzzle == PuzzleKind.WhisperingTotemsWaygate)
                DrawTotemPuzzle(mgr);
            else
                DrawObeliskGridPuzzle(mgr);

            GUILayout.FlexibleSpace();

            if (!string.IsNullOrEmpty(_feedbackText))
            {
                GUILayout.Box(_feedbackText);
                GUILayout.Space(6);
            }

            GUILayout.BeginHorizontal();
            if (!_justSolved)
            {
                GUI.enabled = mgr.LanternSparks > 0 && _hintsRevealed < 3;
                if (GUILayout.Button($"Use Hint ({mgr.LanternSparks} Lantern Sparks left) [{_hintsRevealed}/3]", GUILayout.Height(32)))
                {
                    mgr.LanternSparks--;
                    _hintsRevealed++;
                    _feedbackText = GetProgressiveHint(_activePuzzle, _hintsRevealed);
                }
                GUI.enabled = true;
            }

            if (GUILayout.Button(_justSolved ? "Continue Journey (Esc)" : "Step Back (Esc)", GUILayout.Height(32), GUILayout.Width(190)))
            {
                ClosePuzzle();
            }
            GUILayout.EndHorizontal();

            GUILayout.EndArea();
        }

        private void DrawTotemPuzzle(QuestAndLootManager mgr)
        {
            GUILayout.Label("The cyan Waygate hums softly—like wind through pine needles in an empty room. Align the three carved totems to break the seal.");
            GUILayout.Space(8);

            // Witcher-style collected Field Notes
            GUILayout.Label("=== YOUR FIELD NOTES (Inspect Clue Stones around Board 1!) ===");
            GUILayout.Label(mgr.ClueVillageFound
                ? "✓ [Plaza Stone]: \"The OWL never looks at the village edge—it perches dead CENTER, watching the quiet pines.\""
                : "• [Missing Clue 1]: Inspect the carved clue stone near Bramblehearth Plaza.");
            GUILayout.Label(mgr.ClueMillstreamFound
                ? "✓ [Millstream Stone]: \"At dusk, the WOLF hunts to the LEFT of the Owl. Never beside the Moth's empty hollow.\""
                : "• [Missing Clue 2]: Inspect the mossy clue stone near the Millstream Bridge.");
            GUILayout.Label("✓ [Rowan's Deadpan Margin Note]: \"The MOTH always flutters to the RIGHT lantern. County surveyor stopped asking why years ago.\"");

            GUILayout.Space(16);

            // Three interactive stone dials
            GUILayout.BeginHorizontal();
            string[] labels = { "LEFT PILLAR", "CENTER PILLAR", "RIGHT PILLAR" };
            for (int i = 0; i < 3; i++)
            {
                GUILayout.BeginVertical("box");
                GUILayout.Label(labels[i]);
                GUILayout.Space(6);
                if (GUILayout.Button($"[  {_totemSymbols[_dialIndices[i]]}  ]", GUILayout.Height(48)))
                {
                    if (!_justSolved)
                        _dialIndices[i] = (_dialIndices[i] + 1) % _totemSymbols.Length;
                }
                GUILayout.Label("(Click to rotate)");
                GUILayout.EndVertical();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(14);

            if (!_justSolved)
            {
                if (GUILayout.Button("PRESS WAYGATE SEAL (SUBMIT)", GUILayout.Height(40)))
                {
                    // Solution: Left=WOLF(0), Center=OWL(1), Right=MOTH(2)
                    if (_dialIndices[0] == 0 && _dialIndices[1] == 1 && _dialIndices[2] == 2)
                    {
                        CompleteActivePuzzle(mgr);
                    }
                    else
                    {
                        _wrongAttempts++;
                        _feedbackText = "The stone grinds with a dry, unsettling cough—nothing opens. The pines seem to lean slightly closer. Check your Field Notes or use a Lantern Spark.";
                    }
                }
            }
            else
            {
                GUILayout.Box($"SEAL BROKEN!  {_stampResult}\n\nA nearby mossy boulder lifts three inches into the emerald mist.\nElder Rowan calls out: \"That did it! The road to Board 2: Deep Whisperwood is open—and hunters say poachers trapped a silver-grey wolf just past the bridge!\"");
            }
        }

        private void DrawObeliskGridPuzzle(QuestAndLootManager mgr)
        {
            GUILayout.Label("An eerily symmetrical black basalt obelisk hums at the edge of town. Clicking a rune flips it and its orthogonal neighbors. Light ALL 9 runes cyan to restore symmetry.");
            GUILayout.Space(10);

            // 3x3 Grid
            for (int r = 0; r < 3; r++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                for (int c = 0; c < 3; c++)
                {
                    bool lit = _grid[r, c];
                    Color prev = GUI.backgroundColor;
                    GUI.backgroundColor = lit ? new Color(0.2f, 0.9f, 1f) : new Color(0.22f, 0.24f, 0.28f);
                    if (GUILayout.Button(lit ? "✦ CYAN ✦" : "· DARK ·", GUILayout.Width(105), GUILayout.Height(56)))
                    {
                        if (!_justSolved)
                        {
                            ToggleGridCell(r, c);
                            if (IsGridAllLit()) CompleteActivePuzzle(mgr);
                        }
                    }
                    GUI.backgroundColor = prev;
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(10);

            if (!_justSolved)
            {
                if (GUILayout.Button("Reset Obelisk Symmetry", GUILayout.Height(28)))
                    ResetGridPuzzle();
            }
            else
            {
                GUILayout.Box($"SYMMETRY RESTORED!  {_stampResult}\n\nA hollow compartment clicks open with unsettling precision.\nFound: +2 Runic Shards, +1 Lantern Spark, +45 Gold & +50 XP!");
            }
        }

        private void ToggleGridCell(int r, int c)
        {
            Flip(r, c);
            Flip(r - 1, c);
            Flip(r + 1, c);
            Flip(r, c - 1);
            Flip(r, c + 1);
        }

        private void Flip(int r, int c)
        {
            if (r >= 0 && r < 3 && c >= 0 && c < 3)
                _grid[r, c] = !_grid[r, c];
        }

        private bool IsGridAllLit()
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    if (!_grid[r, c]) return false;
            return true;
        }

        private void CompleteActivePuzzle(QuestAndLootManager mgr)
        {
            _justSolved = true;
            bool gold = _hintsRevealed == 0 && _wrongAttempts == 0;
            bool silver = _hintsRevealed <= 1 && _wrongAttempts <= 2;
            _stampResult = gold ? "[GOLD INVESTIGATOR SEAL!]" : (silver ? "[SILVER SEAL]" : "[BRONZE SEAL]");

            int bonusGold = gold ? 40 : (silver ? 20 : 10);
            int bonusXP = gold ? 75 : 50;

            if (_activePuzzle == PuzzleKind.WhisperingTotemsWaygate)
            {
                mgr.WaygateInspected = true;
                mgr.Gold += bonusGold;
                mgr.AddXP(bonusXP);
                mgr.ShowToast($"Waygate Unsealed! {_stampResult} (+{bonusXP} XP, +{bonusGold}g) — Board 1 Complete!", 6f);
            }
            else
            {
                mgr.ObeliskPuzzleSolved = true;
                mgr.RunicShards += 2;
                mgr.LanternSparks += 1;
                mgr.Gold += 45 + bonusGold;
                mgr.AddXP(50);
                mgr.ShowToast($"Moss Obelisk Solved! {_stampResult} (+2 Runic Shards, +1 Lantern Spark)", 5f);
            }
            _feedbackText = "";
        }

        private string GetProgressiveHint(PuzzleKind kind, int level)
        {
            if (kind == PuzzleKind.WhisperingTotemsWaygate)
            {
                if (level == 1) return "HINT 1: Start with the Center Pillar—Elder Rowan says the birds always prefer the middle vantage.";
                if (level == 2) return "HINT 2: Place OWL in the Center. The Wolf hunts to the Left, leaving the Moth on the Right.";
                return "HINT 3 (Solution): Set Left = WOLF, Center = OWL, Right = MOTH, then press Submit!";
            }
            else
            {
                if (level == 1) return "HINT 1: The starting pattern is symmetrical vertically—only 2 clicks along the center column are needed!";
                if (level == 2) return "HINT 2: Reset the grid, then click the exact CENTER tile and the TOP-CENTER tile.";
                return "HINT 3 (Solution): Click 'Reset Obelisk Symmetry', then click Row 1 Center (top-middle) and Row 2 Center (dead middle)!";
            }
        }
    }
}
