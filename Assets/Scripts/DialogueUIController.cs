using System;
using System.Collections;
using UnityEngine;

namespace Frequency4
{
    /// <summary>
    /// Controls the Screen-Space subtitle bar and 2-button dialogue choice panel
    /// (e.g., the Act 3 collarbone scar test).
    /// </summary>
    public class DialogueUIController : MonoBehaviour
    {
        public event Action<int> OnChoiceSelected;

        [Header("Subtitle UI")]
        [SerializeField] private GameObject subtitlePanel;
        [SerializeField] private TMPro.TextMeshProUGUI subtitleText;

        [Header("Choice UI")]
        [SerializeField] private GameObject choicePanel;
        [SerializeField] private UnityEngine.UI.Button choiceButtonA;
        [SerializeField] private UnityEngine.UI.Button choiceButtonB;
        [SerializeField] private TMPro.TextMeshProUGUI choiceLabelA;
        [SerializeField] private TMPro.TextMeshProUGUI choiceLabelB;

        [Header("Audio")]
        [SerializeField] private AudioSource voiceAudioSource;

        private Coroutine activeLineCoroutine;
        private Action<int> activeChoiceCallback;

        public bool IsChoiceVisible => choicePanel != null && choicePanel.activeSelf;

        private void Awake()
        {
            if (subtitlePanel != null) subtitlePanel.SetActive(false);
            if (choicePanel != null) choicePanel.SetActive(false);

            if (choiceButtonA != null)
            {
                choiceButtonA.onClick.AddListener(() => HandleChoiceClicked(0));
            }
            if (choiceButtonB != null)
            {
                choiceButtonB.onClick.AddListener(() => HandleChoiceClicked(1));
            }
        }

        /// <summary>
        /// Plays a voice line and displays its subtitle for the clip's duration,
        /// or for fallbackDuration seconds if clip is null.
        /// </summary>
        public void PlayLine(AudioClip clip, string subtitle, float fallbackDuration)
        {
            if (activeLineCoroutine != null)
            {
                StopCoroutine(activeLineCoroutine);
            }
            activeLineCoroutine = StartCoroutine(PlayLineRoutine(clip, subtitle, fallbackDuration));
        }

        /// <summary>
        /// Displays the 2-button dialogue choice panel and invokes callback / OnChoiceSelected(index)
        /// with 0 for option A or 1 for option B.
        /// </summary>
        public void ShowChoices(string optionA, string optionB, Action<int> onChoiceSelected = null)
        {
            activeChoiceCallback = onChoiceSelected;

            if (choiceLabelA != null) choiceLabelA.text = optionA;
            if (choiceLabelB != null) choiceLabelB.text = optionB;
            if (choicePanel != null) choicePanel.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void HideChoices()
        {
            if (choicePanel != null) choicePanel.SetActive(false);
            activeChoiceCallback = null;
        }

        private IEnumerator PlayLineRoutine(AudioClip clip, string subtitle, float fallbackDuration)
        {
            if (subtitleText != null) subtitleText.text = subtitle ?? string.Empty;
            if (subtitlePanel != null) subtitlePanel.SetActive(!string.IsNullOrEmpty(subtitle));

            if (voiceAudioSource != null)
            {
                voiceAudioSource.Stop();
            }

            float waitDuration = Mathf.Max(0.1f, fallbackDuration);
            if (clip != null)
            {
                waitDuration = Mathf.Max(0.1f, clip.length);
                if (voiceAudioSource != null)
                {
                    voiceAudioSource.clip = clip;
                    voiceAudioSource.Play();
                }
            }

            yield return new WaitForSeconds(waitDuration);

            if (subtitlePanel != null) subtitlePanel.SetActive(false);
            activeLineCoroutine = null;
        }

        private void HandleChoiceClicked(int choiceIndex)
        {
            Action<int> callback = activeChoiceCallback;
            HideChoices();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            callback?.Invoke(choiceIndex);
            OnChoiceSelected?.Invoke(choiceIndex);
        }
    }
}
