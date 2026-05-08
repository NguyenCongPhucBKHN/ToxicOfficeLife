namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System;
    using Cysharp.Threading.Tasks;
    using DG.Tweening;
    using TheOneStudio.HyperCasual.GamePlay.PLayer;
    using TMPro;
    using UnityEngine;

    public class KeyElement : ElementAbstract
    {
        [SerializeField] protected GameObject particle;
        [SerializeField] protected ParticleSystem hitParticle;

        public override string  missionName { get; set; } = "Find the key!";
        private            Tweener tween;

        private void Awake()
        {
            this.GetComponent<Collider2D>().enabled = false; 
            this.particle.gameObject.SetActive(false);
        }

        public override void StartMission()
        {
            base.StartMission();
            this.GetComponent<Collider2D>().enabled = true;
            this.particle.gameObject.SetActive(true);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                this.EndMission();
            }
        }

        public async override void EndMission()
        {
            var hit = Instantiate(this.hitParticle, transform.position, Quaternion.identity);
            hit.Play();
            Destroy(hit.gameObject, .5f);
            this.GetComponent<Collider2D>().enabled = false;
            this.gameObject.SetActive(false);
            this.particle.gameObject.SetActive(false);
            this.tween.Kill();
            this.MacarongController.Pass();
        }
    }
}