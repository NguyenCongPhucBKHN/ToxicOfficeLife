namespace TheOneStudio.HyperCasual.GamePlay.Tutorial.Minigame
{
    using System;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class JoystickTut : MonoBehaviour,IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.LogError("Click Joystick");
        }
    }
}