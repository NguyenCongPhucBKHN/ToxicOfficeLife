#if UNITY_EDITOR


using UnityEditor;
using UnityEngine;

namespace Joystick_Pack.Scripts.Editor
{
    using Joystick_Pack.Scripts.Joysticks;

    [CustomEditor(typeof(DynamicJoystick))]
    public class DynamicJoystickEditor : JoystickEditor
    {
        private SerializedProperty moveThreshold;

        protected override void OnEnable()
        {
            base.OnEnable();
            this.moveThreshold = this.serializedObject.FindProperty("moveThreshold");
        }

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

        protected override void DrawValues()
        {
            base.DrawValues();
            EditorGUILayout.PropertyField(this.moveThreshold, new GUIContent("Move Threshold", "The distance away from the center input has to be before the joystick begins to move."));
        }
    }
}
#endif

