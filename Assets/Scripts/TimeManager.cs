using System;
using UnityEngine;
using System.Collections;
using TMPro;

public enum TimePeriod { Day, Night } // 时间段枚举：白日，夜晚
public class TimeManager : MonoBehaviour
{
    #region Singleton 单例
    public static TimeManager I;
    private void Awake()
    {
        I = this;
    }
    #endregion

    [Header("时间设置")]
    [Tooltip("一整天（白天+黑夜）的总时长（真实时间分钟数）。")]
    public float minutesPerFullDay = 10f;
    [Tooltip("在一个时间段结束前多少秒触发 OnPeriodEndingSoon 事件。")]
    public float periodEndWarningThreshold = 9f; // 例如，结束前30秒
    [Tooltip("时间惩罚到第二天的前多少秒。")]
    public float secondsBeforeNextDay = 10f;

    [Header("UI通知")]
    public GameObject Notification;
    public float showDuration = 2f;
    public TMP_Text notificationText;
    public CanvasGroup canvasGroup;
    public RectTransform panelRect;

    // 在代码中订阅时间就好了
    public event Action OnPeriodEndingSoon; // 时间段即将结束事件
    public event Action<int, TimePeriod> OnNewPeriodStarted; // 新时间段开始事件

    public int day = 0; // 当前天数
    public TimePeriod timePeriod = TimePeriod.Day; // 当前时间段
    public float secondsInPeriod = 0f; // 当前时间段已过的真实秒数
    public float secondsPerPeriod; // 每个时间段的秒数
    public bool triggerInPeriod = false; // 本时间段内是否已触发警告
    private Coroutine notificationCoroutine; // 用于管理通知显示的协程
    
    void Start()
    {
        // if (notificationText == null)
        // {
        //     Debug.LogError("TimeManager: 通知文本 (TextMeshProUGUI) 未指定！");
        // }
        CalculateSecondsPerPeriod(); // 计算每个时间段的秒数
        StartNewPeriod(); // 开始第一个时间段
    }

    void Update()
    {
        if (minutesPerFullDay <= 0) return; // 防止除以零或负时间

        secondsInPeriod += Time.deltaTime; // 累加真实时间

        // 检查时间段结束警告
        if (!triggerInPeriod &&
            secondsInPeriod >= (secondsPerPeriod - periodEndWarningThreshold))
        {
            OnPeriodEndingSoon?.Invoke();   // 触发C# event
            triggerInPeriod = true;
            // Debug.Log("时间段即将结束！");

            ShowNotification(timePeriod == TimePeriod.Day ? "夜晚即将到来" : $"第{day + 1}天即将到来");
        }

        // 检查时间段结束
        if (secondsInPeriod >= secondsPerPeriod)
        {
            AdvancePeriod(); // 进入下一个时间段
        }
    }

    void CalculateSecondsPerPeriod()
    {
        secondsPerPeriod = (minutesPerFullDay * 60f) / 2f; // 除以2，因为一天分为白天和黑夜两个时间段
    }

    void AdvancePeriod()
    {
        secondsInPeriod = 0f; // 为新时间段重置计时器

        if (timePeriod == TimePeriod.Day)
        {
            timePeriod = TimePeriod.Night; // 从白天切换到夜晚
        }
        else // 当前是夜晚
        {
            timePeriod = TimePeriod.Day; // 从夜晚切换到白天
            day++; // 天数增加
        }
        StartNewPeriod(); // 开始新的时间段流程
    }

    void StartNewPeriod()
    {
        triggerInPeriod = false; // 为新时间段重置警告标记
        // Debug.Log($"开始: {GetFormattedTime()}");

        ShowNotification(GetFormattedTime()); // 显示时间段通知

        OnNewPeriodStarted?.Invoke(day, timePeriod);   // 触发C# event
    }

    void ShowNotification(string message)
    {
        if (Res.I.timeUnlock)
        {
            if (notificationCoroutine != null) // 如果已有通知在显示，先停止它
            {
                StopCoroutine(notificationCoroutine);
            }
            notificationCoroutine = StartCoroutine(ShowNotificationCoroutine(message)); // 启动新的通知协程
        }
    }

