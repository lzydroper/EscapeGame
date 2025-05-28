using System;
using UnityEngine;

public class PlaneKill : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // 杀死或者传送回去，先传送回去
            Res.I.playerController.Die();
        }
    }
}