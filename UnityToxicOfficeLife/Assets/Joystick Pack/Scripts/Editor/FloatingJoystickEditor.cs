#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace Joystick_Pack.Scripts.Editor
{
    using Joystick_Pack.Scripts.Joysticks;

    [CustomEditor(typeof(FloatingJoystick))]
    public class FloatingJoystickEditor : JoystickEditor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (this.background != null)
            {
                RectTransform backgroundRect = (RectTransform)this.background.objectReferenceValue;
                backgroundRect.anchorMax = Vector2.zero;
                backgroundRect.anchorMin = Vector2.zero;
                backgroundRect.pivot     = this.center;
            }
        }
    }
}
#endif
