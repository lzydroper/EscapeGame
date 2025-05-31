using UnityEngine;
using UnityEngine.UI;
using System.Collections;
namespace PauseMenu
{
    /*
     * 使用image淡入淡出，颜色为默认为黑色，适合用于全屏变黑或透明(只影响image不影响canvas中其他组件）
     */
    public class ImageFadeController : MonoBehaviour
    {
        public static ImageFadeController Instance { get; private set; }

        [Header("Fade Settings")]
        [SerializeField] private Image fadeImage;
        private Coroutine currentFadeRoutine;
        private float fadeDuration = 1.0f; // 默认1秒

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                //DontDestroyOnLoad(gameObject);

                // 确保淡入淡出Image初始状态正确
                if (fadeImage != null)
                {
                    fadeImage.gameObject.SetActive(true);
                    fadeImage.color = new Color(0, 0, 0, 0); // 初始完全透明
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 设置淡入淡出时间
        /// </summary>
        public void SetFadeDuration(float duration)
        {
            fadeDuration = Mathf.Max(0.1f, duration); // 最小0.1秒
        }

        /// <summary>
        /// 淡入效果（屏幕变黑）
        /// </summary>
        public void FadeIn()
        {
            StartFade(0f, 1f);
        }

        /// <summary>
        /// 淡出效果（屏幕变亮）
        /// </summary>
        public void FadeOut()
        {
            StartFade(1f, 0f);
        }

        private void StartFade(float startAlpha, float endAlpha)
        {
            if (fadeImage == null)
            {
                Debug.LogError("Fade Image未分配！");
                return;
            }

            // 停止正在进行的淡入淡出
            if (currentFadeRoutine != null)
            {
                StopCoroutine(currentFadeRoutine);
            }

            fadeImage.gameObject.SetActive(true);
            currentFadeRoutine = StartCoroutine(FadeRoutine(startAlpha, endAlpha));
        }

        private IEnumerator FadeRoutine(float startAlpha, float endAlpha)
        {
            Color color = fadeImage.color;
            color.a = startAlpha;
            fadeImage.color = color;

            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                color.a = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);
                fadeImage.color = color;
                yield return null;
            }

            // 确保最终值准确
            color.a = endAlpha;
            fadeImage.color = color;

            // 淡出完成后禁用（可选）
            if (endAlpha <= 0.01f)
            {
                fadeImage.gameObject.SetActive(false);
            }

            currentFadeRoutine = null;
        }
    }
}