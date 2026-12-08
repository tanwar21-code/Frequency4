using System;
using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Controls the Right Console Black-Box Terminal World-Space UI in RelayPost9_Main.
    /// Starts locked; when unlocked, clicking "DECRYPT LOGS" reveals Vesper crew biometrics
    /// showing all crew (including Lyra) flatlined 6 years ago and fires OnBlackBoxDecrypted.
    /// </summary>
    public class BlackBoxTerminalController : MonoBehaviour
    {
        private static readonly Color32 AmberAccent = new Color32(0xF5, 0x9E, 0x0B, 0xFF);
        private static readonly Color32 AlertRed = new Color32(0xF4, 0x3F, 0x5E, 0xFF);
        private static readonly Color32 LockedText = new Color32(0x94, 0xA3, 0xB8, 0xFF);
        private static readonly Color32 DarkBg = new Color32(0x0B, 0x0C, 0x10, 0xFF);

        public event Action OnBlackBoxDecrypted;

        [Header("UI References")]
        [SerializeField] private UnityEngine.UI.Button decryptButton;
        [SerializeField] private TMPro.TextMeshProUGUI decryptButtonLabel;
        [SerializeField] private TMPro.TextMeshProUGUI headerStatusText;
        [SerializeField] private TMPro.TextMeshProUGUI telemetryBodyText;

        [Header("Audio Hook")]
        [SerializeField] private AudioSource terminalAudioSource;
        [SerializeField] private AudioClip decryptClip;

        private bool isUnlocked;
        private bool isDecrypted;

        public bool IsUnlocked => isUnlocked;
        public bool IsDecrypted => isDecrypted;

        private void Awake()
        {
            isUnlocked = false;
            isDecrypted = false;

            if (decryptButton != null)
            {
                decryptButton.onClick.AddListener(HandleDecryptClicked);
            }

            RefreshUI();
        }

        /// <summary>
        /// Unlocks the Black-Box Terminal so the player can click "DECRYPT LOGS".
        /// </summary>
        public void UnlockTerminal()
        {
            if (isUnlocked) return;
            isUnlocked = true;
            RefreshUI();
        }

        private void HandleDecryptClicked()
        {
            if (!isUnlocked || isDecrypted) return;

            isDecrypted = true;

            if (terminalAudioSource != null && decryptClip != null)
            {
                terminalAudioSource.PlayOneShot(decryptClip);
            }

            RefreshUI();
            OnBlackBoxDecrypted?.Invoke();
        }

        private void RefreshUI()
        {
            if (decryptButton != null)
            {
                decryptButton.interactable = isUnlocked && !isDecrypted;

                UnityEngine.UI.Image btnBg = decryptButton.GetComponent<UnityEngine.UI.Image>();
                if (btnBg != null)
                {
                    btnBg.color = isDecrypted
                        ? (Color)new Color32(0x3F, 0x15, 0x1D, 0xFF)
                        : isUnlocked
                            ? (Color)new Color32(0x38, 0x24, 0x09, 0xFF)
                            : (Color)new Color32(0x16, 0x19, 0x20, 0xFF);
                }
            }

            if (decryptButtonLabel != null)
            {
                decryptButtonLabel.text = isDecrypted ? "LOGS DECRYPTED" : "DECRYPT LOGS";
                decryptButtonLabel.color = isDecrypted
                    ? (Color)AlertRed
                    : isUnlocked
                        ? (Color)AmberAccent
                        : (Color)LockedText;
            }

            if (headerStatusText != null)
            {
                headerStatusText.text = isDecrypted
                    ? "BLACK-BOX // DECRYPTED"
                    : isUnlocked
                        ? "BLACK-BOX // READY"
                        : "BLACK-BOX // LOCKED";
                headerStatusText.color = isDecrypted
                    ? (Color)AlertRed
                    : isUnlocked
                        ? (Color)AmberAccent
                        : (Color)LockedText;
            }

            if (telemetryBodyText != null)
            {
                if (!isUnlocked)
                {
                    telemetryBodyText.text =
                        "[TERMINAL LOCKED]\n\n" +
                        "AWAITING RELAY AUTHORIZATION.\n" +
                        "VESPER TELEMETRY BUFFER ENCRYPTED.";
                    telemetryBodyText.color = LockedText;
                }
                else if (!isDecrypted)
                {
                    telemetryBodyText.text =
                        "[AUTHORIZATION ACCEPTED]\n\n" +
                        "VESPER BLACK-BOX RECOVERED.\n" +
                        "PRESS 'DECRYPT LOGS' TO INSPECT CREW BIOMETRICS.";
                    telemetryBodyText.color = AmberAccent;
                }
                else
                {
                    telemetryBodyText.text =
                        "USS VESPER - BIOMETRIC LOG [6 YEARS AGO]\n" +
                        "----------------------------------------\n" +
                        "CAPT. VANCE, M.   : FLATLINED (-6Y 04D)\n" +
                        "ENG.  OKAFOR, T.  : FLATLINED (-6Y 04D)\n" +
                        "SPEC. VANCE, LYRA : FLATLINED (-6Y 04D)\n" +
                        "ALL HANDS LOST. 0 SURVIVORS.";
                    telemetryBodyText.color = AlertRed;
                }
            }
        }
    }
}
