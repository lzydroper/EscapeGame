using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Quests
{
    public class MySelectedButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public Image image;
        public Color normalColor = Color.white;
        public Color highlightedColor = Color.green;
        public Color pressedColor = Color.grey;
        public Color selectedColor = Color.yellow;

        public bool selectable = true;
        public bool isInGroup = false;
        public UnityEvent onClick;

        private bool isPointerOver = false;
        private bool isPressed = false;
        private bool isSelected = false;

        private void Reset()
        {
            image = GetComponent<Image>();
        }

        private void Start()
        {
            if (image == null)
                image = GetComponent<Image>();

            UpdateVisualState();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isPointerOver = true;
            UpdateVisualState();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isPointerOver = false;
            UpdateVisualState();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            UpdateVisualState();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            UpdateVisualState();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
            
            onClick?.Invoke();
            Select();
        }

        public void Select()
        {
            if (selectable)
                isSelected = true;

            UpdateVisualState();
        }

        public void Deselect()
        {
            isSelected = false;
            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            if (isPressed)
                image.color = pressedColor;
            else if (isSelected)
                image.color = selectedColor;
            else if (isPointerOver)
                image.color = highlightedColor;
            else
                image.color = normalColor;
        }
    }
}
