using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Bridges seated 3D reticle raycasts (IInteractable) to a World-Space uGUI Button.
    /// </summary>
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    public class SonarButtonInteractable : MonoBehaviour, IInteractable
    {
        private UnityEngine.UI.Button cachedButton;

        private void Awake()
        {
            cachedButton = GetComponent<UnityEngine.UI.Button>();
        }

        public void Interact()
        {
            if (cachedButton != null && cachedButton.interactable)
            {
                cachedButton.onClick.Invoke();
            }
        }
    }
}
