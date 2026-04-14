using Cinemachine;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;


#if UNITY_EDITOR
using UnityEditor;
#endif
public class CinemachineControlClip : BaseClip
{
    public CinemachineControlPlayableBehaviour template = new CinemachineControlPlayableBehaviour(); // パラメータ

    //public ExposedReference<CinemachineVirtualCameraBase> VirtualCamera;
    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<CinemachineControlPlayableBehaviour>.Create(graph, template);
    }
}
//#if UNITY_EDITOR
//[CustomEditor(typeof(CinemachineControlClip))]
//public class CinemachineControlClipEditor : Editor
//{
//    private bool _isOpen = true;

//    public override void OnInspectorGUI()
//    {
//        //cast target
//        var cinemachinetControlClip = target as CinemachineControlClip;


//        //元のInspector部分を表示
//        //base.OnInspectorGUI();


//        //折りたたみUIを表示、現在開いているかを取得
//        bool isOpen = EditorGUILayout.Foldout(_isOpen, ToUpper(nameof(cinemachinetControlClip.template)));

//        _isOpen = isOpen;

//        var template = cinemachinetControlClip.template;
//        //開いている時はGUI追加
//        if (isOpen)
//        {

//            using (new EditorGUILayout.VerticalScope())
//            {
//                EditorGUILayout.LabelField("Folow対象数(ループ用)", EditorStyles.boldLabel);
//                template.targetMultiType = (CinemachineControlPlayableBehaviour.TargetMultiType)EditorGUILayout.EnumPopup(
//                      ToUpper(nameof(template.targetMultiType)),
//                      template.targetMultiType);
//            }

//            using (new EditorGUILayout.VerticalScope())
//            {
//                EditorGUILayout.LabelField("対象Index", EditorStyles.boldLabel);
//                template.CameraIndex = EditorGUILayout.IntField(
//                    ToUpper(nameof(template.CameraIndex)),
//                    template.CameraIndex);
//            }
//            using (new EditorGUILayout.VerticalScope())
//            {
//                EditorGUILayout.LabelField("カメラタイプ", EditorStyles.boldLabel);
//                template.cameraType = (CinemachineControlPlayableBehaviour.CameraType)EditorGUILayout.EnumPopup(
//                      ToUpper(nameof(template.cameraType)),
//                      template.cameraType);
//            }
//            using (new EditorGUILayout.VerticalScope())
//            {
//                using (new EditorGUILayout.VerticalScope())
//                {
//                    EditorGUILayout.LabelField("Position", EditorStyles.boldLabel);
//                    template.Position = EditorGUILayout.Vector3Field(
//                          ToUpper(nameof(template.Position)),
//                          template.Position);
//                }
//                using (new EditorGUILayout.VerticalScope())
//                {
//                    EditorGUILayout.LabelField("Rotation", EditorStyles.boldLabel);
//                    template.Rotation = EditorGUILayout.Vector3Field(
//                          ToUpper(nameof(template.Rotation)),
//                          template.Rotation);
//                }
//                using (new EditorGUILayout.VerticalScope())
//                {
//                    EditorGUILayout.LabelField("MovedPosition", EditorStyles.boldLabel);
//                    template.MovedPosition = EditorGUILayout.Vector3Field(
//                          ToUpper(nameof(template.MovedPosition)),
//                          template.MovedPosition);
//                }
//                using (new EditorGUILayout.VerticalScope())
//                {
//                    EditorGUILayout.LabelField("MovedRotation", EditorStyles.boldLabel);
//                    template.MovedRotation = EditorGUILayout.Vector3Field(
//                          ToUpper(nameof(template.MovedRotation)),
//                          template.MovedRotation);
//                }
//            }

//            using (new EditorGUILayout.VerticalScope())
//            {
//                SerializedProperty serialized = serializedObject.FindProperty("template");
//                var a = serialized.FindPropertyRelative("cinemachineBrainParamater");
//                EditorGUILayout.LabelField("cinemachineBrainParamater", EditorStyles.boldLabel);
//                EditorGUILayout.PropertyField(a);
//                //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                //    ToUpper(nameof(template.objectPosition)),
//                //    template.objectPosition);

