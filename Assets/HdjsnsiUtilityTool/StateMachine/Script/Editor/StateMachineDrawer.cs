#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Hdjsnsi.StateMachine.Editor
{
    [CustomPropertyDrawer(typeof(StateMachine<>), true)]
    public class StateMachineDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            object target = fieldInfo.GetValue(property.serializedObject.targetObject);

            string stateName = "Uninitialized";

            if (target != null)
            {
                var smType = target.GetType();
                var currentStateProp = smType.GetProperty("CurrentState");
                var currentState = currentStateProp?.GetValue(target, null);

                if (currentState != null)
                    stateName = currentState.GetType().Name;
            }

            label.text = "Current State";
            EditorGUI.LabelField(position, label.text, stateName);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}
#endif

