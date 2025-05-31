using System.Collections.Generic;
using UnityEngine;

namespace Quests
{
    public class MyToggleBtnGroup
    {
        private readonly List<MySelectedButton> buttons = new();
        // 用于存储当前被选中的按钮
        private MySelectedButton selectedButton = null;
        
        public MyToggleBtnGroup()
        {
            if (buttons == null)
            {
                Debug.LogWarning("按钮列表为空，请在Inspector中指定按钮。");
                return;
            }

            foreach (MySelectedButton button in buttons)
            {
                // 为每个按钮的点击事件添加监听器
                button.onClick.AddListener(() => OnButtonClicked(button));

                button.Deselect();
            }
        }
        
        void OnButtonClicked(MySelectedButton clickedButton)
        {
            // 检查当前是否有已选中的按钮，并且这个按钮不是刚刚点击的按钮
            if (selectedButton != null && selectedButton != clickedButton)
            {
                // 如果有，将之前选中的按钮恢复到普通状态
                selectedButton.Deselect();
                // 你也可以在这里处理其他取消选中的逻辑，比如改变文本、图标等
            }

            // 将当前点击的按钮设置为选中按钮
            selectedButton = clickedButton;

            // 改变新选中按钮的视觉状态，表示它被选中了
            selectedButton.Select();
            // 你也可以在这里处理其他选中时的逻辑

            // 核心：因为我们没有提供取消选中当前按钮的逻辑（比如再次点击同一个按钮取消选中），
            // 所以它会一直保持选中状态，直到另一个按钮被点击。
        }

        // (可选) 提供一个公共方法来获取当前选中的按钮
        public MySelectedButton GetSelectedButton()
        {
            return selectedButton;
        }

        // (可选) 提供一个方法用于代码控制默认选中某个按钮
        public void SelectButton(MySelectedButton buttonToSelect)
        {
            if (buttons.Contains(buttonToSelect))
            {
                OnButtonClicked(buttonToSelect);
            }
            else
            {
                Debug.LogWarning("尝试选择的按钮不在此按钮组中。");
            }
        }

        public void AddButton(MySelectedButton button)
        {
            button.onClick.AddListener(() => OnButtonClicked(button));
            button.Deselect();
            buttons.Add(button);
        }

        public void RemoveAllButtons()
        {
            buttons.Clear();
        }
    }
}