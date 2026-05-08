namespace TheOneStudio.HyperCasual.GamePlay.Chapter
{
    using System.Collections.Generic;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Signal;
    using Zenject;

    public class DataChapterManager
    {
        private readonly SignalBus               signalBus;
        private readonly UserLocalDataController userLocalDataController;

        public DataChapterManager(SignalBus signalBus,
            UserLocalDataController userLocalDataController)
        {
            this.signalBus               = signalBus;
            this.userLocalDataController = userLocalDataController;

            this.signalBus.Subscribe<SaveDataChapterSignal>(this.AddChildId);
            this.signalBus.Subscribe<UnSaveDataChapterSignal>(this.RemoveChildId);
        }
        
        public int    MissionId;
        public List<int> ListMissionChildId = new List<int>();

        public void RemoveChildId(UnSaveDataChapterSignal signal)
        {
            this.MissionId = -1;
            if (!this.ListMissionChildId.Contains(signal.missionChildId)) return;
            this.ListMissionChildId.Remove(signal.missionChildId);
        }

        public void AddChildId(SaveDataChapterSignal signal)
        {
            this.MissionId = signal.missionId;
            if (this.ListMissionChildId.Contains(signal.missionChildId)) return;
            this.ListMissionChildId.Add(signal.missionChildId);
        }
        
        public int RemainingMissionChild() => this.userLocalDataController.CurrenMissionIsOption() ?  0
            : ListMissionChildId[0] - 1;
        
        public int TotalMissionChild() => this.userLocalDataController.CurrenMissionIsOption() ? 1 : this.userLocalDataController.TotalMissionChild();
        
        public string FormatNameMission() => this.userLocalDataController.CurrentNameMission() + " " + RemainingMissionChild() + "/" + TotalMissionChild();
    }
}