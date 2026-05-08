namespace TheOneStudio.HyperCasual.Signal
{
    using TheOneStudio.HyperCasual.GamePlay.Mission;

    public class OpenMiniGameSignal
    {
        public BaseMission mission;
        public OpenMiniGameSignal(BaseMission mission) { this.mission = mission; }
    }
}