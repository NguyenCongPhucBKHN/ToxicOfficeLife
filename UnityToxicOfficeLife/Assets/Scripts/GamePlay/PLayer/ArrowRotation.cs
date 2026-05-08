namespace TheOneStudio.HyperCasual.GamePlay.PLayer
{
    using System;
    using System.Collections.Generic;
    using TheOneStudio.HyperCasual.Signal;
    using UnityEngine;
    using Zenject;

    public class ArrowRotation : MonoBehaviour
    {
        protected List<Transform> listTargets = new List<Transform>(); // Tham chiếu tới target
        protected Transform       targetFinal; // Tham chiếu tới target cuối cùng

        private SpriteRenderer sprite;

        #region Inject

        [Inject] SignalBus signalBus;

        #endregion

        private void Awake()
        {
            this.signalBus.Subscribe<AddTargetArrowSignal>(AddPointToListTarget);
            this.signalBus.Subscribe<RemoveTargetArrowSignal>(RemovePointFromListTarget);

            this.sprite = this.GetComponent<SpriteRenderer>();
        }

        private void OnDestroy()
        {
            this.signalBus.Unsubscribe<AddTargetArrowSignal>(AddPointToListTarget);
            this.signalBus.Unsubscribe<RemoveTargetArrowSignal>(RemovePointFromListTarget);
        }

        void Update()
        {
            if (!this.FindTargetFinal()) return;
            this.HandlerRotateArrow();
        }

        protected void HandlerRotateArrow()
        {
            Vector3    vectorToTarget = this.targetFinal.transform.position - transform.position;
            float      angle          = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg;
            Quaternion q              = Quaternion.AngleAxis(angle, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 12f);

            //Set active for arrow
            if (Vector2.Distance(transform.position, this.targetFinal.position) < 2f)
                this.sprite.enabled = false;
            else
                this.sprite.enabled = true;
        }

        protected bool FindTargetFinal()
        {
            if (this.listTargets.Count == 0) return false;
            // Find target final so that distance from player to target final is minimum from list target
            float minDistance = float.MaxValue;
            foreach (var target in this.listTargets)
            {
                float distance = Vector2.Distance(this.transform.position, target.position);
                if (distance < minDistance)
                {
                    minDistance      = distance;
                    this.targetFinal = target;
                }
            }

            return true;
        }

        protected void AddPointToListTarget(AddTargetArrowSignal signal)
        {
            var target = signal.TargetPosition;

            //if exxit target position in list then return
            if (this.listTargets.Contains(target)) return;
            this.listTargets.Add(target);
        }

        protected void RemovePointFromListTarget(RemoveTargetArrowSignal signal)
        {
            var target = signal.removeTargetPosition;

            if (!this.listTargets.Contains(target)) return;
            this.listTargets.Remove(target);
        }

        public void SetTargetFinal(Transform trans)
        {
            this.listTargets.Clear();
            this.listTargets.Add(trans);
            this.targetFinal = trans;
        }
    }
}