namespace TheOneStudio.HyperCasual.Models
{
    using System.Collections.Generic;
    using GameFoundation.Scripts.Interfaces;

    public class UserLocalData : ILocalData
    {
        public int CurrentChapterId;
        public Dictionary<int,int> ChapterIdToMissionId = new Dictionary<int, int>();// MissionId now in ChapterId
        
        public int SpeedLevel;
        public int TimeGossipLevel;
        
        public void Init()
        {
            this.CurrentChapterId        = 1;
            this.ChapterIdToMissionId[1] = 1;
            
            this.SpeedLevel      = 1;
            this.TimeGossipLevel = 1;
        }
    }
}