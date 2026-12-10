using TMPro;
using System;
using UnityEngine;
using System.Collections;
using JetBrains.Annotations;

#if HAS_LOCALIZATION
using Unity.Localization;
#endif

namespace CLogic.Dialogue.Extras
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TypeWriter : MonoBehaviour
    {
        public TextMeshProUGUI textDisplay;

        [TextArea] public string textToWrite;
        [TextArea] public string startText;

#if HAS_LOCALIZATION
        [Header("Localization")]
        [SerializeField] private bool useLocalization;
        [SerializeField] private LocalizedString localizedTextToWrite;
        [SerializeField] private LocalizedString localizedStartText;
#endif

        [Header("Settings")]
        public float speedWordsPerMin = 120f;
        public bool autoStart = true;
        public bool delayEmptySpace = true;

        private string currentTargetText;

        private Coroutine writingCoroutine;
        private Action currentFinishCallback;

        public event Action OnWritingFinished;

        public bool IsWriting { get; private set; } = false;

        private void Start()
        {
            if (autoStart)
                StartWriting();
        }

        private void Reset() => textDisplay = GetComponent<TextMeshProUGUI>();

        #region QOL Access
        public void StopWriting() => StopWriting(false, false);
        public void SkipAnimation() => StopWriting(true, true);

        /// <summary>
        /// Starts the type writter animation with the values defined in the inspector, including localization.
        /// </summary>
        public void StartWriting()
        {
#if HAS_LOCALIZATION
            if (useLocalization)
            {
                StartWritingLocalized();
            }
            else
            {
                StartWriting(textToWrite, startText);
            }
#else
            StartWriting(textToWrite, startText);
#endif
        }

        public void StartWriting(string text, string startText = "", Action finishCallback = null) => StartWriting(text, speedWordsPerMin, finishCallback, startText, delayEmptySpace);
        public void StartWriting(string text, float wordsPerMin, Action finishCallback) => StartWriting(text, wordsPerMin, finishCallback, null, true);
        #endregion

        public void StartWriting(string text, float wordsPerMin, Action finishCallback, [CanBeNull] string startText, bool delayEmptySpace)
        {
            if (writingCoroutine != null)
                StopCoroutine(writingCoroutine);

            currentFinishCallback = finishCallback;
            currentTargetText = text;
            writingCoroutine = StartCoroutine(WriterCoroutine(text, wordsPerMin, finishCallback, startText, delayEmptySpace));
        }

        public void StopWriting(bool finishText, bool invokeCallbacks)
        {
            if (finishText)
                textDisplay.text = currentTargetText;

            if (invokeCallbacks)
            {
                currentFinishCallback?.Invoke();
                OnWritingFinished?.Invoke();
            }

            if (writingCoroutine != null)
                StopCoroutine(writingCoroutine);

            IsWriting = false;
        }

#if HAS_LOCALIZATION
        private async void StartWritingLocalized()
        {
            string text = textToWrite;
            string start = startText;

            if (!localizedTextToWrite.IsEmpty)
            {
                string localized = await localizedTextToWrite.GetLocalizedStringAsync();

                if (!string.IsNullOrEmpty(localized))
                    text = localized;
            }

            if (!localizedStartText.IsEmpty)
            {
                string localized = await localizedStartText.GetLocalizedStringAsync();

                if (!string.IsNullOrEmpty(localized))
                    start = localized;
            }

            StartWriting(text, start);
        }
#endif

        private IEnumerator WriterCoroutine(string text, float wordsPerMinute, Action finishCallback = null, [CanBeNull] string startText = null, bool delayEmptySpace = true)
        {
            IsWriting = true;

            string currentText = startText ?? string.Empty;
            float secondsPerCharacter = 60 / (wordsPerMinute * 5);
            bool isWritingTag = false;

            foreach (char character in text)
            {
                // ReSharper disable once ReplaceWithSingleAssignment.True
                bool shouldDelayCharacter = true;

                if (character == '<' && !delayEmptySpace)
                    shouldDelayCharacter = false;

                if (character == '<')
                {
                    isWritingTag = true;
                }
                else if (isWritingTag && character == '>')
                {
                    isWritingTag = false;
                }

                currentText += character;
                textDisplay.text = currentText;

                if (shouldDelayCharacter && !isWritingTag)
                    yield return new WaitForSeconds(secondsPerCharacter);
            }

            finishCallback?.Invoke();
            OnWritingFinished?.Invoke();
            IsWriting = false;
        }
    }
}
