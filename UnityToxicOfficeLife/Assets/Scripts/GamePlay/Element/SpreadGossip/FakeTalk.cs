namespace TheOneStudio.HyperCasual.GamePlay.Element.SpreadGossip
{
    using System;
    using System.Threading;
    using Castle.Components.DictionaryAdapter.Xml;
    using Cysharp.Threading.Tasks;
    using TheOneStudio.HyperCasual.Blueprints;
    using TheOneStudio.HyperCasual.GamePlay.Mission;
    using TheOneStudio.HyperCasual.Models;
    using TMPro;
    using UnityEngine;
    using Zenject;

    public class FakeTalk : MonoBehaviour
    {
        public                   BaseMission     mission;
        [SerializeField] private TextMeshProUGUI text;

        private string                  gossipStory;
        private CancellationTokenSource cts;

        [Inject] private GossipStoryBlueprint    gossipStoryBlueprint;
        [Inject] private UserLocalDataController userLocalDataController;

        private void Awake()
        {
            var key = this.userLocalDataController
                .GetCurrentMiniGameAddress(missionId: this.mission.missionId, childMissionId: this.mission.childMissionId);
            this.gossipStory = this.gossipStoryBlueprint.GetDataById(key).Story;
        }

        public void OnEnterCircle()
        {
            this.text.gameObject.SetActive(true);
            try
            {
                this.StartFakeTalk();
            }
            catch (Exception e)
            {
                //
            }
        }

        public void OnExitCircle()
        {
            this.text.gameObject.SetActive(false);
            try
            {
                this.EndFakeTalk();
            }
            catch (Exception e)
            {
                //
            }
        }

        protected async void StartFakeTalk()
        {
            this.cts       = new CancellationTokenSource();
            this.text.text = "";
            foreach (char c in this.gossipStory)
            {
                if (this.text.text.Length > 10 && c == ' ') this.text.text = "";
                this.text.text += c;
                await UniTask.Delay(210, cancellationToken: this.cts.Token);
            }

            this.text.text = "";
        }

        protected void EndFakeTalk()
        {
            this.text.text = "";
            this.cts?.Cancel();
        }
    }
}