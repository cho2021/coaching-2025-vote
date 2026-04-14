using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

public class BaseClip : PlayableAsset, ITimelineClipAsset
{
    private BasePlayableBehaviour template_base = new BasePlayableBehaviour(); // パラメータ


    public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<BasePlayableBehaviour>.Create(graph, template_base);
    }
}

//#if UNITY_EDITOR
//[CustomEditor(typeof(ObjectControlClip))]
//public class ObjectControlClipEditor : Editor
//{
//    private bool _isOpen = true;


//    ReorderableList gridlist;
//    private void OnEnable()
//    {
//        gridlist = new ReorderableList(
//            serializedObject,
//            serializedObject.FindProperty("template").FindPropertyRelative("gridDatas"))
//        {


//            drawElementCallback = (rect, index, isActive, isFocused) =>
//            {

//                rect.xMin += 10;
//                var grid = gridlist.serializedProperty.GetArrayElementAtIndex(index);
//                EditorGUI.PropertyField(rect, grid, true);
//            },

//            elementHeightCallback = index => {
//                if (gridlist.count > 0)
//                {
//                    return EditorGUI.GetPropertyHeight(
//                    gridlist.serializedProperty.GetArrayElementAtIndex(index)
//                    );


//                }
//                return 10f;
//             },
//            drawHeaderCallback = rect => EditorGUI.LabelField(rect, "gridDatas")
        
//        };
//    }

//    public override void OnInspectorGUI()
//    {
//        //cast target
//        var objectControlClip = target as ObjectControlClip;

        
//        //元のInspector部分を表示
//        //base.OnInspectorGUI();

        
//        //折りたたみUIを表示、現在開いているかを取得
//        bool isOpen = EditorGUILayout.Foldout(_isOpen, ToUpper(nameof(objectControlClip.template)));

//        _isOpen = isOpen;

//        var template = objectControlClip.template;
//        //開いている時はGUI追加
//        if (isOpen)
//        {
//            using (new EditorGUILayout.VerticalScope())
//            {
//                EditorGUILayout.LabelField("コントロールタイプ", EditorStyles.boldLabel);
//                objectControlClip.template.controlType = (ObjectControlPlayableBehaviour.ControlType)EditorGUILayout.EnumPopup(
//                            ToUpper(nameof(objectControlClip.template.controlType)),
//                    objectControlClip.template.controlType);
//                EditorGUILayout.Space();
//                switch (objectControlClip.template.controlType)
//                {
//                    case ObjectControlPlayableBehaviour.ControlType.Generate:
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("生成オブジェクト", EditorStyles.boldLabel);
//                            template.gameObject = (GameObject)EditorGUILayout.ObjectField(
//                                ToUpper(nameof(template.gameObject)),
//                                template.gameObject, typeof(GameObject), true);
//                        }
                        
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("生成タイプ", EditorStyles.boldLabel);
//                            template.generateType = (ObjectControlPlayableBehaviour.GenerateType)EditorGUILayout.EnumPopup(
//                                ToUpper(nameof(template.generateType)),
//                                template.generateType);
//                        }

//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("対象数", EditorStyles.boldLabel);
//                            template.targetType = (ObjectControlPlayableBehaviour.TargetType)EditorGUILayout.EnumPopup(
//                                  ToUpper(nameof(template.targetType)),
//                                  template.targetType);
//                        }
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("親対象オブジェクト", EditorStyles.boldLabel);
//                            template.objectPosition = (ObjectControlPlayableBehaviour.ObjectPosition)EditorGUILayout.EnumPopup(
//                                ToUpper(nameof(template.objectPosition)),
//                                template.objectPosition);
//                        }
//                        switch (template.objectPosition)
//                        {
//                            case ObjectControlPlayableBehaviour.ObjectPosition.Mine:
//                                break;
//                            case ObjectControlPlayableBehaviour.ObjectPosition.Target:
                             

//                                using (new EditorGUILayout.VerticalScope())
//                                {
//                                    EditorGUILayout.LabelField("対象Index", EditorStyles.boldLabel);
//                                    template.TargetIndex = EditorGUILayout.IntField(
//                                        ToUpper(nameof(template.TargetIndex)),
//                                        template.TargetIndex);
//                                }
//                                break;
//                            case ObjectControlPlayableBehaviour.ObjectPosition.Grid:
//                                using (new EditorGUILayout.VerticalScope())
//                                {
//                                    //SerializedProperty serialized = serializedObject.FindProperty("template");
//                                    //var a = serialized.FindPropertyRelative("gridDatas");
//                                    //EditorGUILayout.LabelField("マス位置", EditorStyles.boldLabel);
//                                    //EditorGUILayout.PropertyField(a);

