using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Serialization;

/*
 * 提示系统，ai写的
 */
public class HintManager : MonoBehaviour
{
    private struct HintData
    {
        public readonly HintType type;
        public readonly string title;
        public readonly string content;
        public readonly bool isRemain;
        public readonly Sprite sprite;

        public HintData(HintType type, string title, string content, bool isRemain, Sprite sprite = null)
        {
            this.type = type;
            this.title = title;
            this.content = content;
            this.isRemain = isRemain;
            this.sprite = sprite;
        }
    }
    
    public static HintManager I;
    void Awake()
    {
        I = this;
    }

    [FormerlySerializedAs("HintPanel")] [Header("UI Components")] 
    public GameObject Hint;
    public Image iconImage;
    public TMP_Text titleText;
    public TMP_Text contentText;
    public CanvasGroup canvasGroup;
    public RectTransform panelRect;

    [Header("Settings")]
    public float showDuration = 2f;
    public Sprite infoIcon, warningIcon, errorIcon;

    private readonly Queue<HintData> hintQueue = new();
    private bool isShowing;
    private bool isRemaining;

    public enum HintType { Info, Warning, Error }
    
    public void ShowHint(string content, bool isRemain = false, Sprite sprite = null)
    {
        ShowHint(HintType.Info, "提示", content, isRemain, sprite);
    }
    
    public void ShowHint(HintType type, string title, string content, bool isRemain = false, Sprite sprite = null)
    {
        hintQueue.Enqueue(new HintData(type, title, content, isRemain, sprite));
        TryShowNext();
    }

    // 停止持续显示的提示
    public void StopRemain()
    {
        if (isRemaining)
            isRemaining = false;
    }
    
    // 立即隐藏
    public void HideInstant()
    {
        canvasGroup.alpha = 0;
        Hint.SetActive(false);
    }
    
    private void TryShowNext()
    {
        if (isShowing || hintQueue.Count == 0) return;

        HintData data = hintQueue.Dequeue();
        StartCoroutine(ShowHintRoutine(data));
    }

    private IEnumerator ShowHintRoutine(HintData data)
    {
        isShowing = true;
        isRemaining = data.isRemain;

        // 设置 UI
        iconImage.sprite = data.sprite == null ? GetIconForType(data.type) : data.sprite;
        titleText.text = data.title;
        contentText.text = "   " + data.content;

        // 播放入场音效（此处留空）
        // AudioManager.Play("HintIn");

        Hint.SetActive(true);
        yield return null;      // 因为contentSizeFitter，需要等一帧再显示
        yield return StartCoroutine(PlayPopupAnimation());
        // 持续显示
        if (isRemaining)
        {
            while (isRemaining)
                yield return null;
        }
        else
        {
            float time = 0f;
            while (time < showDuration)
            {
                time += Time.unscaledDeltaTime;
                yield return null;
            }
        }
        yield return StartCoroutine(PlayFadeOutAnimation());

        Hint.SetActive(false);
        isShowing = false;

        // 显示下一个提示
        TryShowNext();
    }

    private Sprite GetIconForType(HintType type)
    {
        return type switch
        {
            HintType.Info => infoIcon,
            HintType.Warning => warningIcon,
            HintType.Error => errorIcon,
            _ => infoIcon,
        };
    }

    // 弹出动画（缩放 + 渐入）
    private IEnumerator PlayPopupAnimation()
    {
        float duration = 0.25f;
        float time = 0f;
        canvasGroup.alpha = 0f;
        panelRect.localScale = Vector3.zero;

        while (time < duration)
        {
            float t = time / duration;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            panelRect.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
            time += Time.unscaledDeltaTime;
            yield return null;
        }

        canvasGroup.alpha = 1f;
        panelRect.localScale = Vector3.one;
    }

    // 淡出动画
    private IEnumerator PlayFadeOutAnimation()
    {
        float duration = 0.25f;
        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            time += Time.unscaledDeltaTime;
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }

    // public void TestHint()
    // {
    //     ShowHint(HintType.Info, "悬赏", "<color=red><b>消灭</b></color>初代奥特曼");
    // }
    //
    // void Start()
    // {
    //     TestHint();
    // }
}
