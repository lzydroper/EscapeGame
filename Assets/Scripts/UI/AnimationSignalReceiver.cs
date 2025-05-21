using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;
using UnityEngine.Video;

//负责接收timeline中运行到特定的时间发送的信号，接受到信号后画面淡出并启动背景视频的播放
public class AnimationSignalReceiver : MonoBehaviour
{
    private Animator animator;
    private bool receivedSignal;
    private bool isFaded;
    private VideoPlayer videoPlayer;
    public RawImage nextImage;
    void Start()
    {
        animator = GetComponent<Animator>();
        videoPlayer= nextImage.GetComponent<VideoPlayer>();
        receivedSignal = false;
        isFaded = false;
    }
    public void ReceiveSignal()//如果接受到timeline中发送的信号，则开始检测屏幕是否有按键输入，有则触发淡出动画
    {
        receivedSignal = true;
    }
    public void PlayVideo()
    {
        nextImage.gameObject.SetActive(true);
        nextImage.GetComponent<VideoPlayer>().Play();
        Debug.Log("播放背景视频");
    }    
    private void Update()
    {
        animator.SetBool("isFadeOut", false);
        if (!isFaded && receivedSignal && Input.anyKeyDown)
        {
            animator.SetBool("isFadeOut",true);
            Debug.Log("淡出");
            isFaded=true;
        }
    }

}