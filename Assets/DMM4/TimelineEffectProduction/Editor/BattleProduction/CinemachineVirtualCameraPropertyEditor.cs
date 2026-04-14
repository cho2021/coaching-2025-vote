using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static CinemachineControlPlayableBehaviour;

[CustomEditor(typeof(CinemachineControlClip))]//拡張するクラスを指定
public class CinemachineControlClipEditor : Editor
{
    private bool _isOpen = true;

    public override void OnInspectorGUI()
    {
        //cast target
        var cinemachinetControlClip = target as CinemachineControlClip;




        //折りたたみUIを表示、現在開いているかを取得
        bool isOpen = EditorGUILayout.Foldout(_isOpen, ToUpper(nameof(cinemachinetControlClip.template)));

        _isOpen = isOpen;

        var template = cinemachinetControlClip.template;
        //開いている時はGUI追加
        if (isOpen)
        {

            using (new EditorGUILayout.VerticalScope())
            {
                EditorGUILayout.LabelField("Folow対象数(ループ用)", EditorStyles.boldLabel);
                template.targetMultiType = (CinemachineControlPlayableBehaviour.TargetMultiType)EditorGUILayout.EnumPopup(
                      ToUpper(nameof(template.targetMultiType)),
                      template.targetMultiType);
            }

            using (new EditorGUILayout.VerticalScope())
            {
                EditorGUILayout.LabelField("対象Index", EditorStyles.boldLabel);
                template.CameraIndex = EditorGUILayout.IntField(
                    ToUpper(nameof(template.CameraIndex)),
                    template.CameraIndex);
            }
            using (new EditorGUILayout.VerticalScope())
            {
                EditorGUILayout.LabelField("カメラタイプ", EditorStyles.boldLabel);
                template.cameraType = (CinemachineControlPlayableBehaviour.CameraType)EditorGUILayout.EnumPopup(
                      ToUpper(nameof(template.cameraType)),
                      template.cameraType);
            }
            using (new EditorGUILayout.VerticalScope())
            {
                using (new EditorGUILayout.VerticalScope())
                {
                     EditorGUILayout.LabelField("座標固定", EditorStyles.boldLabel);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.Label("x");
                        template.fixedPosFlag.x = EditorGUILayout.Toggle(template.fixedPosFlag.x
                              );
                        GUILayout.Label("y");
                        template.fixedPosFlag.y = EditorGUILayout.Toggle(
                         template.fixedPosFlag.y);
                        GUILayout.Label("z");
                        template.fixedPosFlag.z = EditorGUILayout.Toggle(
                         template.fixedPosFlag.z);
                    }
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("Position", EditorStyles.boldLabel);
                    template.Position = EditorGUILayout.Vector3Field(
                          ToUpper(nameof(template.Position)),
                          template.Position);
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("Rotation", EditorStyles.boldLabel);
                    template.Rotation = EditorGUILayout.Vector3Field(
                          ToUpper(nameof(template.Rotation)),
                          template.Rotation);
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("MovedPosition", EditorStyles.boldLabel);
                    template.MovedPosition = EditorGUILayout.Vector3Field(
                          ToUpper(nameof(template.MovedPosition)),
                          template.MovedPosition);
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("MovedRotation", EditorStyles.boldLabel);
                    template.MovedRotation = EditorGUILayout.Vector3Field(
                          ToUpper(nameof(template.MovedRotation)),
                          template.MovedRotation);
                }
            }

            using (new EditorGUILayout.VerticalScope())
            {
                SerializedProperty serialized = serializedObject.FindProperty("template");
                var a = serialized.FindPropertyRelative("cinemachineBrainParamater");
                EditorGUILayout.PropertyField(a);
                //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
                //    ToUpper(nameof(template.objectPosition)),
                //    template.objectPosition);

            }
                EditorGUILayout.LabelField("cinemachineVirtualCameraProperty", EditorStyles.boldLabel);
            
            using (new EditorGUILayout.VerticalScope())
            {
                var prooerty = template.cinemachineVirtualCameraProperty;
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("m_LookAt", EditorStyles.boldLabel);
                    prooerty.m_LookAt = (Transform)EditorGUILayout.ObjectField(
                          ToUpper(nameof(prooerty.m_LookAt)),
                          prooerty.m_LookAt,
                            typeof(Transform),
                            true
                          );
                }

                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("m_Follow", EditorStyles.boldLabel);
                    prooerty.m_Follow = (Transform)EditorGUILayout.ObjectField(
                          ToUpper(nameof(prooerty.m_Follow)),
                          prooerty.m_Follow,
                            typeof(Transform),
                            true
                          );
                }

