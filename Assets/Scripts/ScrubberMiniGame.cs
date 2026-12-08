using System;
using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Manages the Act 2 O2 Scrubber crisis on the Right Wall Panel:
    /// drains O2 from 100% to 0% over 60 seconds, pulses an amber emergency light,
    /// and requires clicking the 3 wall switches in exact order (Switch 2 -> Switch 3 -> Switch 1).
    /// </summary>
    public class ScrubberMiniGame : MonoBehaviour
    {
        private static readonly int[] RequiredSequence = { 2, 3, 1 };
        private static readonly Color32 NormalCyanColor = new Color32(0x38, 0xBD, 0xF8, 0xFF);
        private static readonly Color32 CrisisAmberColor = new Color32(0xF5, 0x9E, 0x0B, 0xFF);
        private static readonly Color32 CriticalRedColor = new Color32(0xEF, 0x44, 0x44, 0xFF);

        public event Action OnScrubberRepaired;

        [Header("Oxygen Crisis Settings")]
        [SerializeField] private float crisisDurationSeconds = 60f;

        [Header("Emergency Lighting & Audio")]
        [SerializeField] private Light emergencyAmberLight;
        [SerializeField] private float maxEmergencyIntensity = 4.5f;
        [SerializeField] private float pulseSpeed = 5.5f;
        [SerializeField] private AudioSource alarmAudioSource;
        [SerializeField] private AudioClip alarmLoopClip;
        [SerializeField] private AudioClip switchClickClip;
        [SerializeField] private AudioClip repairedClip;

        [Header("Wall Panel Switches (1, 2, 3) & Readout")]
        [SerializeField] private ScrubberSwitchInteractable[] switches = new ScrubberSwitchInteractable[3];
        [SerializeField] private TMPro.TextMeshProUGUI oxygenPercentText;
        [SerializeField] private TMPro.TextMeshProUGUI scrubberStatusText;

        private float currentOxygen = 100f;
        private bool isCrisisActive;
        private int sequenceIndex;

        public float CurrentOxygen => currentOxygen;
        public bool IsCrisisActive => isCrisisActive;
        public int SequenceProgress => sequenceIndex;

        private void Awake()
        {
            currentOxygen = 100f;
            isCrisisActive = false;
            sequenceIndex = 0;

            if (emergencyAmberLight != null)
            {
                emergencyAmberLight.enabled = false;
                emergencyAmberLight.intensity = 0f;
            }

            ResetSwitches();
            RefreshDisplay();
        }

        private void Update()
        {
            if (!isCrisisActive) return;

            float drainRate = 100f / Mathf.Max(1f, crisisDurationSeconds);
            currentOxygen = Mathf.Max(0f, currentOxygen - drainRate * Time.deltaTime);

            if (emergencyAmberLight != null)
            {
                float pulse = 0.25f + 0.75f * (0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed));
                emergencyAmberLight.intensity = maxEmergencyIntensity * pulse;
            }

            RefreshDisplay();
        }

        /// <summary>
        /// Starts the oxygen failure crisis: drops O2 from 100% to 0% over 60 seconds,
        /// enables the pulsing amber emergency light, and awaits the 2 -> 3 -> 1 bypass sequence.
        /// </summary>
        public void StartOxygenCrisis()
        {
            currentOxygen = 100f;
            isCrisisActive = true;
            sequenceIndex = 0;
            ResetSwitches();

            if (emergencyAmberLight != null)
            {
                emergencyAmberLight.color = new Color(1f, 0.58f, 0.1f);
                emergencyAmberLight.enabled = true;
            }

            if (alarmAudioSource != null && alarmLoopClip != null)
            {
                alarmAudioSource.clip = alarmLoopClip;
                alarmAudioSource.loop = true;
                alarmAudioSource.Play();
            }

            RefreshDisplay();
        }

        /// <summary>
        /// Called by ScrubberSwitchInteractable when the player clicks switch 1, 2, or 3.
        /// </summary>
        public void HandleSwitchPressed(int switchNumber)
        {
            if (alarmAudioSource != null && switchClickClip != null)
            {
                alarmAudioSource.PlayOneShot(switchClickClip);
            }

            if (!isCrisisActive) return;

            if (sequenceIndex < RequiredSequence.Length && switchNumber == RequiredSequence[sequenceIndex])
            {
                SetSwitchEngaged(switchNumber, true);
                sequenceIndex++;

                if (sequenceIndex >= RequiredSequence.Length)
                {
                    CompleteRepair();
                }
                else
                {
                    RefreshDisplay();
                }
            }
            else
            {
                // Wrong switch resets the bypass sequence
                sequenceIndex = 0;
                ResetSwitches();
                RefreshDisplay();
            }
        }

        private void CompleteRepair()
        {
            isCrisisActive = false;
            currentOxygen = 100f;

            if (emergencyAmberLight != null)
            {
                emergencyAmberLight.intensity = 0f;
                emergencyAmberLight.enabled = false;
            }

            if (alarmAudioSource != null)
            {
                alarmAudioSource.Stop();
                if (repairedClip != null)
                {
                    alarmAudioSource.PlayOneShot(repairedClip);
                }
            }

            RefreshDisplay();
            OnScrubberRepaired?.Invoke();
        }

        private void SetSwitchEngaged(int switchNumber, bool engaged)
        {
            int idx = switchNumber - 1;
            if (switches != null && idx >= 0 && idx < switches.Length && switches[idx] != null)
            {
                switches[idx].SetEngaged(engaged);
            }
        }

        private void ResetSwitches()
        {
            if (switches == null) return;
            for (int i = 0; i < switches.Length; i++)
            {
                if (switches[i] != null)
                {
                    switches[i].SetEngaged(false);
                }
            }
        }

        private void RefreshDisplay()
        {
            if (oxygenPercentText != null)
            {
                oxygenPercentText.text = $"O2: {Mathf.CeilToInt(currentOxygen)}%";
                oxygenPercentText.color = !isCrisisActive
                    ? (Color)NormalCyanColor
                    : currentOxygen <= 25f
                        ? (Color)CriticalRedColor
                        : (Color)CrisisAmberColor;
            }

            if (scrubberStatusText != null)
            {
                scrubberStatusText.text = isCrisisActive
                    ? $"BYPASS ALARM ({sequenceIndex}/3)\nORDER: 2 -> 3 -> 1"
                    : "SCRUBBER NOMINAL";
                scrubberStatusText.color = isCrisisActive ? (Color)CrisisAmberColor : (Color)NormalCyanColor;
            }
        }
    }
}
