using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Frequency4
{
    /// <summary>
    /// Handles seated first-person mouse look (clamped), right-click smooth zoom,
    /// and left-click raycast interaction against IInteractable targets.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PlayerLookAndInteract : MonoBehaviour
    {
        [Header("Seated Mouse Look")]
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private float lookSmoothTime = 0.05f;
        [SerializeField] private float minYaw = -88f;
        [SerializeField] private float maxYaw = 88f;
        [SerializeField] private float minPitch = -45f;
        [SerializeField] private float maxPitch = 55f;

        [Header("Right-Click Zoom")]
        [SerializeField] private float defaultFov = 65f;
        [SerializeField] private float zoomedFov = 32f;
        [SerializeField] private float zoomSmoothSpeed = 10f;
        [SerializeField] private float maxLeanDistance = 0.22f;
        [SerializeField] private float minClearanceFromTarget = 0.65f;

        [Header("Interaction")]
        [SerializeField] private float interactDistance = 5f;
        [SerializeField] private LayerMask interactLayerMask = ~0;

        [Header("Reticle")]
        [SerializeField] private bool showCenterReticle = true;
        [SerializeField] private float reticleSize = 4f;

        private Camera playerCamera;
        private DialogueUIController dialogueUI;
        private Vector3 baseLocalPosition;
        private float targetYaw;
        private float targetPitch;
        private float currentYaw;
        private float currentPitch;
        private float yawVelocity;
        private float pitchVelocity;

        private void Awake()
        {
            playerCamera = GetComponent<Camera>();
            dialogueUI = FindFirstObjectByType<DialogueUIController>();
            baseLocalPosition = transform.localPosition;

            Vector3 initialEuler = transform.localEulerAngles;
            targetYaw = NormalizeAngle(initialEuler.y);
            targetPitch = NormalizeAngle(initialEuler.x);
            currentYaw = targetYaw;
            currentPitch = targetPitch;

            if (playerCamera != null)
            {
                defaultFov = playerCamera.fieldOfView;
            }
        }

        private void OnEnable()
        {
            LockCursor();
        }

        private void OnDisable()
        {
            UnlockCursor();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                UnlockCursor();
            }

            if (Mouse.current == null)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                bool isDialogueChoiceOpen = dialogueUI != null && dialogueUI.IsChoiceVisible;
                bool isPointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!isDialogueChoiceOpen && !isPointerOverUI && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    LockCursor();
                }
                return;
            }

            UpdateLook();
            UpdateZoom();
            HandleInteraction();
        }

        private void UpdateLook()
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            float sensitivityMultiplier = playerCamera != null
                ? lookSensitivity * (playerCamera.fieldOfView / Mathf.Max(1f, defaultFov))
                : lookSensitivity;

            targetYaw = Mathf.Clamp(targetYaw + delta.x * sensitivityMultiplier, minYaw, maxYaw);
            targetPitch = Mathf.Clamp(targetPitch - delta.y * sensitivityMultiplier, minPitch, maxPitch);

            currentYaw = Mathf.SmoothDamp(currentYaw, targetYaw, ref yawVelocity, lookSmoothTime);
            currentPitch = Mathf.SmoothDamp(currentPitch, targetPitch, ref pitchVelocity, lookSmoothTime);

            transform.localRotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        }

        private void UpdateZoom()
        {
            if (playerCamera == null)
            {
                return;
            }

            bool isZooming = Mouse.current.rightButton.isPressed;
            float desiredFov = isZooming ? zoomedFov : defaultFov;
            playerCamera.fieldOfView = Mathf.Lerp(
                playerCamera.fieldOfView,
                desiredFov,
                Time.deltaTime * zoomSmoothSpeed
            );

            Vector3 desiredLocalPos = baseLocalPosition;
            if (isZooming)
            {
                float leanAmount = maxLeanDistance;
                Ray centerRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                if (Physics.Raycast(centerRay, out RaycastHit hit, interactDistance, interactLayerMask))
                {
                    float available = Mathf.Max(0f, hit.distance - minClearanceFromTarget);
                    leanAmount = Mathf.Min(maxLeanDistance, available);
                }

                desiredLocalPos = baseLocalPosition + (transform.localRotation * Vector3.forward) * leanAmount;
            }

            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                desiredLocalPos,
                Time.deltaTime * zoomSmoothSpeed
            );
        }

        private void HandleInteraction()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame || playerCamera == null)
            {
                return;
            }

            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayerMask))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    interactable.Interact();
                }
            }
        }

        private void OnGUI()
        {
            if (!showCenterReticle || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            float half = reticleSize * 0.5f;
            Rect rect = new Rect(
                Screen.width * 0.5f - half,
                Screen.height * 0.5f - half,
                reticleSize,
                reticleSize
            );

            Color prevColor = GUI.color;
            GUI.color = new Color(0.7f, 0.92f, 1f, 0.75f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = prevColor;
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private static void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private static float NormalizeAngle(float angle)
        {
            while (angle > 180f) angle -= 360f;
            while (angle < -180f) angle += 360f;
            return angle;
        }
    }
}
