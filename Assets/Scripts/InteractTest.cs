using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InteractTest : MonoBehaviour
{
    public GameObject GrabUI;
    public GameObject Player;
    private CharacterController characterController;
    public Vector3 MoveToPosition;
    public Quaternion MoveToRotation;
    private bool inReach;

    private void Start()
    {
        inReach = false;
        characterController = Player.GetComponent<CharacterController>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Reach"))
        {
            inReach = true;
            GrabUI.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Reach"))
        {
            inReach = false;
            GrabUI.SetActive(false);
        }
    }

    void Update()
    {
        if (inReach && Input.GetButtonDown("Interact"))
        {
            GrabUI.SetActive(false);
            // Player.transform.position = MoveToPosition;
            characterController.enabled = false;
            Player.transform.SetPositionAndRotation(MoveToPosition, MoveToRotation);
            characterController.enabled = true;
        }
    }
}