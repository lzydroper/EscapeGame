using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
//提供播放背景视频的犯法付
public class BackgroundVideoPlayer : MonoBehaviour
{
    public RawImage videoImage;
    private VideoPlayer videoPlayer;
    void Start()
    {
        videoPlayer=videoImage.GetComponent<VideoPlayer>();
        videoImage.gameObject.SetActive(false);
    }

    public void PlayVideo()//在淡出动画快播放完时触发
    {
        videoImage.gameObject.SetActive(true);
        videoImage.GetComponent<VideoPlayer>().Play();
    }
}
