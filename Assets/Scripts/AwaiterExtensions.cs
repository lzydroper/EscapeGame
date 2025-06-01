using System;
using System.Threading;
using System.Threading.Tasks;
using Dialog;
using Interactable;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Unity 异步等待工具类，适用于 async/await 风格的流程控制。
/// 可用于：等待时间、等待事件、等待条件、等待动画等。
/// 注意：推荐用于剧情、任务等线性逻辑中，不适用于复杂并发或多人交互场景。
///
/// 可以  using ae = AwaiterExtensions;
/// </summary>

/*

| 方法                          | 功能说明                                   |
| --------------------------- | -------------------------------------- |
| `WaitForSecondsScaled`      | 等待指定秒数，受 `Time.timeScale` 影响（常规等待）     |
| `WaitForSecondsUnscaled`    | 等待真实时间，不受 `Time.timeScale` 影响（如暂停界面计时） |
| `WaitForUnityEventOnce`     | 等待一个 `UnityEvent` 被触发一次                |
| `WaitForAction`             | 等待一个回调 `Action` 被调用（可用于手动触发）           |
| `WaitUntil`                 | 等待某个布尔条件成立（每帧检查）                       |
| `WaitForAnimationEnd`       | 等待某个 Animator 动画状态播放完毕（适用于非循环）         |
| `WaitForSecondsCancellable` | 支持 `CancellationToken` 的可中断等待          |
| `WaitUntilOrTimeout`        | 等待条件成立，或超时返回 `false`                   |

e.g:
    await AwaiterExtensions.WaitUntil(() => player.InRange(npc));
    await AwaiterExtensions.WaitUntil(() => Vector3.Distance(player.position, target.position) < 2f);
    
    -----------------------------------------------------------
    Action callback;
    var waitTask = AwaiterExtensions.WaitForAction(out callback);

    // 将 callback 绑定给你自己的逻辑（例如点击按钮时调用）
    someButton.onClick.AddListener(() => callback());

    Debug.Log("等待按钮点击中...");
    await waitTask;
    Debug.Log("按钮已点击，继续流程");
    -----------------------------------------------------------
    
    -----------------------------------------------------------
    Debug.Log("等待3秒中，可被取消");

    var waitTask = AwaiterExtensions.WaitForSecondsCancellable(3f, cts.Token);
    
    // 例如玩家点击了“跳过”按钮后取消
    skipButton.onClick.AddListener(() => cts.Cancel());

    await waitTask;
    Debug.Log("等待完成或被取消");
    -----------------------------------------------------------
    
    await AwaiterExtensions.WaitForEventOnce(
        h => DialogueSystem.OnDialogueFinished += h,
        h => DialogueSystem.OnDialogueFinished -= h);
    
    
 */

public static class AwaiterExtensions
{
    /// <summary>
    /// 等待指定秒数（受 Time.timeScale 影响）
    /// </summary>
    public static async Task WaitForSeconds(float seconds)
    {
        float start = Time.time;
        while (Time.time - start < seconds)
            await Task.Yield();
    }

    /// <summary>
    /// 等待指定秒数（不受 Time.timeScale 影响）
    /// </summary>
    public static async Task WaitForSecondsUnscaled(float seconds)
    {
        float start = Time.unscaledTime;
        while (Time.unscaledTime - start < seconds)
            await Task.Yield();
    }

    public static Task WaitForEventOnce(InteractableObject io)
    {
        return WaitForEventOnce(io.OnInteractPlayed);
    }

    /// <summary>
    /// 等待某个 UnityEvent 被触发一次（仅等待一次）
    /// </summary>
    public static Task WaitForEventOnce(UnityEvent unityEvent, Action addon = null)
    {
        var tcs = new TaskCompletionSource<bool>();
        UnityAction action = null;
        action = () =>
        {
            unityEvent.RemoveListener(action);
            tcs.TrySetResult(true);
            addon?.Invoke();
        };
        unityEvent.AddListener(action);
        return tcs.Task;
    }
    
    /// <summary>
    /// 等待Event Action Invoke
    /// </summary>
    public static Task WaitForEventOnce(Action<Action> add, Action<Action> remove)
    {
        var tcs = new TaskCompletionSource<bool>();
        Action handler = null;
        handler = () =>
        {
            remove(handler);
            tcs.TrySetResult(true);
        };
        add(handler);
        return tcs.Task;
    }
    
    /// <summary>
    /// 等待Event Action Invoke
    /// </summary>
    public static Task WaitForDialogueFinished()
    {
        return WaitForEventOnce(
            h => DialogueManager.OnDialogueFinished += h,
            h => DialogueManager.OnDialogueFinished -= h);
    }

    /// <summary>
    /// 等待某个 Action 调用（将 callback 传入外部，触发后继续执行）
    /// </summary>
    public static Task WaitForAction(out Action callback)
    {
        var tcs = new TaskCompletionSource<bool>();
        callback = () => tcs.TrySetResult(true);
        return tcs.Task;
    }

    /// <summary>
    /// 等待某个条件成立（每帧检查）
    /// </summary>
    public static async Task WaitUntil(Func<bool> predicate)
    {
        while (!predicate())
            await Task.Yield();
    }

    /// <summary>
    /// 等待 Animator 播放指定动画状态完成（适用于非循环状态）
    /// </summary>
    public static async Task WaitForAnimationEnd(Animator animator, string stateName, int layer = 0)
    {
        // 等到动画进入该状态
        while (!animator.GetCurrentAnimatorStateInfo(layer).IsName(stateName))
            await Task.Yield();

        // 等该状态播放完毕
        while (animator.GetCurrentAnimatorStateInfo(layer).normalizedTime < 1f)
            await Task.Yield();
    }

    /// <summary>
    /// 等待指定秒数或被 取消（可用于中断流程）
    /// </summary>
    public static async Task WaitForSecondsCancellable(float seconds, CancellationToken token)
    {
        float start = Time.time;
        while (Time.time - start < seconds)
        {
            if (token.IsCancellationRequested)
                return;
            await Task.Yield();
        }
    }

    /// <summary>
    /// 等待某条件成立或超时（单位秒）
    /// </summary>
    public static async Task<bool> WaitUntilOrTimeout(Func<bool> predicate, float timeoutSeconds)
    {
        float start = Time.time;
        while (Time.time - start < timeoutSeconds)
        {
            if (predicate()) return true;
            await Task.Yield();
        }
        return false;
    }
}
