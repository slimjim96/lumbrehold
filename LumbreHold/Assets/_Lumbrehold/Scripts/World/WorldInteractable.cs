using UnityEngine;

namespace LUMBREHOLD
{
    public enum InteractableKind
    {
        MarenInnkeeper,
        TorinBlacksmith,
        PipPeddler,
        NoticeBoard,
        IronCrate,
        SecretChest,
        WaygateShard,
        ClueStoneVillage,
        ClueStoneMillstream,
        SymmetricalObelisk
    }

    /// <summary>
    /// Attached to village NPCs, the notice board, quest crate, secret chest,
    /// and the pulsing Board 1 Waygate. Press F when nearby to interact.
    /// </summary>
    public class WorldInteractable : MonoBehaviour
    {
        public InteractableKind Kind;
        public string PromptLabel = "Interact";
        public float InteractRadius = 3.2f;
        public bool IsConsumed;

        private Transform _player;

        public bool IsPlayerInRange()
        {
            if (IsConsumed) return false;
            if (_player == null)
            {
                var p = FindFirstObjectByType<PlayerControllerIso>();
                if (p != null) _player = p.transform;
                else return false;
            }
            return Vector3.Distance(transform.position, _player.position) <= InteractRadius;
        }

        public void TriggerInteract(PrototypeHUD hud)
        {
            var mgr = QuestAndLootManager.Instance;
            if (mgr == null || IsConsumed) return;

            switch (Kind)
            {
                case InteractableKind.IronCrate:
                    IsConsumed = true;
                    mgr.HasTorinCrate = true;
                    mgr.IronIngots += 3;
                    mgr.ShowToast("Picked up Torin's Iron Crate! Return to Torin at the Forge.", 4.5f);
                    gameObject.SetActive(false);
                    break;

                case InteractableKind.SecretChest:
                    IsConsumed = true;
                    mgr.OpenSecretChest();
                    PlayerControllerIso.SpawnPulseVFX(transform.position + Vector3.up, new Color(1f, 0.85f, 0.2f), 2.4f);
                    transform.localScale = new Vector3(1.1f, 0.35f, 0.8f); // visual "opened" look
                    break;

                case InteractableKind.ClueStoneVillage:
                    IsConsumed = true;
                    mgr.ClueVillageFound = true;
                    mgr.LanternSparks += 1;
                    mgr.AddXP(15);
                    PlayerControllerIso.SpawnPulseVFX(transform.position + Vector3.up, new Color(0.2f, 0.9f, 1f), 1.8f);
                    mgr.ShowToast("Field Note Logged! \"The OWL perches dead CENTER, watching the quiet pines.\" (+1 Spark)", 5.5f);
                    break;

                case InteractableKind.ClueStoneMillstream:
                    IsConsumed = true;
                    mgr.ClueMillstreamFound = true;
                    mgr.LanternSparks += 1;
                    mgr.AddXP(15);
                    PlayerControllerIso.SpawnPulseVFX(transform.position + Vector3.up, new Color(0.2f, 0.9f, 1f), 1.8f);
                    mgr.ShowToast("Field Note Logged! \"At dusk, the WOLF hunts to the LEFT of the Owl.\" (+1 Spark)", 5.5f);
                    break;

                case InteractableKind.SymmetricalObelisk:
                    if (mgr.ObeliskPuzzleSolved)
                    {
                        mgr.ShowToast("The obelisk hums quietly in perfect cyan symmetry.");
                        return;
                    }
                    if (WaygatePuzzleSystem.Instance != null)
                        WaygatePuzzleSystem.Instance.OpenPuzzle(PuzzleKind.SymmetricalMossObelisk);
                    break;

                case InteractableKind.WaygateShard:
                    if (!mgr.GrimfangDefeated)
                    {
                        mgr.ShowToast("Defeat Grimfang the Bandit Captain first—then break the Waygate Seal!");
                        return;
                    }
                    if (mgr.WaygateInspected)
                    {
                        mgr.ShowToast("The Whisperwood Waygate is open! Ready for Board 2: Deep Whisperwood.");
                        return;
                    }
                    PlayerControllerIso.SpawnPulseVFX(transform.position + Vector3.up * 1.5f, new Color(0.2f, 0.95f, 1f), 3.5f);
                    if (WaygatePuzzleSystem.Instance != null)
                        WaygatePuzzleSystem.Instance.OpenPuzzle(PuzzleKind.WhisperingTotemsWaygate);
                    break;

                default:
                    hud.OpenDialogue(Kind);
                    break;
            }
        }
    }
}
