using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Inventory
{
    public class InventoryItem : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public enum POSITION { TOOLBAR, CRAFT_TABLE }

        public POSITION position = POSITION.TOOLBAR;
        public InventorySlot slot;
        public Image image;
        public Text countText;
        public Item item;
        public int count = 1;
        public GameObject nameDescribe;
        public TMP_Text nameText;
        
        void Awake()
        {
            slot = GetComponentInParent<InventorySlot>();
            RefreshCount();
            image.sprite = item.sprite;
        }
        
        public int InitializeItem(Item newItem, int amount = 1)
        {   // 返回成功生成的数量
            this.item = newItem;
            image.sprite = item.sprite;
            if (amount <= item.maxStacked)
                count = amount;
            else
                count = item.maxStacked;
            RefreshCount();
            return count;
        }

        public bool ChangeItemCount(int amount)
        {
            if (count + amount <= item.maxStacked)
            {
                count += amount;
                if (count > 0)
                {
                    RefreshCount();
                }else
                {
                    InitializeItem(InventoryManager.I.emptyItem, 0);
                    // Destroy(gameObject);
                }
                return true;
            }
            return false;
        }

        void RefreshCount()
        {
            countText.text = count.ToString();
            countText.gameObject.SetActive(count > 1);
            string name_text = item.itemName;
            if (count != 0)
            {
                name_text += " x" + count;
            }
            nameText.text = name_text;
        }

        // 在toolbar和craftTable间加减
        private int baba_se_index;
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left &&
                Res.I.craftMenu.ChangeItemPos(item, position))
            {
                if (item.itemName == "粑粑")
                {
                    SoundBgs click = baba_se_index == 0 ? SoundBgs.baba_click1 : SoundBgs.baba_click2;
                    baba_se_index = (baba_se_index + 1) % 2;
                    AudioManager.I.bgs_play(click);
                    Debug.Log("baba click");
                }
                
                ChangeItemCount(-1);
                Res.I.craftMenu.updateResultItem();
                // Debug.Log("-1");
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (item != InventoryManager.I.emptyItem)
                nameDescribe.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            nameDescribe.SetActive(false);
        }

        // 临时展示一下自己的名字
        public void ShowNameForAWhile()
        {
            if (item != InventoryManager.I.emptyItem && isActiveAndEnabled)
                StartCoroutine(ShowName());
        }
        IEnumerator ShowName()
        {
            nameDescribe.SetActive(true);
            yield return new WaitForSeconds(Res.I.itemShowNameTime);
            nameDescribe.SetActive(false);
        }
    }
}