    IEnumerator ShowNotificationCoroutine(string message)
    {
        notificationText.SetText(message);
        Notification.SetActive(true);
        
        yield return StartCoroutine(PlayPopupAnimation());
        float time = 0f;
        while (time < showDuration)
        {
            time += Time.unscaledDeltaTime;
            yield return null;
        }
        // yield return new WaitForSeconds(showDuration);
        yield return StartCoroutine(PlayFadeOutAnimation());
        
        Notification.SetActive(false);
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
        canvasGroup.alpha = 1f;

        while (time < duration)
        {
            float t = time / duration;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            time += Time.unscaledDeltaTime;
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }

    /// <summary>
    /// 时间惩罚：将时间跳转到当前日的结束（即当前日夜晚时间段的末尾）。
    /// </summary>
    public void SkipToEndOfDay()
    {
        Debug.Log("应用时间惩罚。跳转到本日结束。");
        timePeriod = TimePeriod.Night; // 确保我们在当前日的夜晚时间段
        secondsInPeriod = secondsPerPeriod - secondsBeforeNextDay; // 将时间设置到夜晚即将结束的时刻
        // triggerInPeriod = true; // 假设警告已经触发过了

        // 下一个Update周期会自动触发AdvancePeriod()并开始新的一天。
        // 这里不需要直接调用StartNewPeriod()，因为Update会自然处理。
        // 如果需要，可以立即更新UI，但让Update处理可以保证一致性。
    }
    
    /// <summary>
    /// 跳到第二天
    /// </summary>
    public void SkipToNextDay()
    {
        // Debug.Log("时间调到第二天");
        timePeriod = TimePeriod.Night; // 确保我们在当前日的夜晚时间段
        secondsInPeriod = secondsPerPeriod - 0.25f; // 保证差不多可以触发来到第二天的通知
        triggerInPeriod = true; // 假设警告已经触发过了
    }
    
    /// <summary>
    /// 跳到k天后的指定时间段（前面一点）
    /// </summary>
    public void SkipDay(TimePeriod period, int k = 0)
    {
        int judge = day + k;        // 防止跳到不合法时间
        if (judge < 0 || judge > 7) return;
        // 跳到k-1天后的晚上的前面一点
        if (period == TimePeriod.Day)
        {
            day += k - 1;
            SkipToNextDay();
        }
        // 跳到k天后的白天快到晚上
        else
        {
            day += k;
            timePeriod = TimePeriod.Day; // 确保我们在当前日的夜晚时间段
            secondsInPeriod = secondsPerPeriod - 0.25f; // 保证差不多可以触发来到第二天的通知
            triggerInPeriod = true; // 假设警告已经触发过了
        }
    }
    
    [ContextMenu("跳跃至下一时段")]
    public void SkipToNextPeriod()
    {
        AdvancePeriod();
    }

    /// <summary>
    /// 获取详细的当前时间信息。
    /// </summary>
    /// <returns>一个元组: (当前天数, 当前时间段, 当前时间段进度 (0-1))。</returns>
    public (int day, TimePeriod period, float progress) GetDetailedTime()
    {
        float progress = 0f;
        if (secondsPerPeriod > 0)
        {
            progress = Mathf.Clamp01(secondsInPeriod / secondsPerPeriod); // 计算进度并限制在0-1之间
        }
        return (day, timePeriod, progress);
    }

    /// <summary>
    /// 获取格式化为 "第X日 昼/夜" 的当前时间。
    /// </summary>
    /// <returns>格式化的时间字符串。</returns>
    public string GetFormattedTime()
    {
        string periodString = timePeriod == TimePeriod.Day ? "昼" : "夜"; // 根据时间段选择文字
        return $"第{day}日 {periodString}";
    }

    // 如果在运行时更改了 minutesPerFullDay，则调用此方法
    public void UpdateTimeSettings()
    {
        CalculateSecondsPerPeriod(); // 重新计算每个时间段的秒数
        // 如果需要，可以调整 _currentTimeInPeriodRealSeconds，或者重置
        // 为简单起见，此示例假设它从当前进度百分比继续
        float currentProgress = secondsPerPeriod > 0 ? secondsInPeriod / secondsPerPeriod : 0;
        // 根据新的总时长和当前进度，重新计算当前时间段已过的秒数
        secondsInPeriod = currentProgress * (minutesPerFullDay * 60f / 2f) ;
        CalculateSecondsPerPeriod(); // 再次调用以确保 _secondsPerPeriod 使用的是最新的 minutesPerFullDay
    }
}