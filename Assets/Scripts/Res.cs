using System.Collections.Generic;
using Dialog;
using PauseMenu;
using Scenario;
using TMPro;
using UnityEngine;

public enum MenuState
{
    OPENING,
    CLOSED
}
// 强迫快一点执行
[DefaultExecutionOrder(-100)]
public class Res : MonoBehaviour
{
    public static Res I;
    void Awake()
    {
        I = this;
        sprites = new();
        foreach (var spriteMap in spriteMaps)
        {
            sprites[spriteMap._name.Normalize().Trim()] = spriteMap.sprite;
        }
    }

    [Header("主角相关")]
    public GameObject player;
    public Camera playerCamera;
    public Camera sleepCamera;
    public Transform playerResetTransform;
    public PlayerController playerController;
    public CharacterController playerCharacterController;
    public Light playerLight;
    public GameObject playerTorch;
    [Header("UI相关")] 
    public TMP_Text ActionText;
    public GameObject HUDMain;
    public GameObject GrabUI;
    public GameObject LeaveUI;
    public GameObject Toolbar;
    [Tooltip("物品被选中时临时展示自己的名字的时间")] public float itemShowNameTime = 2.5f;
    [Header("预制体")]
    public GameObject SoundTriggerPrefab;
    [Header("菜单")]
    public CraftMenu craftMenu;
    public MenuState menuState = MenuState.CLOSED;
    [Header("对话相关")]
    [SerializeField] private SpriteMap[] spriteMaps;
    public Dictionary<string, Sprite> sprites;
    [Header("剧情流程相关")] 
    public ScenarioBase 牢房摸索;
    [Tooltip("时间功能是否开启？")] public bool timeUnlock;
    [Tooltip("检视功能是否开启？")] public bool qheckUnlock;
    [Tooltip("合成功能是否开启？")] public bool craftUnlock;
    [Tooltip("任务功能是否开启？")] public bool questUnlock;
    [Header("小飞棍相关")] 
    public AudioClip openTheGate;
}