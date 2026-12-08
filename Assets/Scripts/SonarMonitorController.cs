using System;
using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Controls the Center Console World-Space sonar display in RelayPost9_Main:
    /// tracks Lyra's thermal blip across 5 Vesper waypoints via 4 bulkhead override buttons,
    /// fires OnWaypointReached(int index), and handles the Act 3 mimic distortion twist.
    /// </summary>
    public class SonarMonitorController : MonoBehaviour
    {
        public static readonly Color32 BgDarkColor = new Color32(0x0B, 0x0C, 0x10, 0xFF);
        public static readonly Color32 CyanLineColor = new Color32(0x38, 0xBD, 0xF8, 0xFF);
        public static readonly Color32 CyanGlowColor = new Color32(0x38, 0xBD, 0xF8, 0x70);
        public static readonly Color32 DoorLockedBgColor = new Color32(0x0F, 0x17, 0x20, 0xFF);
        public static readonly Color32 DoorReadyBgColor = new Color32(0x10, 0x35, 0x4A, 0xFF);
        public static readonly Color32 DoorUnlockedBgColor = new Color32(0x38, 0xBD, 0xF8, 0xFF);
        public static readonly Color32 GateLockedColor = new Color32(0xF5, 0x9E, 0x0B, 0xD8);
        public static readonly Color32 MimicAlertColor = new Color32(0xF4, 0x3F, 0x5E, 0xFF);

        public event Action<int> OnWaypointReached;

        [Header("Waypoints (0: Deck C -> 4: Escape Pod Bay)")]
        [SerializeField] private RectTransform[] waypoints = new RectTransform[5];
        [SerializeField] private RectTransform relayPost9Target;

        [Header("Lyra Thermal Blip")]
        [SerializeField] private RectTransform lyraBlip;
        [SerializeField] private UnityEngine.UI.Image lyraBlipCore;
        [SerializeField] private UnityEngine.UI.Image lyraBlipGlow;
        [SerializeField] private float blipMoveSpeed = 200f;

        [Header("Override Door Controls (Doors 1-4)")]
        [SerializeField] private UnityEngine.UI.Button[] doorButtons = new UnityEngine.UI.Button[4];
        [SerializeField] private TMPro.TextMeshProUGUI[] doorButtonLabels = new TMPro.TextMeshProUGUI[4];
        [SerializeField] private UnityEngine.UI.Image[] doorBlueprintGates = new UnityEngine.UI.Image[4];

        [Header("Status & Audio Hooks")]
        [SerializeField] private TMPro.TextMeshProUGUI statusText;
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip doorUnlockClip;
        [SerializeField] private AudioClip mimicDistortionClip;

        [Header("Act 3 Mimic Distortion")]
        [SerializeField] private float mimicMoveSpeed = 420f;
        [SerializeField] private float mimicJitterAmplitude = 14f;

        private readonly bool[] doorsUnlocked = new bool[4];
        private int currentWaypointIndex;
        private int targetWaypointIndex;
        private int activeDoorIndex;
        private bool isMoving;
        private bool isMimicDistorted;
        private float mimicTimer;
        private Vector2 mimicBasePosition;

        public int CurrentWaypointIndex => currentWaypointIndex;
        public int ActiveDoorIndex => activeDoorIndex;
        public bool IsMoving => isMoving;
        public bool IsMimicDistorted => isMimicDistorted;

        private void Awake()
        {
            currentWaypointIndex = 0;
            targetWaypointIndex = 0;
            activeDoorIndex = 0;
            isMoving = false;
            isMimicDistorted = false;

            if (lyraBlip != null && waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
            {
                lyraBlip.anchoredPosition = waypoints[0].anchoredPosition;
            }

            if (doorButtons != null)
            {
                for (int i = 0; i < doorButtons.Length; i++)
                {
                    if (doorButtons[i] == null) continue;
                    int index = i;
                    doorButtons[i].onClick.AddListener(() => HandleDoorClicked(index));
                }
            }

            RefreshDoorVisuals();
            UpdateStatusText("STATUS: TRACKING LYRA // DECK C", CyanLineColor);
        }

        private void Update()
        {
            if (lyraBlip == null) return;

            if (isMimicDistorted)
            {
                UpdateMimicDistortion();
                return;
            }

            UpdateIdleBlipPulse();

            if (isMoving)
            {
                UpdateBlipMovement();
            }
        }

        /// <summary>
        /// Triggers the Act 3 twist: stretches Lyra's blip into an erratic pulsing shape
        /// and moves it rapidly off the Vesper map toward Relay Post 9.
        /// </summary>
        public void TriggerMimicDistortion()
        {
            if (isMimicDistorted) return;

            isMimicDistorted = true;
            isMoving = false;
            mimicTimer = 0f;

            if (lyraBlip != null)
            {
                mimicBasePosition = lyraBlip.anchoredPosition;
            }

            RefreshDoorVisuals();
            UpdateStatusText("ANOMALY // APPROACHING RELAY POST 9", MimicAlertColor);

            if (uiAudioSource != null && mimicDistortionClip != null)
            {
                uiAudioSource.PlayOneShot(mimicDistortionClip);
            }
        }

        private void HandleDoorClicked(int doorIndex)
        {
            if (isMimicDistorted || isMoving) return;
            if (doorIndex != activeDoorIndex) return;
            if (doorIndex < 0 || doorIndex >= doorsUnlocked.Length) return;

            doorsUnlocked[doorIndex] = true;
            activeDoorIndex++;

            if (uiAudioSource != null && doorUnlockClip != null)
            {
                uiAudioSource.PlayOneShot(doorUnlockClip);
            }

            int nextWaypoint = doorIndex + 1;
            if (waypoints != null && nextWaypoint < waypoints.Length && waypoints[nextWaypoint] != null)
            {
                targetWaypointIndex = nextWaypoint;
                isMoving = true;
                UpdateStatusText($"BULKHEAD {doorIndex + 1} UNLOCKED // TRANSIT IN PROGRESS", CyanLineColor);
            }

            RefreshDoorVisuals();
        }

        private void UpdateBlipMovement()
        {
            if (waypoints == null || targetWaypointIndex >= waypoints.Length || waypoints[targetWaypointIndex] == null)
            {
                isMoving = false;
                return;
            }

            Vector2 destination = waypoints[targetWaypointIndex].anchoredPosition;
            Vector2 nextPos = Vector2.MoveTowards(
                lyraBlip.anchoredPosition,
                destination,
                blipMoveSpeed * Time.deltaTime
            );
            lyraBlip.anchoredPosition = nextPos;

            if (Vector2.Distance(nextPos, destination) <= 0.5f)
            {
                lyraBlip.anchoredPosition = destination;
                currentWaypointIndex = targetWaypointIndex;
                isMoving = false;

                string sectorName = GetSectorName(currentWaypointIndex);
                UpdateStatusText($"STATUS: LYRA AT {sectorName}", CyanLineColor);

                OnWaypointReached?.Invoke(currentWaypointIndex);
            }
        }

        private void UpdateIdleBlipPulse()
        {
            float pulse = 1f + 0.14f * Mathf.Sin(Time.time * 3.4f);
            if (lyraBlipCore != null)
            {
                lyraBlipCore.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (lyraBlipGlow != null)
            {
                float glowPhase = Mathf.Repeat(Time.time * 0.85f, 1f);
                float glowScale = Mathf.Lerp(1.0f, 2.4f, glowPhase);
                lyraBlipGlow.rectTransform.localScale = new Vector3(glowScale, glowScale, 1f);

                Color c = CyanLineColor;
                c.a = (1f - glowPhase) * 0.55f;
                lyraBlipGlow.color = c;
            }
        }

        private void UpdateMimicDistortion()
        {
            mimicTimer += Time.deltaTime;

            if (relayPost9Target != null)
            {
                mimicBasePosition = Vector2.MoveTowards(
                    mimicBasePosition,
                    relayPost9Target.anchoredPosition,
                    mimicMoveSpeed * Time.deltaTime
                );
            }

            float jitterX = (Mathf.PerlinNoise(mimicTimer * 18f, 1.3f) - 0.5f) * 2f * mimicJitterAmplitude;
            float jitterY = (Mathf.PerlinNoise(4.7f, mimicTimer * 21f) - 0.5f) * 2f * mimicJitterAmplitude;
            lyraBlip.anchoredPosition = mimicBasePosition + new Vector2(jitterX, jitterY);

            float stretchX = 1.8f + 1.4f * Mathf.Sin(mimicTimer * 23f) + 0.6f * Mathf.Cos(mimicTimer * 41f);
            float stretchY = 1.2f + 1.1f * Mathf.Cos(mimicTimer * 19f) - 0.5f * Mathf.Sin(mimicTimer * 37f);
            lyraBlip.localScale = new Vector3(Mathf.Max(0.35f, stretchX), Mathf.Max(0.3f, stretchY), 1f);
            lyraBlip.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(mimicTimer * 15f) * 32f);

            float flash = 0.5f + 0.5f * Mathf.Sin(mimicTimer * 28f);
            Color pulseColor = Color.Lerp(CyanLineColor, MimicAlertColor, flash);
            if (lyraBlipCore != null)
            {
                lyraBlipCore.color = pulseColor;
            }
            if (lyraBlipGlow != null)
            {
                lyraBlipGlow.rectTransform.localScale = new Vector3(2.2f + flash * 1.4f, 1.6f + (1f - flash) * 1.5f, 1f);
                Color glow = pulseColor;
                glow.a = 0.45f + flash * 0.4f;
                lyraBlipGlow.color = glow;
            }
        }

        private void RefreshDoorVisuals()
        {
            if (doorButtons == null) return;

            for (int i = 0; i < doorButtons.Length; i++)
            {
                bool unlocked = i < doorsUnlocked.Length && doorsUnlocked[i];
                bool isActive = !isMimicDistorted && !unlocked && i == activeDoorIndex;

                UnityEngine.UI.Button btn = doorButtons[i];
                if (btn != null)
                {
                    btn.interactable = !isMimicDistorted && !unlocked;

                    UnityEngine.UI.Image bg = btn.GetComponent<UnityEngine.UI.Image>();
                    if (bg != null)
                    {
                        bg.color = unlocked
                            ? (Color)DoorUnlockedBgColor
                            : isActive
                                ? (Color)DoorReadyBgColor
                                : (Color)DoorLockedBgColor;
                    }
                }

                if (doorButtonLabels != null && i < doorButtonLabels.Length && doorButtonLabels[i] != null)
                {
                    string stateSuffix = unlocked ? "UNLOCKED" : (isActive ? "READY" : "LOCKED");
                    doorButtonLabels[i].text = $"OVERRIDE DOOR {i + 1}\n<size=72%>[{stateSuffix}]</size>";
                    doorButtonLabels[i].color = unlocked
                        ? (Color)BgDarkColor
                        : isActive
                            ? (Color)CyanLineColor
                            : new Color(0.22f, 0.74f, 0.97f, 0.45f);
                }

                if (doorBlueprintGates != null && i < doorBlueprintGates.Length && doorBlueprintGates[i] != null)
                {
                    doorBlueprintGates[i].color = unlocked ? (Color)CyanLineColor : (Color)GateLockedColor;
                }
            }
        }

        private void UpdateStatusText(string message, Color color)
        {
            if (statusText != null)
            {
                statusText.text = message;
                statusText.color = color;
            }
        }

        private static string GetSectorName(int index)
        {
            return index switch
            {
                0 => "DECK C",
                1 => "CORRIDOR 1",
                2 => "ENGINE BAY",
                3 => "CORRIDOR 2",
                4 => "ESCAPE POD BAY",
                _ => $"SECTOR {index}"
            };
        }
    }
}
