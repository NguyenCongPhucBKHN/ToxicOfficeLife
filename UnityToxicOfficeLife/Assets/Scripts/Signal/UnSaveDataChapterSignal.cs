namespace TheOneStudio.HyperCasual.Signal
{
    public class UnSaveDataChapterSignal
    {
        public int missionId;
        public int missionChildId;

        public UnSaveDataChapterSignal(int missionId, int missionChildId)
        {
            this.missionId = missionId;
            this.missionChildId = missionChildId;
        }
    }
}