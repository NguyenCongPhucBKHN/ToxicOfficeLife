namespace TheOneStudio.HyperCasual.GamePlay.PLayer
{
    using System;
    using Joystick_Pack.Scripts.Joysticks;
    using TheOneStudio.HyperCasual.Models;
    using TheOneStudio.HyperCasual.Signal.Player;
    using UnityEngine;
    using Zenject;

    public class PlayerMovement : MonoBehaviour
    {
        protected Rigidbody2D rb;
        protected float       moveSpeed { get; set; } = 4f;
        
        
        [Inject]         UserLocalDataController userLocalDataController;
        [Inject] private SignalBus               signalBus;

        [SerializeField] protected VariableJoystick joystick = null;

        private void Awake()
        {
            this.rb = this.GetComponentInParent<Rigidbody2D>(); 
            this.GetCurrentSpeed();
            this.signalBus.Subscribe<UpgradeSpeedSignal>(this.GetCurrentSpeed);
        }

        private void Start() { }

        private void OnDestroy()
        {
            this.signalBus.Unsubscribe<UpgradeSpeedSignal>(this.GetCurrentSpeed);
        }

        private void Update() { this.Move(new Vector2(this.joystick.Direction.x, this.joystick.Direction.y)); }

        protected void Move(Vector2 direction)
        {
            var        move       = direction * this.moveSpeed;
           this.rb.velocity = new Vector2(move.x, move.y);
        }

        public void GetCurrentSpeed()
        {
            this.moveSpeed = this.userLocalDataController.CurrentSpeed;
        }
    }
}