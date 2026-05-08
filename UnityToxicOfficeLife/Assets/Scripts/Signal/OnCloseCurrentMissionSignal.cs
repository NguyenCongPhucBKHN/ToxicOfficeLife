namespace TheOneStudio.HyperCasual.Signal
{
    using TheOneStudio.HyperCasual.GamePlay.Mission;

    public class OnCloseCurrentMissionSignal
    {
        public BaseMission mission;

        public OnCloseCurrentMissionSignal(BaseMission mission) { this.mission = mission; }
    }
}