                using (new EditorGUILayout.VerticalScope())
                {
                    SerializedProperty serialized = serializedObject.FindProperty("template");
                    var a = serialized.FindPropertyRelative("cinemachineVirtualCameraProperty");
                    var b = a.FindPropertyRelative("m_Lens");
                    EditorGUILayout.PropertyField(b);
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    SerializedProperty serialized = serializedObject.FindProperty("template");
                    var a = serialized.FindPropertyRelative("cinemachineVirtualCameraProperty");
                    var b = a.FindPropertyRelative("m_Transitions");
                    EditorGUILayout.PropertyField(b);
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    SerializedProperty serialized = serializedObject.FindProperty("template");
                    var a = serialized.FindPropertyRelative("cinemachineVirtualCameraProperty");
                    var b = a.FindPropertyRelative("m_Transitions");
                    EditorGUILayout.PropertyField(b); 
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("m_Priority", EditorStyles.boldLabel);
                    prooerty.m_Priority = EditorGUILayout.IntField(
                          ToUpper(nameof(prooerty.m_Priority)),
                          prooerty.m_Priority);
                }
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("body", EditorStyles.boldLabel);
                    prooerty.body = (CinemachineVirtualCameraProperty.BodyType)EditorGUILayout.EnumPopup(
                          ToUpper(nameof(prooerty.body)),
                          prooerty.body);
                }
                EditorGUILayout.Space();
                switch (prooerty.body)
                {
                    case CinemachineVirtualCameraProperty.BodyType.DoNothing:
                        break;
                    case CinemachineVirtualCameraProperty.BodyType.Cinemachine3rdPersonFollow:

                        using (new EditorGUILayout.VerticalScope())
                        {
                            SerializedProperty serialized = serializedObject.FindProperty("template");
                            var a = serialized.FindPropertyRelative("cinemachineVirtualCameraProperty");
                            var b = a.FindPropertyRelative("cinemachine3rdPersonFollow");
                            EditorGUILayout.PropertyField(b);
                        }
                        break;
                    case CinemachineVirtualCameraProperty.BodyType.CinemachineFramingTransposer:
                        using (new EditorGUILayout.VerticalScope())
                        {
                            SerializedProperty serialized = serializedObject.FindProperty("template");
                            var a = serialized.FindPropertyRelative("cinemachineVirtualCameraProperty");
                            var b = a.FindPropertyRelative("cinemachineFramingTransposer");
                            EditorGUILayout.PropertyField(b);
                        }
                        break;
                    case CinemachineVirtualCameraProperty.BodyType.CinemachineHardLockToTarget:
                        break;
                    case CinemachineVirtualCameraProperty.BodyType.CinemachineOrbitalTransposer:
                        break;
                    case CinemachineVirtualCameraProperty.BodyType.CinemachineTrackedDolly:
                        break;
                    case CinemachineVirtualCameraProperty.BodyType.CinemachineTransposer:
                        break;
                }


                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("aim", EditorStyles.boldLabel);
                    prooerty.aim = (CinemachineVirtualCameraProperty.AimType)EditorGUILayout.EnumPopup(
                          ToUpper(nameof(prooerty.aim)),
                          prooerty.aim);
                }
                EditorGUILayout.Space();
                switch (prooerty.aim)
                {
                    case CinemachineVirtualCameraProperty.AimType.DoNothing:
                        break;
                    case CinemachineVirtualCameraProperty.AimType.CinemachineComposer:
                        using (new EditorGUILayout.VerticalScope())
                        {
                            SerializedProperty serialized = serializedObject.FindProperty("template");
                            var a = serialized.FindPropertyRelative("cinemachineVirtualCameraProperty");
                            var b = a.FindPropertyRelative("cinemachineComposer");
                            EditorGUILayout.PropertyField(b);
                        }
                        break; 
                    case CinemachineVirtualCameraProperty.AimType.CinemachineGroupComposer:
                        break;
                    case CinemachineVirtualCameraProperty.AimType.CinemachineHardLookAt:
                        break;
                    case CinemachineVirtualCameraProperty.AimType.CinemachinePOV:
                        break;
                    case CinemachineVirtualCameraProperty.AimType.CinemachineSameAsFollowTarget:
                        break;
                }
            }
            using (new EditorGUILayout.VerticalScope())
            {
                EditorGUILayout.LabelField("コントロールタイプ", EditorStyles.boldLabel);
                cinemachinetControlClip.template.targetType = (BasePlayableBehaviour.ObjectPosition)EditorGUILayout.EnumPopup(
                            ToUpper(nameof(BasePlayableBehaviour.ObjectPosition)),
                    cinemachinetControlClip.template.targetType);
                EditorGUILayout.Space();
                //    switch (cinemachinetControlClip.template.controlType)
                //    {
                //        case ObjectControlPlayableBehaivour.ControlType.Generate:
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("生成オブジェクト", EditorStyles.boldLabel);
                //                template.gameObject = (GameObject)EditorGUILayout.ObjectField(
                //                    ToUpper(nameof(template.gameObject)),
                //                    template.gameObject, typeof(GameObject), true);
                //            }
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("Look対象数(ループ用)", EditorStyles.boldLabel);
                //                template.targetType = (ObjectControlPlayableBehaivour.TargetType)EditorGUILayout.EnumPopup(
                //                      ToUpper(nameof(template.targetType)),
                //                      template.targetType);
                //            }

                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("生成タイプ", EditorStyles.boldLabel);
                //                template.generateType = (ObjectControlPlayableBehaivour.GenerateType)EditorGUILayout.EnumPopup(
                //                    ToUpper(nameof(template.generateType)),
                //                    template.generateType);
                //            }
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("親対象オブジェクト", EditorStyles.boldLabel);
                //                template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
                //                    ToUpper(nameof(template.objectPosition)),
                //                    template.objectPosition);
                //            }
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                SerializedProperty serialized = serializedObject.FindProperty("template");
                //                var a = serialized.FindPropertyRelative("controlParamater");
                //                EditorGUILayout.LabelField("コントロールパラメータ", EditorStyles.boldLabel);
                //                EditorGUILayout.PropertyField(a);
                //                //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
                //                //    ToUpper(nameof(template.objectPosition)),
                //                //    template.objectPosition);

                //            }
                //            //EditorGUILayout.ObjectField(new SerializedProperty(template.gameObject) , )
                //            break;
                //        case ObjectControlPlayableBehaivour.ControlType.Move:

                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("対象数", EditorStyles.boldLabel);
                //                template.targetType = (ObjectControlPlayableBehaivour.TargetType)EditorGUILayout.EnumPopup(
                //                      ToUpper(nameof(template.targetType)),
                //                      template.targetType);
                //            }
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("対象Index", EditorStyles.boldLabel);
                //                template.TargetIndex = EditorGUILayout.IntField(
                //                    ToUpper(nameof(template.TargetIndex)),
                //                    template.TargetIndex);
                //            }
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                EditorGUILayout.LabelField("対象オブジェクト種類", EditorStyles.boldLabel);
                //                template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
                //                    ToUpper("TargetObject"),
                //                    template.objectPosition);
                //            }
                //            using (new EditorGUILayout.VerticalScope())
                //            {
                //                SerializedProperty serialized = serializedObject.FindProperty("template");
                //                var a = serialized.FindPropertyRelative("controlParamater");
                //                EditorGUILayout.LabelField("コントロールパラメータ", EditorStyles.boldLabel);
                //                EditorGUILayout.PropertyField(a);
                //                //template.objectPosition = (ObjectControlPlayableBehaivour.ObjectPosition)EditorGUILayout.EnumPopup(
                //                //    ToUpper(nameof(template.objectPosition)),
                //                //    template.objectPosition);

                //            }


                //            break;
                //    }//end switch
            }
        }
        //Enum drop down
        //switch statement for different variables
        //switch (objectControlClip.moveType)
        //{
        //    //AutoMove
        //    case enumInspector.MoveType.AutoMove:
        //        objectControlClip.autoMoveDir = EditorGUILayout.Vector3Field("Direction", objectControlClip.autoMoveDir); //Vector3 example
        //        objectControlClip.autoMoveSpeed = EditorGUILayout.FloatField("Speed", objectControlClip.autoMoveSpeed); //float example
        //        break;
        //    //waypoint
        //    case enumInspector.MoveType.Waypoints:
        //        objectControlClip.loopAtEnd = EditorGUILayout.Toggle("Loop", objectControlClip.loopAtEnd);//bool example
        //                                                                                    //array example
        //        SerializedProperty waypointsProperty = serializedObject.FindProperty("waypoints"); //get array as Serialized Property
        //        EditorGUI.BeginChangeCheck(); //Check if the array inspector is dropped down
        //        EditorGUILayout.PropertyField(waypointsProperty, true); //array example (works with any Serialized property)
        //        if (EditorGUI.EndChangeCheck()) //End Array inspector dropped down
        //            serializedObject.ApplyModifiedProperties();
        //        break;
        //}//end switch

        CinemachineControlClip exampleScript = target as CinemachineControlClip;


        //PublicMethodを実行する用のボタン
        if (GUILayout.Button("ResetPropertyForSceneCamera"))
        {
            exampleScript.template.cinemachineVirtualCameraProperty.ResetPropertyForSceneCamera();
        }
        if (EditorGUI.EndChangeCheck()) //End Array inspector dropped down
            serializedObject.ApplyModifiedProperties();
    }

    public static string ToUpper(string str, int no = 0)
    {
        if (no > str.Length)
        {
            return str;
        }

        var _array = str.ToCharArray();
        var up = char.ToUpper(_array[no]);
        _array[no] = up;
        return new string(_array);
    }

}
