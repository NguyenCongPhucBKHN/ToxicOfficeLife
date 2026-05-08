namespace TheOneStudio.HyperCasual.GamePlay.Chapter
{
    using System.Collections.Generic;
    using System.Linq;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using Sirenix.OdinInspector;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.GamePlay.PLayer;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Screen;
    using TheOneStudio.HyperCasual.Signal;
    using TheOneStudio.HyperCasual.StateMachines.Game.States;
    using UnityEngine;
    using Zenject;

    [System.Serializable]
    public class Missions
    {
        public int                          id;
        public List<InformationChildMision> InformationChildMision;
    }

    [System.Serializable]
    public class InformationChildMision
    {
        public int         id;
        public BaseMission mission;
        public Transform   posSpawer;
    }

    public class ChapterController : MonoBehaviour
    {
        public Transform      CurrenPosSpawner;
        public List<Missions> ListMission = new List<Missions>();

        #region Inject

        [Inject] private SignalBus               signalBus;
        [Inject] private ScreenManager           screenManager;
        [Inject] private UserLocalDataController userLocalDataController;

        #endregion

        #region Component

        public PlayerController playerController;

        #endregion

        private void Awake()
        {
            this.playerController = this.GetComponentInChildren<PlayerController>();
            this.IdentifierIdForAllMission();
            this.InitPosSpawner();

            this.signalBus.Subscribe<SavePosSpawnerSignal>(this.SavePosPlayer);
            this.signalBus.Subscribe<RespawnPlayerSignal>(this.RespawnPlayer);
            this.signalBus.Subscribe<OnOpenPopUpChatSignal>(this.OpenChatPopUp);
            this.signalBus.Subscribe<OnOpenPopUp>(this.OnLocked);
            this.signalBus.Subscribe<OnCloseCurrentMissionSignal>(this.PassCurrenMissionChild);
            this.signalBus.Subscribe<OnClosePopUp>(this.OnUnLock);
        }

        private void OnDestroy()
        {
            this.signalBus.Unsubscribe<SavePosSpawnerSignal>(this.SavePosPlayer);
            this.signalBus.Unsubscribe<RespawnPlayerSignal>(this.RespawnPlayer);
            this.signalBus.Unsubscribe<OnCloseCurrentMissionSignal>(this.PassCurrenMissionChild);
            this.signalBus.Unsubscribe<OnOpenPopUpChatSignal>(this.OpenChatPopUp);
            this.signalBus.Unsubscribe<OnOpenPopUp>(this.OnLocked);
            this.signalBus.Unsubscribe<OnClosePopUp>(this.OnUnLock);
        }

        private void Start()
        {
            this.EndAllMission();
            this.InitCurrentMission();
        }

        private int CurrentMissionId => this.userLocalDataController.CurrenMissionId;

        private int CurrentMissionChildId = 1;

        public void PassCurrentMission(BaseMission missionPassed)
        {
            missionPassed.EndMision();
            //if curren mission is option, so that when finisgh need end all mission child
            if (this.userLocalDataController.CurrenMissionIsOption())
            {
                this.EndAllMissionChildById(this.CurrentMissionId);
            }

            //Change data when pass current mission
            bool isFinishChapter = this.userLocalDataController.PassCurrenMission();

            if (isFinishChapter)
            {
                this.signalBus.Fire(new ChangeGameStateSignal(typeof(EndChapterState)));

                return;
            }

            this.signalBus.Fire(new ChangeGameStateSignal(typeof(GamePlayState)));

            //When start new mission check current mission is option or not 
            if (this.userLocalDataController.CurrenMissionIsOption())
            {
                // if yes , all mission child is Start
                var listMissionChildCurrent = this.GetAllMissionsById(this.CurrentMissionId);
                foreach (var childMission in listMissionChildCurrent)
                {
                    childMission.StartMision();
                }
            }
            else
            {
                // if not, start first mission child according to sequence start id child == 1
                this.GetMissionChildById(this.CurrentMissionId, 1).StartMision();
            }
        }

        protected void InitCurrentMission()
        {
            if (this.userLocalDataController.CurrenMissionIsOption())
            {
                // all mission child is Start
                var listMissionChildCurrent = this.GetAllMissionsById(this.CurrentMissionId);
                foreach (var childMission in listMissionChildCurrent)
                {
                    childMission.StartMision();
                }
            }

            else
            {
                // start first mission child according to sequence start id child == 1
                this.GetMissionChildById(this.CurrentMissionId, 1).StartMision();
            }
        }

        protected void EndAllMissionChildById(int missionId)
        {
            var listMissionChildCurrent = this.GetAllMissionsById(missionId);
            foreach (var childMission in listMissionChildCurrent)
            {
                childMission.EndMision();
            }
        }

        protected void EndAllMission()
        {
            for (int i = 0; i < this.ListMission.Count; i++)
            {
                for (int j = 0; j < this.ListMission[i].InformationChildMision.Count; j++)
                {
                    var missionNeedToIdentifier = this.ListMission[i].InformationChildMision[j].mission;
                    missionNeedToIdentifier.EndMision();
                }
            }
        }

        public void PassCurrenMissionChild(OnCloseCurrentMissionSignal signal)
        {
            var missionchildPassed = signal.mission;
            missionchildPassed.EndMision();
            if (this.userLocalDataController.IsTargetMissionChild(missionchildPassed.childMissionId))
            {
                // get next mission
                this.PassCurrentMission(missionchildPassed);
            }
            else
            {
                // Check current mission is not option, so that next mission child is started, if not then no thing to do
                if (!this.userLocalDataController.CurrenMissionIsOption())
                {
                    // if current mission is not be option then start next mission child
                    this.GetMissionChildById(this.CurrentMissionId, missionchildPassed.childMissionId + 1).StartMision();
                }
                
                this.signalBus.Fire(new ChangeGameStateSignal(typeof(GamePlayState)));
            }
        }

        public BaseMission GetMissionChildById(int missionId, int childMissionId)
        {
            return this.ListMission.Find(x => x.id == missionId).InformationChildMision.Find(x => x.id == childMissionId).mission;
        }

        public Transform GetPosSpawnerById(int missionId, int childMissionId)
        {
            return this.ListMission.Find(x => x.id == missionId).InformationChildMision.Find(x => x.id == childMissionId).posSpawer;
        }

        private List<BaseMission> GetAllMissionsById(int MissionId) { return this.ListMission.Find(x => x.id == MissionId).InformationChildMision.Select(x => x.mission).ToList(); }

        public void IdentifierIdForAllMission()
        {
            for (int i = 0; i < this.ListMission.Count; i++)
            {
                for (int j = 0; j < this.ListMission[i].InformationChildMision.Count; j++)
                {
                    var missionNeedToIdentifier = this.ListMission[i].InformationChildMision[j].mission;
                    missionNeedToIdentifier.EndMision();
                    
                    if(missionNeedToIdentifier.missionId != default || missionNeedToIdentifier.childMissionId != default) continue;
                        
                    missionNeedToIdentifier.missionId      = i + 1;
                    missionNeedToIdentifier.childMissionId = j + 1;
                }
            }
        }

        protected void InitPosSpawner() { this.CurrenPosSpawner = GetPosSpawnerById(this.CurrentMissionId, 1); }

        protected void OpenChatPopUp() { this.screenManager.OpenScreen<DialoguePopUpPresenter, DialogueModel>(new DialogueModel(this.playerController.CurrentMissionInteract)); }

        protected void OnLocked()
        {
            this.playerController.joystick.ResetJoyStick();
            this.gameObject.SetActive(false);
        }

        protected void OnUnLock() { this.gameObject.SetActive(true); }

        protected void RespawnPlayer()
        {
            if (!this.CurrenPosSpawner) return;
            this.playerController.transform.position = this.CurrenPosSpawner.position;
        }

        public void SavePosPlayer(SavePosSpawnerSignal signal) { this.CurrenPosSpawner = GetPosSpawnerById(this.CurrentMissionId, signal.ChildMissionId); }

        #region Edit map

        public int childId;
        [Button(ButtonSizes.Medium, ButtonStyle.Box, ButtonHeight = 100), GUIColor("#50FF00")]
        private void GenMap()
        {
            this.gameObject.SetActive(false);
            var currentMission = this.GetMissionChildById(this.CurrentMissionId, this.childId);
            if (this.userLocalDataController.IsMissionHaveMiniGame(childId))
            {
                this.signalBus.Fire(new OpenMiniGameSignal(currentMission));
            }
            else
            {
                // if not then close the current mission
                this.signalBus.Fire(new OnCloseCurrentMissionSignal(currentMission));
                this.signalBus.Fire(new OnClosePopUp());
            }
        }
        #endregion
    }
}