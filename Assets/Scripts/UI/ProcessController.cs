using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;
using Dialog;
using UnityEngine.SceneManagement;

/*
 * 此脚本用于控制开场界面背景视频的播放、结束以及对话的触发与结束逻辑
 */
public class ProcessController : MonoBehaviour
{
    [SerializeField] private RawImage videoImage;
    [SerializeField] private CanvasGroup dialogCanvasGroup;
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private Dialogue testDialogue;
    [SerializeField] private Image fadeImage;
    private VideoPlayer videoPlayer;
    public Button skip;//跳过按钮；

    void Start()
    {
        videoPlayer = videoImage.GetComponent<VideoPlayer>();
        videoImage.color = new Color(1f, 1f, 1f, 0f);

        // 初始化对话所在Canvas为完全透明
        if (dialogCanvasGroup != null)
        {
            dialogCanvasGroup.alpha = 0;
            dialogCanvasGroup.interactable = false;
            dialogCanvasGroup.blocksRaycasts = false;
        }

        videoPlayer.isLooping = false;
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.Prepare();//准备视频播放
        //订阅对话框播放结束事件
        DialogueManager.OnDialogueFinished += OnEnd;
        skip.onClick.AddListener(OnEnd);
    }
   
    private void OnEnd()
    {
        skip.gameObject.SetActive(false);
        StartCoroutine(FadeOut()); 
    }
    IEnumerator FadeOut()
    {   
        // 确保初始状态：完全透明
        fadeImage.color = new Color(0f, 0f, 0f, 0f);
        fadeImage.gameObject.SetActive(true); // 激活Image

        float currentTime = 0f;
        Color startColor = fadeImage.color;
        Color endColor = Color.black; // 目标：完全不透明的黑色

        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            fadeImage.color = Color.Lerp(startColor, endColor, currentTime / fadeDuration);
            yield return null;
        }

        fadeImage.color = endColor; // 确保最终完全变黑
        LoadScenne();
    }
    private void LoadScenne()
    {
        SceneManager.LoadScene("Office");//跳转到办公室场景
    }

    public void PlayVideo()//在动画事件中被触发时开始播放
    {
        videoImage.color = new Color(1f, 1f, 1f, 1f);
        videoPlayer.Play();
        Debug.Log("开始播放视频");
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        // 先淡出视频
        StartCoroutine(FadeInCanvas());
    }

   
    private IEnumerator FadeInCanvas()
    {
        DialogueManager.I.SetDialogue(testDialogue);//触发对话
        // 淡入目标Canvas
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            dialogCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        dialogCanvasGroup.alpha = 1;
        dialogCanvasGroup.interactable = true;    // 启用交互
        dialogCanvasGroup.blocksRaycasts = true;  // 启用射线检测
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoEnd;
        }

        DialogueManager.OnDialogueFinished -= OnEnd;  // 防止意外
        skip.onClick.RemoveListener(OnEnd);
    }
}