namespace TheOneStudio.HyperCasual.GamePlay.MiniGame.Macarong
{
    using System;
    using SoftBody2D.Base.Drag;
    using SoftBody2D.Base.Utils;
    using UnityEngine;

    public class DragController : MonoBehaviour
    {
        
        #region Cache

        private Camera      mainCamera;
        private int         layerMask;
        private Rigidbody2D connectRgBody;
        private DragObject  dragObject;

        #endregion
        private void Update()
        {
            if (InputStatus.Down)
            {
                if (!this.TryGetDragObject(out this.connectRgBody)) return;
                this.dragObject.OnConnect();
            }

            if (this.connectRgBody == null) return;
            if (InputStatus.Hold)
            {
                this.dragObject.OnDrag();
            }

            if (InputStatus.Up)
            {
                this.dragObject.OnDisconnect();
                this.dragObject    = null;
                this.connectRgBody = null;
            }
        }
        
        
        private Vector2 WorldMousePos
        {
            get
            {
                var pos = this.mainCamera.ScreenToWorldPoint(Input.mousePosition);
                return new Vector2(pos.x, pos.y);
            }
        }

        private bool TryGetDragObject(out Rigidbody2D rigidbody2D)
        {
            rigidbody2D = null;
            var ray = this.mainCamera.ScreenPointToRay(Input.mousePosition);
            var hit = Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity, this.layerMask);
            if (!hit) return false;

            if (!hit.rigidbody.TryGetComponent(out this.dragObject)) return false;

            rigidbody2D = this.dragObject.GetRigidBody(this.WorldMousePos);
            if (rigidbody2D != null) return true;

            Debug.LogError($"RigidBody is Null on object: {rigidbody2D.gameObject.name}");
            return false;
        }
    }
}