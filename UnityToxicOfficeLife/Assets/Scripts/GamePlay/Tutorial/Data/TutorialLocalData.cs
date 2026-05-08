namespace TheOneStudio.HyperCasual.GamePlay.Tutorial.Data
{
    using GameFoundation.Scripts.Interfaces;

    public class TutorialLocalData : ILocalData
    {
        public bool IsWelcomeScreenShown;
        
        public bool IsTutorialJoystickShown;

        public void Init()
        {
            this.IsWelcomeScreenShown = true;
            this.IsTutorialJoystickShown = true;
        }
    }
}