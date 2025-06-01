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
            
            if (isPaused && (key != KeyCode.Escape) && Input.GetKeyDown(KeyCode.Escape))
                Resume();
        }

        public virtual void Pause()
        {
            if (isPaused || 
                Res.I.menuState == MenuState.OPENING) 
                return;
            Res.I.menuState = MenuState.OPENING;
            Res.I.HUDMain.SetActive(false);
            Time.timeScale = 0f;
            isPaused = true;

            pauseMenu.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ShowPauseUI();
            OnPause();
        }

        public virtual void Resume()
        {
            if (!isPaused ||
                Res.I.menuState == MenuState.CLOSED) 
                return;
            Res.I.menuState = MenuState.CLOSED;
            Res.I.HUDMain.SetActive(true);
            Time.timeScale = 1f;
            isPaused = false;

            pauseMenu.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            HidePauseUI();
            OnResume();
        }

        protected abstract void ShowPauseUI();
        protected abstract void HidePauseUI();

        // 可选重写扩展接口
        protected abstract void OnPause();
        protected abstract void OnResume();
    }
}