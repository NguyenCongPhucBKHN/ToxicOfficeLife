namespace TheOneStudio.HyperCasual.GamePlay.Mission
{
    using TMPro;

    public class DialogueMission : BaseMission
    {
        public TextMeshProUGUI nameActor;

        public override void StartMision()
        {
            base.StartMision();
            this.InitName();
        }
        
        public override void EndMision()
        {
            base.EndMision();
            this.HideName();
        }

        private void InitName()
        {
            this.nameActor.gameObject.SetActive(true);
            this.nameActor.text = this.userLocalDataController.GetNameActorById(this.missionId, this.childMissionId);
        }
        
        private void HideName()
        {
            this.nameActor.gameObject.SetActive(false);
        }
    }
}