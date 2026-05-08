namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.NoiDien
{
    using Cysharp.Threading.Tasks;
    using UnityEngine;

    public class TargetController : MonoBehaviour
    {
        public ColorWire color;

        protected                NoidienController noidienController;
        [SerializeField] private GameObject        objToAddJoint;
        
        public bool isBroken = false;

        private void Awake()
        {
            this.noidienController = this.GetComponentInParent<NoidienController>();
            this.Init();
        }

        protected async void Init()
        {
            if(!this.isBroken) return;
            this.GetComponent<Collider2D>().enabled = false;
            await UniTask.Delay(2000);
            this.GetComponent<Collider2D>().enabled = true;
        }

        public void OnComplete()
        {
            this.objToAddJoint.AddComponent<FixedJoint2D>();
            this.noidienController.OnComplete?.Invoke();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.CompareTag("Trigger") || this.color != other.GetComponent<TriggerController>().color) return;
            this.OnComplete();
        }
    }
}