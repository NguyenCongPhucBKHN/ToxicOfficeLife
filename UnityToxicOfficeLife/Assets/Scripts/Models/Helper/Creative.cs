namespace TheOneStudio.HyperCasual.Models.Helper
{
#if CREATIVE

    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using UnityEngine;
    using Zenject;

    public class Creative : MonoBehaviour
    {
        #region Inject

        private IScreenManager ScreenManager { get; set; }

        [Inject]
        private void Inject(IScreenManager screenManager)
        {
            this.ScreenManager = screenManager;
        }

        #endregion

        public  RootUICanvas RootUICanvas => this.ScreenManager.RootUICanvas;
        private bool         IsOn         { get;set ; } = true;

        private void OnGUI()
        {
            GUI.color = new Color(1, 1, 1, 0);
            if (GUI.Button(new Rect(new Vector2(0, UnityEngine.Device.Screen.height * 0.9f), new Vector2(100, UnityEngine.Device.Screen.height * 0.1f)), "Creative"))
            {
                this.RootUICanvas.GetComponentInChildren<Canvas>().enabled = !this.IsOn;
                this.IsOn                                                  = !this.IsOn;
            }
        }
    }
#endif
}