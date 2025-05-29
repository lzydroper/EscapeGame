using UnityEngine;
using System.Threading.Tasks;
using TMPro;

/*
 * 用于确认是/否
 */
namespace PauseMenu
{
    public class ConfirmMenu : PauseMenuBase
    {
        #region Singleton 单例
        public static ConfirmMenu I;
        private void Awake()
        {
            I = this;
        }
        #endregion

        public TMP_Text ContentText;
        private TaskCompletionSource<bool> tcs;
        public Task<bool> ShowConfirmAsync(string content)
        {
            ContentText.text = content;
            Pause();
            tcs = new TaskCompletionSource<bool>();
            return tcs.Task;
        }

        public void OnChoice(bool result)
        {
            Resume();
            tcs?.TrySetResult(result);
        }
        
        protected override void ShowPauseUI()
        {
            
        }

        protected override void HidePauseUI()
        {
            
        }

        protected override void OnPause()
        {
            
        }

        protected override void OnResume()
        {
            
        }
    }
}