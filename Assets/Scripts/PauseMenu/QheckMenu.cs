using Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PauseMenu
{
    public class QheckMenu : PauseMenuBase
    {
        [Header("检视菜单")]
        public TMP_Text ItemName;
        public Image ItemIcon;
        public TMP_Text ItemCount;
        public TMP_Text ItemDescription;
        public Button UseBtn;
        public Item itemToQheck;
        // public InventoryItem itemToQheck;

        protected override void Update()
        {
            if (Res.I.qheckUnlock)
            {
                base.Update();
            }
        }
        
        private void OnUse()
        {
            InventoryManager.I.UseSelectedItem();
            int count = InventoryManager.I.GetSelectedItemCount();
            ItemCount.text = count.ToString();
            if (count == 0)
                UseBtn.interactable = false;
        }
        
        protected override void ShowPauseUI()
        {
            Res.I.HUDMain.SetActive(false);
            Res.I.Toolbar.SetActive(false);
            
            itemToQheck = InventoryManager.I.GetSelectedItem();
            if (itemToQheck is null ||
                itemToQheck == InventoryManager.I.emptyItem)
                Resume();
            else
            {
                ItemName.text = itemToQheck.itemName;
                ItemIcon.sprite = itemToQheck.sprite;
                int count = InventoryManager.I.GetSelectedItemCount();
                ItemCount.text = count.ToString();
                ItemDescription.text = itemToQheck.itemDescribe;
                UseBtn.interactable = itemToQheck.usable;
                UseBtn.onClick.RemoveAllListeners();
                UseBtn.onClick.AddListener(OnUse);
            }
        }

        protected override void HidePauseUI()
        {
            Res.I.HUDMain.SetActive(true);
            Res.I.Toolbar.SetActive(true);
        }

        protected override void OnPause()
        {
            
        }

        protected override void OnResume()
        {
            itemToQheck = null;
        }
    }
}