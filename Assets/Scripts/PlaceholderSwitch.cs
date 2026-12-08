using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Placeholder interactive switch that logs its name to the Unity Console when clicked.
    /// </summary>
    public class PlaceholderSwitch : MonoBehaviour, IInteractable
    {
        [SerializeField] private string switchName;
        [SerializeField] private bool isToggle = true;
        [SerializeField] private Transform leverPivot;
        [SerializeField] private float onAngle = 25f;
        [SerializeField] private float offAngle = -25f;

        private bool isOn;

        private void Awake()
        {
            if (string.IsNullOrWhiteSpace(switchName))
            {
                switchName = gameObject.name;
            }

            ApplyVisualState();
        }

        public void Interact()
        {
            if (isToggle)
            {
                isOn = !isOn;
                ApplyVisualState();
            }

            Debug.Log(switchName);
        }

        private void ApplyVisualState()
        {
            if (leverPivot != null)
            {
                float angle = isOn ? onAngle : offAngle;
                leverPivot.localRotation = Quaternion.Euler(angle, 0f, 0f);
            }
        }
    }
}
