using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

public class TimelineGenerator : EditorWindow
{
    private GameObject targetGo_;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnGUI()
    {
        using (new GUILayout.HorizontalScope())
        {
            targetGo_ = Selection.activeGameObject;

            if (GUILayout.Button("CreateAttackBaseTimeline"))
            {
                CreateAttackBaseTimeline();
            }
        }
    }

    //スキルデフォルト
    [MenuItem("Assets/TimelineGenerator", false, 1)]
    private static void Create()
    {
        // 生成
        GetWindow<TimelineGenerator>("TimelineGenerator");
    }


    //めちゃくちゃ長くなる……
    void CreateAttackBaseTimeline()
    {
        var path = "Assets/DMM4/TimelineEffectProduction/test.playable";
        TimelineAsset timelineAsset;
        // TimelineAssetの作成
        //var timelineAsset = playableDirector.playableAsset as TimelineAsset;
        //if (timelineAsset == null)
        {
            timelineAsset = ScriptableObject.CreateInstance<TimelineAsset>();
            //director.playableAsset = timelineAsset;


            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(timelineAsset, path);
            AssetDatabase.SaveAssets();
        }


        var groupTrack = timelineAsset.CreateTrack<GroupTrack>(null, "Group");
        UiControlTrack uiControlTrack = timelineAsset.CreateTrack<UiControlTrack>(groupTrack, "UiControlTrack");
        ObjectControlTrack objectControlTrack = timelineAsset.CreateTrack<ObjectControlTrack>(groupTrack, "ObjectControlTrack");
        ReactionControlTrack reactionControlTrack = timelineAsset.CreateTrack<ReactionControlTrack>(groupTrack, "ReactionControlTrack");
        CinemachineControlTrack cinemachineControlTrack = timelineAsset.CreateTrack<CinemachineControlTrack>(groupTrack, "CinemachineControlTrack");
        SpineControlTrack spineControlTrack = timelineAsset.CreateTrack<SpineControlTrack>(groupTrack, "SpineControlTrack");
        SpineBoneControlTrack spineBoneControlTrack = timelineAsset.CreateTrack<SpineBoneControlTrack>(groupTrack, "SpineBoneControlTrack");



        //director.SetGenericBinding(track, b);

        //攻撃位置移動
        {
            //var clip = objectControlTrack.CreateClip<ObjectControlClip>();
            //clip.displayName = "CenterMove";
            //clip.start = 1.116667;
            //clip.duration = 0.3166667;
            //((ObjectControlClip)clip.asset).template.controlType = BasePlayableBehaviour.ControlType.Move;
            //((ObjectControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.One;
            //((ObjectControlClip)clip.asset).template.objectPosition = BasePlayableBehaviour.ObjectPosition.Mine;
            //((ObjectControlClip)clip.asset).template.controlParamater = new ObjectControlPlayableBehaviour.ControlParamater();
            //((ObjectControlClip)clip.asset).template.controlParamater.GridFlag = true;
            //((ObjectControlClip)clip.asset).template.controlParamater.GridPosition = new TimelineManager.GridData();
            //((ObjectControlClip)clip.asset).template.controlParamater.GridPosition.target = TimelineManager.GridData.Target.Center;
            ObjectControlClipMoveDefault(ref objectControlTrack);
        }
        //エフェクト生成
        {
            //var clip = objectControlTrack.CreateClip<ObjectControlClip>();
            //clip.displayName = "AttackEffect";
            //clip.start = 3.433333;
            //clip.duration = 0.5;

            //((ObjectControlClip)clip.asset).template.controlType = BasePlayableBehaviour.ControlType.Generate;
            //((ObjectControlClip)clip.asset).template.generateType = BasePlayableBehaviour.GenerateType.Solo;
            //((ObjectControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.All;
            //((ObjectControlClip)clip.asset).template.objectPosition = BasePlayableBehaviour.ObjectPosition.Target;
            ObjectControlClipEffectDefault(ref objectControlTrack);
        }
        //帰宅
        {
            //var clip = objectControlTrack.CreateClip<ObjectControlClip>();
            //clip.displayName = "Return";
            //clip.start = 4.4;
            //clip.duration = 0.3166667;

            //((ObjectControlClip)clip.asset).template.controlType = BasePlayableBehaviour.ControlType.Move;
            //((ObjectControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.One;
            //((ObjectControlClip)clip.asset).template.objectPosition = BasePlayableBehaviour.ObjectPosition.Mine;
            //((ObjectControlClip)clip.asset).template.controlParamater = new ObjectControlPlayableBehaviour.ControlParamater();
            //((ObjectControlClip)clip.asset).template.controlParamater.DefaultPositionFlag = true;
            ObjectControlClipReturnDefault(ref objectControlTrack);
        }

        //対象リアクション
        {
            //var clip = reactionControlTrack.CreateClip<ReactionControlClip>();
            //clip.displayName = "Reaction";
            //clip.start = 3.433333;
            //clip.duration = 0.5;

            //((ReactionControlClip)clip.asset).template.generateType = BasePlayableBehaviour.GenerateType.Solo;
            //((ReactionControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.One;
            ReactionControlClipDefault(ref reactionControlTrack);
        }

        //カメラ
        {
            //var clip = cinemachineControlTrack.CreateClip<CinemachineControlClip>();
            //clip.displayName = "Camera1";
            //clip.start = 0;
            //clip.duration = 1.433333;

            //((CinemachineControlClip)clip.asset).template.targetMultiType = CinemachineControlPlayableBehaviour.TargetMultiType.One;
            //((CinemachineControlClip)clip.asset).template.CameraIndex = 0;
            //((CinemachineControlClip)clip.asset).template.cameraType = CinemachineControlPlayableBehaviour.CameraType.Forcus;
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty = new CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty();
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Priority = 11;
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.body = CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineFramingTransposer;
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer = new CinemachineControlPlayableBehaviour.CinemachineFramingTransposerParamater();
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset = new Vector3();
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset.z = -100;

            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FieldOfView = 67;
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.OrthographicSize = 5.02f;
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.NearClipPlane = 0.27f;
            //((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FarClipPlane = 200;

            CameraControlClipDefault1(ref cinemachineControlTrack);
        }
        {
            //    var clip = cinemachineControlTrack.CreateClip<CinemachineControlClip>();
            //    clip.displayName = "Camera2";
            //    clip.start = 3.433333;
            //    clip.duration = 0.5;

            //    ((CinemachineControlClip)clip.asset).template.targetMultiType = CinemachineControlPlayableBehaviour.TargetMultiType.All;
            //    ((CinemachineControlClip)clip.asset).template.CameraIndex = 1;
            //    ((CinemachineControlClip)clip.asset).template.cameraType = CinemachineControlPlayableBehaviour.CameraType.Forcus;
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty = new CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty();
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Priority = 15;
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.body = CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineFramingTransposer;
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer = new CinemachineControlPlayableBehaviour.CinemachineFramingTransposerParamater();
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset = new Vector3();
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset.z = -100;

            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FieldOfView = 67;
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.OrthographicSize = 5.02f;
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.NearClipPlane = 0.27f;
            //    ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FarClipPlane = 200;
            CameraControlClipDefault2(ref cinemachineControlTrack);
        }
        {
            //var clip = spineControlTrack.CreateClip<SpineControlClip>();
            //clip.displayName = "idle";
            //clip.start = 0;
            //clip.duration = 2.083333;

            //((SpineControlClip)clip.asset).template.targetType = SpineControlPlayableBehaviour.TargetType.Mine;
            //((SpineControlClip)clip.asset).template.playType = SpineControlPlayableBehaviour.PlayType.Main;
            //((SpineControlClip)clip.asset).template.animationName = SpineControlPlayableBehaviour.AnimationName.IDLE;
            //((SpineControlClip)clip.asset).template.execAfterAnimationLoop = true;
            //((SpineControlClip)clip.asset).template.afterAnimationName = SpineControlPlayableBehaviour.AnimationName.IDLE;
            //((SpineControlClip)clip.asset).template.execAfterAnimationLoop = true;
            //((SpineControlClip)clip.asset).template.moveTargetType = SpineControlPlayableBehaviour.MoveTargetType.Fix;
            SpineControlClipDefaultIdle(ref spineControlTrack);
        }
        {
            //var clip = spineControlTrack.CreateClip<SpineControlClip>();
            //clip.displayName = "attack";
            //clip.start = 2.083333;
            //clip.duration = 1;

            //((SpineControlClip)clip.asset).template.targetType = SpineControlPlayableBehaviour.TargetType.Mine;
            //((SpineControlClip)clip.asset).template.playType = SpineControlPlayableBehaviour.PlayType.Main;
            //((SpineControlClip)clip.asset).template.animationName = SpineControlPlayableBehaviour.AnimationName.ATTACK;
            //((SpineControlClip)clip.asset).template.execAfterAnimationLoop = false;
            //((SpineControlClip)clip.asset).template.afterAnimationName = SpineControlPlayableBehaviour.AnimationName.IDLE;
            //((SpineControlClip)clip.asset).template.execAfterAnimationLoop = true;
            //((SpineControlClip)clip.asset).template.moveTargetType = SpineControlPlayableBehaviour.MoveTargetType.Fix;
            SpineControlClipDefaultAttack(ref spineControlTrack);
        }
        //clip.CreateCurves(null);
        //var curve = new AnimationCurve();

        //curve.AddKey(new Keyframe(0f, 1f));
        //curve.AddKey(new Keyframe((float)clip.duration, 0f));
        //clip.curves.SetCurve("", typeof(BaseClip), "hoge", curve);


        AssetDatabase.SaveAssets();

        EditorUtility.SetDirty(timelineAsset);
        EditorUtility.SetDirty(groupTrack);
        TimelineEditor.Refresh(RefreshReason.ContentsAddedOrRemoved);
    }
    //各トラックのデフォ？の設定関数
    static public void ObjectControlClipMoveDefault(ref ObjectControlTrack objectControlTrack)
    {
        //攻撃位置移動
        {
            var clip = objectControlTrack.CreateClip<ObjectControlClip>();
            clip.displayName = "CenterMove";
            clip.start = 1.116667;
            clip.duration = 0.3166667;
            ((ObjectControlClip)clip.asset).template.controlType = BasePlayableBehaviour.ControlType.Move;
            ((ObjectControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.One;
            ((ObjectControlClip)clip.asset).template.objectPosition = BasePlayableBehaviour.ObjectPosition.Mine;
            ((ObjectControlClip)clip.asset).template.controlParamater = new ObjectControlPlayableBehaviour.ControlParamater();
            ((ObjectControlClip)clip.asset).template.controlParamater.GridFlag = true;
            ((ObjectControlClip)clip.asset).template.controlParamater.GridPosition = new TimelineManager.GridData();
            ((ObjectControlClip)clip.asset).template.controlParamater.GridPosition.target = TimelineManager.GridData.Target.Center;
        }
    }
    static public void ObjectControlClipEffectDefault(ref ObjectControlTrack objectControlTrack)
    {
        //エフェクト生成
        {
            var clip = objectControlTrack.CreateClip<ObjectControlClip>();
            clip.displayName = "AttackEffect";
            clip.start = 3.433333;
            clip.duration = 0.5;

            ((ObjectControlClip)clip.asset).template.controlType = BasePlayableBehaviour.ControlType.Generate;
            ((ObjectControlClip)clip.asset).template.generateType = BasePlayableBehaviour.GenerateType.Solo;
            ((ObjectControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.All;
            ((ObjectControlClip)clip.asset).template.objectPosition = BasePlayableBehaviour.ObjectPosition.Target;

        }
    }
    static public void ObjectControlClipReturnDefault(ref ObjectControlTrack objectControlTrack)
    {
        //帰宅
        {
            var clip = objectControlTrack.CreateClip<ObjectControlClip>();
            clip.displayName = "Return";
            clip.start = 4.4;
            clip.duration = 0.3166667;

            ((ObjectControlClip)clip.asset).template.controlType = BasePlayableBehaviour.ControlType.Move;
            ((ObjectControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.One;
            ((ObjectControlClip)clip.asset).template.objectPosition = BasePlayableBehaviour.ObjectPosition.Mine;
            ((ObjectControlClip)clip.asset).template.controlParamater = new ObjectControlPlayableBehaviour.ControlParamater();
            ((ObjectControlClip)clip.asset).template.controlParamater.DefaultPositionFlag = true;

        }
    }

    static public void ReactionControlClipDefault(ref ReactionControlTrack reactionControlTrack)
    {

        //対象リアクション
        {
            var clip = reactionControlTrack.CreateClip<ReactionControlClip>();
            clip.displayName = "Reaction";
            clip.start = 3.433333;
            clip.duration = 0.5;

            ((ReactionControlClip)clip.asset).template.generateType = BasePlayableBehaviour.GenerateType.Solo;
            ((ReactionControlClip)clip.asset).template.targetType = BasePlayableBehaviour.TargetType.One;

        }
    }
    static public void CameraControlClipDefault1(ref CinemachineControlTrack cinemachineControlTrack)
    {
        //カメラ
        {
            var clip = cinemachineControlTrack.CreateClip<CinemachineControlClip>();
            clip.displayName = "Camera1";
            clip.start = 0;
            clip.duration = 1.433333;

            ((CinemachineControlClip)clip.asset).template.targetMultiType = CinemachineControlPlayableBehaviour.TargetMultiType.One;
            ((CinemachineControlClip)clip.asset).template.CameraIndex = 0;
            ((CinemachineControlClip)clip.asset).template.cameraType = CinemachineControlPlayableBehaviour.CameraType.Forcus;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty = new CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty();
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Priority = 11;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.body = CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineFramingTransposer;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer = new CinemachineControlPlayableBehaviour.CinemachineFramingTransposerParamater();
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset = new Vector3();
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset.z = -100;

            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FieldOfView = 67;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.OrthographicSize = 5.02f;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.NearClipPlane = 0.27f;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FarClipPlane = 200;


        }
    }

    static public void CameraControlClipDefault2(ref CinemachineControlTrack cinemachineControlTrack)
    {
        //カメラ
        {
            var clip = cinemachineControlTrack.CreateClip<CinemachineControlClip>();
            clip.displayName = "Camera2";
            clip.start = 3.433333;
            clip.duration = 0.5;

            ((CinemachineControlClip)clip.asset).template.targetMultiType = CinemachineControlPlayableBehaviour.TargetMultiType.All;
            ((CinemachineControlClip)clip.asset).template.CameraIndex = 1;
            ((CinemachineControlClip)clip.asset).template.cameraType = CinemachineControlPlayableBehaviour.CameraType.Forcus;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty = new CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty();
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Priority = 15;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.body = CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineFramingTransposer;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer = new CinemachineControlPlayableBehaviour.CinemachineFramingTransposerParamater();
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset = new Vector3();
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer.m_TrackedObjectOffset.z = -100;

            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FieldOfView = 67;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.OrthographicSize = 5.02f;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.NearClipPlane = 0.27f;
            ((CinemachineControlClip)clip.asset).template.cinemachineVirtualCameraProperty.m_Lens.FarClipPlane = 200;
        }
    }

    static public void SpineControlClipDefaultIdle(ref SpineControlTrack spineControlTrack)
    {
        {
            var clip = spineControlTrack.CreateClip<SpineControlClip>();
            clip.displayName = "idle";
            clip.start = 0;
            clip.duration = 2.083333;

            ((SpineControlClip)clip.asset).template.targetType = SpineControlPlayableBehaviour.TargetType.Mine;
            ((SpineControlClip)clip.asset).template.playType = SpineControlPlayableBehaviour.PlayType.Main;
            ((SpineControlClip)clip.asset).template.animationName = SpineControlPlayableBehaviour.AnimationName.IDLE;
            ((SpineControlClip)clip.asset).template.execAfterAnimationLoop = true;
            ((SpineControlClip)clip.asset).template.afterAnimationName = SpineControlPlayableBehaviour.AnimationName.IDLE;
            ((SpineControlClip)clip.asset).template.execAfterAnimationLoop = true;
            ((SpineControlClip)clip.asset).template.moveTargetType = SpineControlPlayableBehaviour.MoveTargetType.Fix;

        }
    }
    static public void SpineControlClipDefaultAttack(ref SpineControlTrack spineControlTrack)
    {
        {
            var clip = spineControlTrack.CreateClip<SpineControlClip>();
            clip.displayName = "attack";
            clip.start = 2.083333;
            clip.duration = 1;

            ((SpineControlClip)clip.asset).template.targetType = SpineControlPlayableBehaviour.TargetType.Mine;
            ((SpineControlClip)clip.asset).template.playType = SpineControlPlayableBehaviour.PlayType.Main;
            ((SpineControlClip)clip.asset).template.animationName = SpineControlPlayableBehaviour.AnimationName.ATTACK;
            ((SpineControlClip)clip.asset).template.execAfterAnimationLoop = false;
            ((SpineControlClip)clip.asset).template.afterAnimationName = SpineControlPlayableBehaviour.AnimationName.IDLE;
            ((SpineControlClip)clip.asset).template.execAfterAnimationLoop = true;
            ((SpineControlClip)clip.asset).template.moveTargetType = SpineControlPlayableBehaviour.MoveTargetType.Fix;
        }
    }
}
