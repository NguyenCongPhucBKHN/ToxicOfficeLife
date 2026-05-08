namespace TheOneStudio.HyperCasual.Signal
{
    public class SavePosSpawnerSignal
    {
        public int missionId;
        public int ChildMissionId;

        public SavePosSpawnerSignal(int missionId, int childMissionId)
        {
            this.missionId      = missionId;
            this.ChildMissionId = childMissionId;
        }
    }
}