namespace TheOneStudio.HyperCasual.Signal
{
    public class SaveDataChapterSignal
    {
        public int missionId;
        public int missionChildId;

        public SaveDataChapterSignal(int missionId, int missionChildId)
        {
            this.missionId = missionId;
            this.missionChildId = missionChildId;
        }
    }
}