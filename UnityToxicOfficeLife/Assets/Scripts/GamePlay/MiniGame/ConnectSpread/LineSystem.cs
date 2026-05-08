namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.ConnectSpread
{
    using System.Collections.Generic;
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using GameFoundation.Scripts.UIModule.ScreenFlow.Managers;
    using TheOneStudio.HyperCasual.Models.Static;
    using TheOneStudio.HyperCasual.Screen;
    using UnityEngine;
    using Zenject;

    public class LineSystem : MonoBehaviour
    {
        #region Inject

        [Inject] private SignalBus     signalBus;
        [Inject] private ScreenManager screenManager;

        #endregion

        #region Components

        public LineRenderer lineCheck;
        public LineRenderer lineStore;

        [Header("Line Drawed Collider 2D")] public LineDrawedCollider2D lineDrawedCollider2D;

        private ObjectToSpread CurrenObject;
        private ObjectToSpread oldObject;

        public ChatElement chat;

        public Camera mainCamera;

        #endregion

        #region Cached

        private bool         isDrawing           = false;
        private int          amountPointNeedFish = 0;
        List<ObjectToSpread> listObjectToSpread  = new List<ObjectToSpread>();

        private bool isEndGame = false;
        private bool isRed     = false;
        private bool isGreen   = false;
        private bool isGrey    = false;

        #endregion

        private void Awake()
        {
            //Get all object need to spread
            this.listObjectToSpread = FindObjectsOfType<ObjectToSpread>().ToList();
            this.CaculateAmountPointNeedFish();
            //Action CHeck for win
            this.chat.OnComplete += this.CheckForWinMiniGame;

            //Init for Current Object
            this.CurrenObject = GameObject.FindGameObjectWithTag(Tag.CurrenUse.ToString()).GetComponent<ObjectToSpread>();
        }

        private void Start()
        {
            this.PrepareInit();

            this.lineCheck.positionCount = 0;
            this.lineStore.positionCount = 1;
            this.lineStore.SetPosition(0, CurrenObject.transform.position);
        }

        private void OnDestroy() { this.chat.OnComplete -= this.CheckForWinMiniGame; }

        private void PrepareInit()
        {
            this.chat.transform.position = this.CurrenObject.transform.position;
            this.chat.MoveDirectionTo(this.chat.transform.position, this.CurrenObject);
            this.lineDrawedCollider2D.InitPoint(this.CurrenObject.transform.position);
        }

        protected void CaculateAmountPointNeedFish()
        {
            foreach (var item in listObjectToSpread)
            {
                if (item.statNeedWow > 0)
                {
                    this.amountPointNeedFish += item.statNeedWow;
                }
            }
        }

        private void Update()
        {
            if (this.isEndGame) return;

            this.CheckMouseDown();
            this.CheckUpdateLine();
            this.CheckMouseUp();
        }

        protected void CheckMouseDown()
        {
            if (!Input.GetMouseButtonDown(0)) return;

            var hits = Physics2D.RaycastAll(this.GetWorldCoordinates(Input.mousePosition), Vector3.forward);

            if (!hits.Any(x => x.collider.gameObject.CompareTag(Tag.CurrenUse.ToString()))) return;

            var hit = hits.FirstOrDefault(x => x.collider.gameObject.CompareTag(Tag.CurrenUse.ToString()));
            this.isDrawing = true;
            // Connect new point by line render
            this.lineCheck.positionCount = 2;
            this.lineCheck.SetPosition(0, hit.collider.transform.position);
            this.lineCheck.SetPosition(1, hit.collider.transform.position);
        }

        private void CheckUpdateLine()
        {
            if (!this.isDrawing) return;
            var currentPosition = this.GetWorldCoordinates(Input.mousePosition);
            this.lineCheck.SetPosition(1, currentPosition);

            // Set color line
            var result = Physics2D.LinecastAll(currentPosition, this.CurrenObject.transform.position);

            if (result.Any(x => x.collider.gameObject.CompareTag(Tag.Used.ToString())
                                || x.collider.gameObject.CompareTag(Tag.Wall.ToString())
                                || (x.collider.gameObject.CompareTag(Tag.Line.ToString())
                                    && Vector2.Distance(x.point, this.CurrenObject.transform.position) > .5f)
                                || (this.oldObject != null ? x.collider.transform == this.oldObject.transform : false)))
            {
                this.SetLineRed();
            }
            else
            {
                var results = Physics2D.LinecastAll(this.CurrenObject.transform.position, currentPosition);
                if (result.Any(x => x.collider.gameObject.CompareTag(Tag.None.ToString())))
                {
                    this.SetLineGreen();
                }
                else
                {
                    this.SetLineGrey();
                }
            }
        }

        private void CheckMouseUp()
        {
            if (!Input.GetMouseButtonUp(0)) return;
            //Clear line check
            this.lineCheck.positionCount = 0;

            if (!this.isDrawing) return;
            this.isDrawing = false;

            if (this.IsRed) return;
            if (this.IsGrey) return;

            //Check if the line is pass through the point
            var currentPosition = this.GetWorldCoordinates(Input.mousePosition);
            var result          = Physics2D.LinecastAll(this.CurrenObject.transform.position, currentPosition);

            var objectToSpread = result.FirstOrDefault(x => x.collider.gameObject.CompareTag(Tag.None.ToString())).collider.gameObject;

            //Action old gameobject before assign new gameobject

            this.oldObject = this.CurrenObject;
            if (this.oldObject.IsWow()) this.oldObject.tag = Tag.Used.ToString();
            else
            {
                this.oldObject.tag = Tag.None.ToString();
            }

            this.oldObject.OnKill();

            //Assign new gameobject
            this.CurrenObject     = objectToSpread.GetComponent<ObjectToSpread>();
            this.CurrenObject.tag = Tag.CurrenUse.ToString();
            this.lineDrawedCollider2D.AddPoint(this.CurrenObject.transform.position);

            //Chat move to new position
            this.chat.MoveDirectionTo(this.CurrenObject.transform.position, this.CurrenObject);

            this.lineStore.positionCount++;
            this.lineStore.SetPosition(this.lineStore.positionCount - 1, objectToSpread.transform.position);
        }

        private Vector3 GetWorldCoordinates(Vector3 screenCoordinates)
        {
            var mousePosition = this.mainCamera.ScreenToWorldPoint(screenCoordinates);
            mousePosition.z = 0;

            return mousePosition;
        }

        protected bool IsRed   => this.isRed;
        protected bool IsGreen => this.isGreen;
        protected bool IsGrey  => this.isGrey;

        protected void SetLineRed()
        {
            this.isRed                = true;
            this.isGreen              = false;
            this.isGrey               = false;
            this.lineCheck.startColor = Color.red;
            this.lineCheck.endColor   = Color.red;
        }

        protected void SetLineGreen()
        {
            this.isGreen              = true;
            this.isGrey               = false;
            this.isRed                = false;
            this.lineCheck.startColor = new Color(0f, 0.5f, 0f);
            this.lineCheck.endColor   = new Color(0f, 0.5f, 0f);
        }

        protected void SetLineGrey()
        {
            this.isGrey               = true;
            this.isRed                = false;
            this.isGreen              = false;
            this.lineCheck.startColor = Color.grey;
            this.lineCheck.endColor   = Color.grey;
        }

        protected async void CheckForWinMiniGame(int CurrentStep)
        {
            if (CurrentStep == this.amountPointNeedFish)
            {
                Debug.LogError("Win");
                this.isEndGame = true;

                await UniTask.Delay(1000);
                await this.screenManager.OpenScreen<SpreadWinPopUpPresenter>();
            }
        }
    }
}