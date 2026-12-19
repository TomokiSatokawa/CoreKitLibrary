#if UNITY_EDITOR
using System.Collections.Generic;
using CoreKit.Sound;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace CoreKit.Editor
{
    /// <summary>
    /// SoundDatabaseのInspectorを拡張し、ClipData(SerializeReference)をReorderableListで表示する
    /// </summary>
    [CustomEditor(typeof(SoundDatabase))]
    public class SoundDatabaseEditor : UnityEditor.Editor
    {
        private SerializedProperty _clipDatas;
        private ReorderableList _clipList;

        private void OnEnable()
        {
            _clipDatas = serializedObject.FindProperty("_clipDatas");
            _clipList = CreateList(_clipDatas);
            Selection.selectionChanged += Repaint;
        }

        private void OnDisable()
        {
            Selection.selectionChanged -= Repaint;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            _clipList.DoLayoutList();

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// SerializeReference配列用のReorderableListを作成する。
        /// 要素の描画はPropertyFieldに任せ、型選択UIとサブクラスのフィールドを自動表示する
        /// </summary>
        /// <param name="property">配列のSerializedProperty</param>
        private ReorderableList CreateList(SerializedProperty property)
        {
            var list = new ReorderableList(serializedObject, property, true, true, true, true);

            list.drawHeaderCallback = rect =>
            {
                EditorGUI.LabelField(rect, property.displayName);
            };

            // 要素の中身(サブクラスごとに異なる)に応じて高さを変える
            list.elementHeightCallback = index =>
            {
                SerializedProperty element = property.GetArrayElementAtIndex(index);
                float height = EditorGUI.GetPropertyHeight(element, true)
                               + EditorGUIUtility.standardVerticalSpacing * 2;

                if (element.managedReferenceValue is RandomClipData)
                    height += GetBatchAddControlsHeight();

                return height;
            };

            list.drawElementCallback = (rect, index, active, focused) =>
            {
                SerializedProperty element = property.GetArrayElementAtIndex(index);

                rect.y += EditorGUIUtility.standardVerticalSpacing;
                float propertyHeight = EditorGUI.GetPropertyHeight(element, true);
                rect.height = propertyHeight;

                // SubclassSelectorのドロワーが型選択と子プロパティを描画する
                EditorGUI.PropertyField(rect, element, true);

                if (element.managedReferenceValue is RandomClipData)
                {
                    rect.y += propertyHeight + EditorGUIUtility.standardVerticalSpacing;
                    DrawBatchAddControls(rect, element);
                }
            };

            // SerializeReferenceは追加時に直前の要素と参照が共有されてしまうため、nullにリセットする
            list.onAddCallback = l =>
            {
                int index = property.arraySize;
                property.arraySize++;
                property.GetArrayElementAtIndex(index).managedReferenceValue = null;
                l.index = index;
            };

            return list;
        }

        private static float GetBatchAddControlsHeight()
        {
            return EditorGUIUtility.singleLineHeight * 2
                   + EditorGUIUtility.standardVerticalSpacing * 2;
        }

        private static void DrawBatchAddControls(Rect position, SerializedProperty clipData)
        {
            Rect buttonRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight);

            AudioClip[] selectedClips = GetAudioClips(Selection.objects);
            using (new EditorGUI.DisabledScope(selectedClips.Length == 0))
            {
                string buttonLabel = selectedClips.Length == 0
                    ? "Add Selected Clips"
                    : $"Add Selected Clips ({selectedClips.Length})";

                if (GUI.Button(buttonRect, buttonLabel))
                    AddClips(clipData, selectedClips);
            }

            Rect dropRect = new Rect(
                position.x,
                buttonRect.yMax + EditorGUIUtility.standardVerticalSpacing,
                position.width,
                EditorGUIUtility.singleLineHeight);

            GUI.Box(dropRect, "Drop AudioClips here to add", EditorStyles.helpBox);
            HandleClipDrop(dropRect, clipData);
        }

        private static void HandleClipDrop(Rect dropRect, SerializedProperty clipData)
        {
            Event currentEvent = Event.current;
            if (!dropRect.Contains(currentEvent.mousePosition))
                return;

            AudioClip[] draggedClips = GetAudioClips(DragAndDrop.objectReferences);
            if (draggedClips.Length == 0)
                return;

            if (currentEvent.type == EventType.DragUpdated)
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                currentEvent.Use();
            }
            else if (currentEvent.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                AddClips(clipData, draggedClips);
                currentEvent.Use();
            }
        }

        private static AudioClip[] GetAudioClips(Object[] objects)
        {
            var clips = new List<AudioClip>();

            foreach (Object obj in objects)
            {
                if (obj is AudioClip clip && AssetDatabase.Contains(clip))
                    clips.Add(clip);
            }

            return clips.ToArray();
        }

        private static void AddClips(SerializedProperty clipData, AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
                return;

            SerializedProperty entries = clipData.FindPropertyRelative("_clipEntry");
            if (entries == null || !entries.isArray)
                return;

            int firstNewIndex = entries.arraySize;
            entries.arraySize += clips.Length;

            for (int i = 0; i < clips.Length; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(firstNewIndex + i);
                entry.FindPropertyRelative("_clip").objectReferenceValue = clips[i];
                entry.FindPropertyRelative("_volume").floatValue = 1f;
                entry.FindPropertyRelative("_weight").floatValue = 1f;
            }
        }
    }
}
#endif