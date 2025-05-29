using Inventory;
using UnityEngine;

namespace Interactable
{
    public class LadderPickupIO : PickupIO
    {
        public PlaceLadderIO io;
        protected override void Interact()
        {
            amount = InventoryManager.I.AddItem(itemToPickUp, amount);
            ReleaseInteractionLock();
            if (amount == 0)
            {
                io.isLadderPlaced = false;
                gameObject.SetActive(false);
            }
        }
    }
}