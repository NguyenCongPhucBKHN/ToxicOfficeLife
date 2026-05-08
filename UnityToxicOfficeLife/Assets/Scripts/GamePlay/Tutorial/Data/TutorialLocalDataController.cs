namespace TheOneStudio.HyperCasual.GamePlay.Tutorial.Data
{
    using GameFoundation.Scripts.Utilities.UserData;

    public class TutorialLocalDataController
    {
        private readonly TutorialLocalData       tutorialLocalData;
        private readonly IHandleUserDataServices handleUserDataServices;

        public TutorialLocalDataController(TutorialLocalData tutorialLocalData,
            IHandleUserDataServices handleUserDataServices
            )
        {
            this.tutorialLocalData      = tutorialLocalData;
            this.handleUserDataServices = handleUserDataServices;
        }

        public void PassWelComeScreen()
        {
            this.tutorialLocalData.IsWelcomeScreenShown = false;
            this.handleUserDataServices.SaveAll();
        }

        public void PassTutorialJoystick()
        {
            if( this.tutorialLocalData.IsTutorialJoystickShown == false) return;
            
            this.tutorialLocalData.IsTutorialJoystickShown = false;
            this.handleUserDataServices.SaveAll();
        }
    }
}