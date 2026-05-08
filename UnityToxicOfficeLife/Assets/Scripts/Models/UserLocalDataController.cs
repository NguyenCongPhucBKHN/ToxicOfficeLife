namespace TheOneStudio.HyperCasual.Models
{
    using GameFoundation.Scripts.Utilities.UserData;
    using TheOneStudio.HyperCasual.Blueprints;
    using Zenject;

    public class UserLocalDataController
    {
        private readonly IHandleUserDataServices handleUserDataServices;
        private readonly UserLocalData           userLocalData;
        private readonly ChapterBlueprint        chapterBlueprint;
        private readonly SkillBlueprint          skillBlueprint;
        private readonly DialogueBlueprint       dialogueBlueprint;
        private readonly SignalBus               signalBus;

        public UserLocalDataController(IHandleUserDataServices handleUserDataServices,
            UserLocalData userLocalData,
            ChapterBlueprint chapterBlueprint,
            SkillBlueprint skillBlueprint,
            DialogueBlueprint dialogueBlueprint,
            SignalBus signalBus)
        {
            this.userLocalData          = userLocalData;
            this.chapterBlueprint       = chapterBlueprint;
            this.skillBlueprint         = skillBlueprint;
            this.dialogueBlueprint      = dialogueBlueprint;
            this.signalBus              = signalBus;
            this.handleUserDataServices = handleUserDataServices;
        }

        #region DataInChapter

        public bool PassCurrenMissionChildId(int targetId)
        {
            if (this.IsTargetMissionChild(targetId))
            {
                this.PassCurrenMission();

                //if Finsish is target child id then pass mission
                return true;
            }

            return false;
        }

        public int CurrentChapterId => this.userLocalData.CurrentChapterId;

        public int CurrenMissionId => this.userLocalData.ChapterIdToMissionId[CurrentChapterId];

        public void PassCurrenChapter()
        {
            if (this.userLocalData.CurrentChapterId == this.chapterBlueprint.Count) return;
            this.userLocalData.CurrentChapterId++;
            this.userLocalData.ChapterIdToMissionId[CurrentChapterId] = 1;
            this.handleUserDataServices.SaveAll();
        }
        
        public bool IsMaxeLevelSpeed() => this.userLocalData.SpeedLevel == this.skillBlueprint.Count;
        
        public bool IsMaxeLevelTimeGossip() => this.userLocalData.TimeGossipLevel == this.skillBlueprint.Count;

        public bool PassCurrenMission()
        {
            if (this.userLocalData.ChapterIdToMissionId[CurrentChapterId] == this.chapterBlueprint[CurrentChapterId].MissionRecords.Count)
            {
                this.PassCurrenChapter();
                this.handleUserDataServices.SaveAll();

                return true;
            }
            else
            {
                this.userLocalData.ChapterIdToMissionId[CurrentChapterId]++;
                this.handleUserDataServices.SaveAll();

                return false;
            }
        }

        public bool IsTargetMissionChild(int childMissionId) { return this.chapterBlueprint[this.CurrentChapterId].MissionRecords[this.CurrenMissionId].ChildRecords[childMissionId].TargetId == 1; }

        public bool   IsMissionHaveMiniGame(int childMissionId) => this.chapterBlueprint[CurrentChapterId].MissionRecords[CurrenMissionId].ChildRecords[childMissionId].MiniGame != "-1";
        public string GetCurrentMiniGameAddress(int childMissionId)    => this.chapterBlueprint[CurrentChapterId].MissionRecords[CurrenMissionId].ChildRecords[childMissionId].MiniGame;
        
        public string GetCurrentMiniGameAddress(int missionId, int childMissionId) => this.chapterBlueprint[CurrentChapterId].MissionRecords[missionId].ChildRecords[childMissionId].MiniGame;

        public string CurrentGraphDialogue(int childMissionId) => this.chapterBlueprint[CurrentChapterId].MissionRecords[CurrenMissionId].ChildRecords[childMissionId].GraphDialogue;

        public string GetNameActorById(int missionId, int childMissionId) => this.chapterBlueprint[CurrentChapterId].MissionRecords[missionId].ChildRecords[childMissionId].ActorName;
        
        public string GetSkeletonDataById(int missionId, int childMissionId) => this.dialogueBlueprint[GetNameActorById(missionId, childMissionId)].SkeletonData;
        public bool   CurrenMissionIsOption()                                => this.chapterBlueprint[CurrentChapterId].MissionRecords[CurrenMissionId].Option;

        public string CurrenChapterAddress() => this.chapterBlueprint[CurrentChapterId].ChapterAddress;
        
        public string CurrentNameMission() => this.chapterBlueprint[CurrentChapterId].MissionRecords[CurrenMissionId].MissionName;
        public int TotalMissionChild() => this.chapterBlueprint[CurrentChapterId].MissionRecords[CurrenMissionId].ChildRecords.Count;

        #endregion

        #region Skill

        
        public float CurrentSpeed => this.skillBlueprint[this.CurrentLevelSpeed].Speed;
        public float CurrentTimeGossip => this.skillBlueprint[this.CurrentLevelTimeGossip].TimeGossip;
        
        public int CurrentPriceSpeed => this.skillBlueprint[this.CurrentLevelSpeed].PriceSpeed;
        public int CurrentPriceTimeGossip => this.skillBlueprint[this.CurrentLevelTimeGossip].PriceTimeGossip;
        
        public int CurrentLevelSpeed => this.userLocalData.SpeedLevel;
        public int CurrentLevelTimeGossip => this.userLocalData.TimeGossipLevel;
        public void PassSpeedLevel()
        {
            if(this.userLocalData.SpeedLevel == this.skillBlueprint.Count) return;
            
            this.userLocalData.SpeedLevel++;
            this.handleUserDataServices.SaveAll();
        }
        
        public void PassTimeGossipLevel()
        {
            if(this.userLocalData.TimeGossipLevel == this.skillBlueprint.Count) return;
            
            this.userLocalData.TimeGossipLevel++;
            this.handleUserDataServices.SaveAll();
        }

        #endregion

    }
}