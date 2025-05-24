using UnityEngine;
using UnityEngine.UI;
//负责接收timeline中运行到特定的时间发送的信号，接收到信号后画面淡出并启动背景视频的播放
public class AnimationSignalReceiver : MonoBehaviour
{
    private Animator animator;
    private bool receivedSignal;
    private bool isFaded;
    public Image FadeImage;
    public CanvasGroup canvasGroup;
    void Start()
    {
        animator = FadeImage.GetComponent<Animator>();
        receivedSignal = false;
        isFaded = false;//限制只淡出一次
        FadeImage.gameObject.SetActive(true);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
    public void ReceiveSignal()//如果接受到timeline中发送的信号，则开始检测屏幕是否有按键输入，有则触发淡出动画
    {
        receivedSignal = true;
    }
    private void Update()
    { 
        if (!isFaded && receivedSignal && Input.anyKeyDown)
        {
            animator.SetTrigger("FadeOut");
            Debug.Log("淡出");
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            isFaded =true;
        }
    }

}