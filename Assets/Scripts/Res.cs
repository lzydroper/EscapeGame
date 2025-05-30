using PauseMenu;
using TMPro;
using UnityEngine;

public enum MenuState
{
    OPENING,
    CLOSED
}
public class Res : MonoBehaviour
{
    public static Res I;
    void Awake()
    {
        I = this;
    }

    [Header("主角相关")]
    public GameObject player;
    public Camera playerCamera;
    public Camera sleepCamera;
    public Transform playerResetTransform;
    public PlayerController playerController;
    public CharacterController playerCharacterController;
    [Header("UI相关")] 
    public TMP_Text ActionText;
    public GameObject HUDMain;
    public GameObject GrabUI;
    public GameObject LeaveUI;
    public GameObject Toolbar;
    [Header("预制体")]
    public GameObject SoundTriggerPrefab;
    [Header("菜单")]
    public CraftMenu craftMenu;
    public MenuState menuState = MenuState.CLOSED;
}