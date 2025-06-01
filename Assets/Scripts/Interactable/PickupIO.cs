using System;
using Inventory;
using UnityEngine;

namespace Interactable
{
    public class PickupIO : InteractableObject
    {
        private void Reset()
        {
            actionText = "捡起";
            isAutoRelease = true;
        }

        [Header("拾取面板")]
        public Item itemToPickUp;
        public int amount = 1;
        protected override void Interact()
        {
            amount = InventoryManager.I.AddItem(itemToPickUp, amount);
            ReleaseInteractionLock();
            if (amount == 0)
            {
                Destroy(gameObject);
            }
        }
    }
}