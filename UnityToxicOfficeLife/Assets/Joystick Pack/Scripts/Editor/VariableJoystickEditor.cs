#if UNITY_EDITOR


using UnityEditor;
using UnityEngine;

namespace Joystick_Pack.Scripts.Editor
{
    using Joystick_Pack.Scripts.Joysticks;

    [CustomEditor(typeof(VariableJoystick))]
    public class VariableJoystickEditor : JoystickEditor
    {
        private SerializedProperty moveThreshold;
        private SerializedProperty joystickType;

        protected override void OnEnable()
        {
            base.OnEnable();
            this.moveThreshold = this.serializedObject.FindProperty("moveThreshold");
            this.joystickType  = this.serializedObject.FindProperty("joystickType");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (this.background != null)
            {
                RectTransform backgroundRect = (RectTransform)this.background.objectReferenceValue;
                backgroundRect.pivot = this.center;
            }
        }

        protected override void DrawValues()
        {
            base.DrawValues();
            EditorGUILayout.PropertyField(this.moveThreshold, new GUIContent("Move Threshold", "The distance away from the center input has to be before the joystick begins to move."));
            EditorGUILayout.PropertyField(this.joystickType, new GUIContent("Joystick Type", "The type of joystick the variable joystick is current using."));
        }
    }
}
#endif
