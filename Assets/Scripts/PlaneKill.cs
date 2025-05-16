using System;
using UnityEngine;

public class PlaneKill : MonoBehaviour
{
    public Transform target;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // 杀死或者传送回去，先传送回去
            Res.I.playerCharacterController.enabled = false;
            Res.I.player.transform.SetPositionAndRotation(target.position, target.rotation);
            Res.I.playerCharacterController.enabled = true;
        }
    }
}