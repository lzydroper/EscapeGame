using System;
using Dialog;
using Inventory;
using PauseMenu;
using UnityEngine;

namespace Interactable
{
    public class PlaceLadderIO : InteractableObject
    {
        protected override void StartAddon()
        {
            isAutoRelease = true;
        }
        
        [Tooltip("未持有梯子的对话")]
        public Dialogue noLadder;
        public Item ladderItem;
        public GameObject ladder;
        public bool isLadderPlaced;
        
        protected override async void Interact()
        {
            try
            {
                if (InventoryManager.I.HadItem(ladderItem) != 0)    // 如果持有数目不足
                {
                    DialogueManager.I.SetDialogue(noLadder);
                }
                else
                {
                    bool result = await ConfirmMenu.I.ShowConfirmAsync("确认放置梯子吗？");

                    if (result)
                    {
                        isLadderPlaced = true;
                        ladder.SetActive(true);
                        InventoryManager.I.UseItem(ladderItem);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }

        protected override bool CanInteract()
        {
            return !isLadderPlaced;
        }
    }
}