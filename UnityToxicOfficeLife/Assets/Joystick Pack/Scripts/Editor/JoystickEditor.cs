#if UNITY_EDITOR


using UnityEditor;
using UnityEngine;

namespace Joystick_Pack.Scripts.Editor
{
    [CustomEditor(typeof(Joystick), true)]
    public class JoystickEditor : UnityEditor.Editor
    {
        private   SerializedProperty handleRange;
        private   SerializedProperty deadZone;
        private   SerializedProperty axisOptions;
        private   SerializedProperty snapX;
        private   SerializedProperty snapY;
        protected SerializedProperty background;
        private   SerializedProperty handle;

        protected Vector2 center = new Vector2(0.5f, 0.5f);

        protected virtual void OnEnable()
        {
            this.handleRange = this.serializedObject.FindProperty("handleRange");
            this.deadZone    = this.serializedObject.FindProperty("deadZone");
            this.axisOptions = this.serializedObject.FindProperty("axisOptions");
            this.snapX       = this.serializedObject.FindProperty("snapX");
            this.snapY       = this.serializedObject.FindProperty("snapY");
            this.background  = this.serializedObject.FindProperty("background");
            this.handle      = this.serializedObject.FindProperty("handle");
        }

        public override void OnInspectorGUI()
        {
            this.serializedObject.Update();

            this.DrawValues();
            EditorGUILayout.Space();
            this.DrawComponents();

            this.serializedObject.ApplyModifiedProperties();

            if(this.handle != null)
            {
                RectTransform handleRect = (RectTransform)this.handle.objectReferenceValue;
                handleRect.anchorMax        = this.center;
                handleRect.anchorMin        = this.center;
                handleRect.pivot            = this.center;
                handleRect.anchoredPosition = Vector2.zero;
            }
        }

        protected virtual void DrawValues()
        {
            EditorGUILayout.PropertyField(this.handleRange, new GUIContent("Handle Range", "The distance the visual handle can move from the center of the joystick."));
            EditorGUILayout.PropertyField(this.deadZone, new GUIContent("Dead Zone", "The distance away from the center input has to be before registering."));
            EditorGUILayout.PropertyField(this.axisOptions, new GUIContent("Axis Options", "Which axes the joystick uses."));
            EditorGUILayout.PropertyField(this.snapX, new GUIContent("Snap X", "Snap the horizontal input to a whole value."));
            EditorGUILayout.PropertyField(this.snapY, new GUIContent("Snap Y", "Snap the vertical input to a whole value."));
        }

        protected virtual void DrawComponents()
        {
            EditorGUILayout.ObjectField(this.background, new GUIContent("Background", "The background's RectTransform component."));
            EditorGUILayout.ObjectField(this.handle, new GUIContent("Handle", "The handle's RectTransform component."));
        }
    }
}
#endif
