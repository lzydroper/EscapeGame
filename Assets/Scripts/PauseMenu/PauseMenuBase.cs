using UnityEngine;

namespace PauseMenu
{
    public abstract class PauseMenuBase : MonoBehaviour
    {
        protected bool isPaused = false;
        [Header("暂停菜单设置")]
        public GameObject pauseMenu;
        public bool canUseKey = false;
        public KeyCode key;

        protected virtual void Update()
        {
            if (canUseKey && Input.GetKeyDown(key))
            {
                if (isPaused)
                    Resume();
                else
                    Pause();
            }
        }

        public virtual void Pause()
        {
            if (isPaused || 
                Res.I.menuState == MenuState.OPENING) 
                return;
            Res.I.menuState = MenuState.OPENING;

            Time.timeScale = 0f;
            isPaused = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ShowPauseUI();
            OnPause();
            pauseMenu.SetActive(true);

            // 可选：暂停音频
            AudioListener.pause = true;
        }

        public virtual void Resume()
        {
            if (!isPaused ||
                Res.I.menuState == MenuState.CLOSED) 
                return;
            Res.I.menuState = MenuState.CLOSED;

            Time.timeScale = 1f;
            isPaused = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            HidePauseUI();
            OnResume();
            pauseMenu.SetActive(false);

            // 可选：恢复音频
            AudioListener.pause = false;
        }

        protected abstract void ShowPauseUI();
        protected abstract void HidePauseUI();

        // 可选重写扩展接口
        protected abstract void OnPause();
        protected abstract void OnResume();
    }
}