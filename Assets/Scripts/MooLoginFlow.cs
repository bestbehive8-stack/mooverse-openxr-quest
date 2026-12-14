using System.Collections;
using UnityEngine;
using TMPro;

namespace MooVERSE
{
    /// <summary>
    /// Demo-only login → splash → Rec Center flow.
    /// Any non-empty username + password is accepted. Does not call any real service.
    /// </summary>
    public class MooLoginFlow : MonoBehaviour
    {
        [Header("Roots")]
        public GameObject loginRoot;
        public GameObject splashRoot;
        public GameObject recCenterRoot;

        [Header("Login UI")]
        public TMP_InputField usernameField;
        public TMP_InputField passwordField;
        public TextMeshProUGUI errorLabel;

        [Header("Fades")]
        public CanvasGroup loginGroup;
        public CanvasGroup splashGroup;

        [Header("Timing")]
        public float fadeOutLogin = 0.5f;
        public float fadeInSplash = 0.35f;
        public float splashHold = 1.5f;
        public float fadeOutSplash = 0.4f;

        bool _isTransitioning;

        public void Join()
        {
            if (_isTransitioning)
                return;

            if (usernameField == null || passwordField == null ||
                string.IsNullOrWhiteSpace(usernameField.text) ||
                string.IsNullOrWhiteSpace(passwordField.text))
            {
                if (errorLabel) errorLabel.text = "ENTER A DEMO USERNAME AND PASSWORD";
                return;
            }

            if (errorLabel) errorLabel.text = string.Empty;
            StopAllCoroutines();
            StartCoroutine(Flow());
        }

        IEnumerator Flow()
        {
            _isTransitioning = true;
            yield return Fade(loginGroup, 1f, 0f, fadeOutLogin);
            if (loginRoot) loginRoot.SetActive(false);

            if (splashRoot) splashRoot.SetActive(true);
            yield return Fade(splashGroup, 0f, 1f, fadeInSplash);
            yield return new WaitForSeconds(splashHold);
            yield return Fade(splashGroup, 1f, 0f, fadeOutSplash);
            if (splashRoot) splashRoot.SetActive(false);

            if (recCenterRoot) recCenterRoot.SetActive(true);
            _isTransitioning = false;
        }

        static IEnumerator Fade(CanvasGroup g, float from, float to, float duration)
        {
            if (!g)
                yield break;

            g.alpha = from;
            g.blocksRaycasts = from > 0.5f;
            duration = Mathf.Max(0f, duration);
            if (duration <= 0.001f)
            {
                g.alpha = to;
                g.blocksRaycasts = to > 0.5f;
                yield break;
            }

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                g.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            g.alpha = to;
            g.blocksRaycasts = to > 0.5f;
        }
    }
}