//            }
//            using (new EditorGUILayout.VerticalScope())
//            {
//                EditorGUILayout.LabelField("コントロールタイプ", EditorStyles.boldLabel);
//                cinemachinetControlClip.template.targetType = (BasePlayableBehaviour.ObjectPosition)EditorGUILayout.EnumPopup(
//                            ToUpper(nameof(BasePlayableBehaviour.ObjectPosition)),
//                    cinemachinetControlClip.template.targetType);
//                EditorGUILayout.Space();
//                //switch (cinemachinetControlClip.template.controlType)
//                //{
//                //    case ObjectControlPlayableBehaivour.ControlType.Generate:
//                //        using (new EditorGUILayout.VerticalScope())
//                //        {
//                //            EditorGUILayout.LabelField("生成オブジェクト", EditorStyles.boldLabel);
//                //            template.gameObject = (GameObject)EditorGUILayout.ObjectField(
//                //                ToUpper(nameof(template.gameObject)),
//                //                template.gameObject, typeof(GameObject), true);
//                //        }
//                //        using (new EditorGUILayout.VerticalScope())
//                //        {
//                //            EditorGUILayout.LabelField("Look対象数(ループ用)", EditorStyles.boldLabel);
//                //            template.targetMultiType = (BasePlayableBehaviour.TargetMultiType)EditorGUILayout.EnumPopup(
//                //                  ToUpper(nameof(template.targetType)),
//                //                  template.targetMultiType);
//                //        }

//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                EditorGUILayout.LabelField("生成タイプ", EditorStyles.boldLabel);
//                //                template.generateType = (ObjectControlPlayableBehaivour.GenerateType)EditorGUILayout.EnumPopup(
//                //                    ToUpper(nameof(template.generateType)),
//                //                    template.generateType);
//                //            }
//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                EditorGUILayout.LabelField("親対象オブジェクト", EditorStyles.boldLabel);
//                //                template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                //                    ToUpper(nameof(template.objectPosition)),
//                //                    template.objectPosition);
//                //            }
//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                SerializedProperty serialized = serializedObject.FindProperty("template");
//                //                var a = serialized.FindPropertyRelative("controlParamater");
//                //                EditorGUILayout.LabelField("コントロールパラメータ", EditorStyles.boldLabel);
//                //                EditorGUILayout.PropertyField(a);
//                //                //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                //                //    ToUpper(nameof(template.objectPosition)),
//                //                //    template.objectPosition);

//                //            }
//                //            //EditorGUILayout.ObjectField(new SerializedProperty(template.gameObject) , )
//                //            break;
//                //        case ObjectControlPlayableBehaivour.ControlType.Move:

//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                EditorGUILayout.LabelField("対象数", EditorStyles.boldLabel);
//                //                template.targetType = (ObjectControlPlayableBehaivour.TargetType)EditorGUILayout.EnumPopup(
//                //                      ToUpper(nameof(template.targetType)),
//                //                      template.targetType);
//                //            }
//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                EditorGUILayout.LabelField("対象Index", EditorStyles.boldLabel);
//                //                template.TargetIndex = EditorGUILayout.IntField(
//                //                    ToUpper(nameof(template.TargetIndex)),
//                //                    template.TargetIndex);
//                //            }
//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                EditorGUILayout.LabelField("対象オブジェクト種類", EditorStyles.boldLabel);
//                //                template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                //                    ToUpper("TargetObject"),
//                //                    template.objectPosition);
//                //            }
//                //            using (new EditorGUILayout.VerticalScope())
//                //            {
//                //                SerializedProperty serialized = serializedObject.FindProperty("template");
//                //                var a = serialized.FindPropertyRelative("controlParamater");
//                //                EditorGUILayout.LabelField("コントロールパラメータ", EditorStyles.boldLabel);
//                //                EditorGUILayout.PropertyField(a);
//                //                //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
//                //                //    ToUpper(nameof(template.objectPosition)),
//                //                //    template.objectPosition);

//                //            }


//                //            break;
//                //    }//end switch
//                //}
//            }
//            //Enum drop down
//            //switch statement for different variables
//            //switch (objectControlClip.moveType)
//            //{
//            //    //AutoMove
//            //    case enumInspector.MoveType.AutoMove:
//            //        objectControlClip.autoMoveDir = EditorGUILayout.Vector3Field("Direction", objectControlClip.autoMoveDir); //Vector3 example
//            //        objectControlClip.autoMoveSpeed = EditorGUILayout.FloatField("Speed", objectControlClip.autoMoveSpeed); //float example
//            //        break;
//            //    //waypoint
//            //    case enumInspector.MoveType.Waypoints:
//            //        objectControlClip.loopAtEnd = EditorGUILayout.Toggle("Loop", objectControlClip.loopAtEnd);//bool example
//            //                                                                                    //array example
//            //        SerializedProperty waypointsProperty = serializedObject.FindProperty("waypoints"); //get array as Serialized Property
//            //        EditorGUI.BeginChangeCheck(); //Check if the array inspector is dropped down
//            //        EditorGUILayout.PropertyField(waypointsProperty, true); //array example (works with any Serialized property)
//            //        if (EditorGUI.EndChangeCheck()) //End Array inspector dropped down
//            //            serializedObject.ApplyModifiedProperties();
//            //        break;
//        }//end switch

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