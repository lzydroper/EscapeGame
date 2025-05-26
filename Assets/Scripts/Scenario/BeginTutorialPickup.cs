using Interactable;
using Inventory;

namespace Scenario
{
    public class BeginTutorialPickup : PickupIO
    {
        public BeginTutorial scenario;
        protected override void Interact()
        {
            amount = InventoryManager.I.AddItem(itemToPickUp, amount);
            if (amount == 0)
            {
                Destroy(gameObject);
                
                scenario.FinishInteract();
            }
        }
    }
}