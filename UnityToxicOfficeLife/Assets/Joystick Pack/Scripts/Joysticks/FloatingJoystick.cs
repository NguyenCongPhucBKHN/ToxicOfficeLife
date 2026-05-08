using UnityEngine.EventSystems;

namespace Joystick_Pack.Scripts.Joysticks
{
    public class FloatingJoystick : Joystick
    {
        protected override void Start()
        {
            base.Start();
            this.background.gameObject.SetActive(false);
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            this.background.anchoredPosition = this.ScreenPointToAnchoredPosition(eventData.position);
            this.background.gameObject.SetActive(true);
            base.OnPointerDown(eventData);
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            this.background.gameObject.SetActive(false);
            base.OnPointerUp(eventData);
        }
    }
}