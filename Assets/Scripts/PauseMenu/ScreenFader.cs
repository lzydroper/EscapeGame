using System.Collections;
using UnityEngine;
/*
 * ai写的淡入淡出效果
 */
namespace PauseMenu
{
    public class ScreenFader : MonoBehaviour
    {
        #region Singleton 单例
        public static ScreenFader I;
        private void Awake()
        {
            I = this;
        }
        #endregion

        [SerializeField] private CanvasGroup canvasGroup; // 或直接用 Image image;
        public const float fadeOutTime = 1f;
        public const float fadeInTime = 1f;

        public IEnumerator FadeOut(float duration = fadeOutTime)
        {
            // Debug.Log("淡出");
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / duration);
                yield return null;
            }
            canvasGroup.alpha = 1f;
        }

        public IEnumerator FadeIn(float duration = fadeInTime)
        {
            // Debug.Log("淡入");
            float time = 0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, time / duration);
                yield return null;
            }
            canvasGroup.alpha = 0f;
        }
    }
}