//                                    //serializedObject.ApplyModifiedProperties();

//                                    gridlist.DoLayoutList();
//                                }
//                                break;
//                            case ObjectControlPlayableBehaviour.ObjectPosition.Other:
//                                break;
//                            case ObjectControlPlayableBehaviour.ObjectPosition.Free:
//                                break;
//                        }
                     
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            SerializedProperty serialized = serializedObject.FindProperty("template");
//                            var a = serialized.FindPropertyRelative("controlParamater");
//                            EditorGUILayout.LabelField("コントロールパラメータ", EditorStyles.boldLabel);
//                            EditorGUILayout.PropertyField(a);
//                            //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                            //    ToUpper(nameof(template.objectPosition)),
//                            //    template.objectPosition);

//                        }
//                        //EditorGUILayout.ObjectField(new SerializedProperty(template.gameObject) , )
//                        break;
//                    case ObjectControlPlayableBehaviour.ControlType.Move:

//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("対象数", EditorStyles.boldLabel);
//                            template.targetType = (ObjectControlPlayableBehaviour.TargetType)EditorGUILayout.EnumPopup(
//                                  ToUpper(nameof(template.targetType)),
//                                  template.targetType);
//                        }
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("対象Index", EditorStyles.boldLabel);
//                            template.TargetIndex = EditorGUILayout.IntField(
//                                ToUpper(nameof(template.TargetIndex)),
//                                template.TargetIndex);
//                        }
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            EditorGUILayout.LabelField("対象オブジェクト種類", EditorStyles.boldLabel);
//                            template.objectPosition = (ObjectControlPlayableBehaviour.ObjectPosition)EditorGUILayout.EnumPopup(
//                                ToUpper("TargetObject"),
//                                template.objectPosition);
//                        }
//                        using (new EditorGUILayout.VerticalScope())
//                        {
//                            SerializedProperty serialized = serializedObject.FindProperty("template");
//                            var a = serialized.FindPropertyRelative("controlParamater");
//                            EditorGUILayout.LabelField("コントロールパラメータ", EditorStyles.boldLabel);
//                            EditorGUILayout.PropertyField(a);
//                            //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                            //    ToUpper(nameof(template.objectPosition)),
//                            //    template.objectPosition);

//                        }


//                        break;
//                }//end switch
//            }
//        }
//        //Enum drop down
//        //switch statement for different variables
//        //switch (objectControlClip.moveType)
//        //{
//        //    //AutoMove
//        //    case enumInspector.MoveType.AutoMove:
//        //        objectControlClip.autoMoveDir = EditorGUILayout.Vector3Field("Direction", objectControlClip.autoMoveDir); //Vector3 example
//        //        objectControlClip.autoMoveSpeed = EditorGUILayout.FloatField("Speed", objectControlClip.autoMoveSpeed); //float example
//        //        break;
//        //    //waypoint
//        //    case enumInspector.MoveType.Waypoints:
//        //        objectControlClip.loopAtEnd = EditorGUILayout.Toggle("Loop", objectControlClip.loopAtEnd);//bool example
//        //                                                                                    //array example
//        //        SerializedProperty waypointsProperty = serializedObject.FindProperty("waypoints"); //get array as Serialized Property
//        //        EditorGUI.BeginChangeCheck(); //Check if the array inspector is dropped down
//        //        EditorGUILayout.PropertyField(waypointsProperty, true); //array example (works with any Serialized property)
//        //        if (EditorGUI.EndChangeCheck()) //End Array inspector dropped down
//        //            serializedObject.ApplyModifiedProperties();
//        //        break;
//        //}//end switch

//        if (EditorGUI.EndChangeCheck()) //End Array inspector dropped down
//            serializedObject.ApplyModifiedProperties();
//    }

//    public static string ToUpper(string str, int no = 0)
//    {
//        if (no > str.Length)
//        {
//            return str;
//        }

//        var _array = str.ToCharArray();
//        var up = char.ToUpper(_array[no]);
//        _array[no] = up;
//        return new string(_array);
//    }

//}//end inspectorclass
//#endif