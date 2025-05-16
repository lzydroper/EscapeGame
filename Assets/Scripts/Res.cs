using UnityEngine;

public class Res : MonoBehaviour
{
    public static Res I;
    void Awake()
    {
        I = this;
    }

    public GameObject player;
    public PlayerController playerController;
    public CharacterController playerCharacterController;
    public GameObject GrabUI;
    public GameObject Toolbar;
}