using UnityEngine;

namespace LUMBREHOLD
{
    /// <summary>
    /// Hides the Tavern roof & front cutaway walls when the player steps inside,
    /// recreating the seamless cutaway interior with zero loading screens.
    /// </summary>
    public class InteriorCutawayTrigger : MonoBehaviour
    {
        public GameObject RoofGroup;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerControllerIso>() != null && RoofGroup != null)
                RoofGroup.SetActive(false);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<PlayerControllerIso>() != null && RoofGroup != null)
                RoofGroup.SetActive(true);
        }
    }
}
