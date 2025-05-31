using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public enum SoundBgm
{
    
}
public enum SoundBgs
{
    laoBiDeng_knock,
    jailor_detected,
    // 彩蛋
    baba_charging,
    baba_shooting,
    baba_click1,
    baba_click2,
    baba_crafted,
    baba_used,
}

[System.Serializable]
public struct SoundClipBgm
{
    public SoundBgm type;
    public AudioClip clip;
}
[System.Serializable]
public struct SoundClipBgs
{
    public SoundBgs type;
    public AudioClip clip;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager I;
    void Awake()
    {
        I = this;
    }
    
    [SerializeField] private AudioSource bgm;
    [SerializeField] private AudioSource bgs;

    [SerializeField] private List<SoundClipBgm> bgmList;
    [SerializeField] private List<SoundClipBgs> bgsList;
    private readonly Dictionary<SoundBgm, AudioClip> bgmDict = new();
    private readonly Dictionary<SoundBgs, AudioClip> bgsDict = new();

    private void Start()
    {
        foreach (var clip in bgmList.Where(clip => !bgmDict.ContainsKey(clip.type)))
        {
            bgmDict[clip.type] = clip.clip;
        }
        foreach (var clip in bgsList.Where(clip => !bgsDict.ContainsKey(clip.type)))
        {
            bgsDict[clip.type] = clip.clip;
        }
        
        bgs.ignoreListenerPause = true;
    }

    public void bgm_play(SoundBgm type)
    {
        if (bgmDict.TryGetValue(type, out AudioClip clip))
        {
            bgm_play(clip);
        }
    }

    public void bgm_play(AudioClip clip)
    {
        if (bgm.clip == clip && bgm.isPlaying)
            return;
            
        bgm.clip = clip;
        bgm.Play();
    }

    public void bgs_play(SoundBgs type)
    {
        if (bgsDict.TryGetValue(type, out AudioClip clip))
        {
            bgs_play(clip);
        }
    }

    public void bgs_play(AudioClip clip)
    {
        bgs.PlayOneShot(clip);
    }
}