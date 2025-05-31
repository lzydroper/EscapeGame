using Inventory;
using System;
using UnityEngine;
/*
 * 用于触发新手教程的特殊交互
 */
namespace Interactable
{
    public class KeyPickUpIO : PickupIO
    {
        // 定义钥匙捡起事件
        public static event Action OnKeyPickedUp;

        protected override void Interact()
        {
            base.Interact(); // 先执行原有捡起逻辑

            // 检查是否是钥匙且完全捡起
            if (amount == 0 )
            {
                OnKeyPickedUp?.Invoke();
                Debug.Log("钥匙被捡起事件已触发");
            }
        }
    }
}