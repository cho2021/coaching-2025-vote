using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using static Cinemachine.CinemachineBrain;
using static Cinemachine.CinemachineFramingTransposer;
using static Cinemachine.CinemachineVirtualCameraBase;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class CinemachineControlPlayableBehaviour : BasePlayableBehaviour
{
    [Header("Look対象数(ループ用)")]
    public TargetMultiType targetMultiType;

    [Serializable]
    public enum TargetMultiType
    {
        One,
        All
    }

    [Header("対象Index")]
    public int targetIndex;


    //名前変えたほうがいい
    public ObjectPosition targetType;
    

    [Header("カメラIndex")]
    public int CameraIndex;

    [Header("カメラタイプ")]
    [SerializeField]
    public CameraType cameraType;

    [Header("Position")]
    [SerializeField]
    public Vector3 Position;
    [Header("Rotation")]
    [SerializeField]
    public Vector3 Rotation;

    [Header("MovedPosition")]
    [SerializeField]
    public Vector3 MovedPosition;
    [Header("MovedRotation")]
    [SerializeField]
    public Vector3 MovedRotation;


    /// <summary>
    /// 座標固定 大体ｚを固定したいため　
    /// </summary>
    [Header("座標固定Pos")]
    [SerializeField]
    public FixedPosFlag fixedPosFlag = new FixedPosFlag();
    [Serializable]
    public class FixedPosFlag
    {
        public bool x, y, z;

        public FixedPosFlag()
        {
            x = false;
            y = false;
            z = false;
        }
    }
    [Header("CinemachineVirtualCameraProperty")]
    [SerializeField]
    public CinemachineVirtualCameraProperty cinemachineVirtualCameraProperty;

    [Serializable]
    public class CinemachineVirtualCameraProperty
    {
        [NoSaveDuringPlay]
        [Tooltip("The object that the camera wants to look at (the Aim target).  If this is null, then the vcam's Transform orientation will define the camera's orientation.")]
        [VcamTargetProperty]
        public Transform m_LookAt;
        [NoSaveDuringPlay]
        [Tooltip("The object that the camera wants to move with (the Body target).  If this is null, then the vcam's Transform position will define the camera's position.")]
        [VcamTargetProperty]
        public Transform m_Follow;
        [FormerlySerializedAs("m_LensAttributes")]
        [Tooltip("Specifies the lens properties of this Virtual Camera.  This generally mirrors the Unity Camera's lens settings, and will be used to drive the Unity camera when the vcam is active.")]
        public LensSettings m_Lens;
        public TransitionParams m_Transitions;

        //public CinemachineVirtualCamera();

        public Transform Follow { get; set; }
        public Transform LookAt { get; set; }
        public int m_Priority = 10;


        public BodyType body;

        public Cinemachine3rdPersonFollowParameter cinemachine3rdPersonFollow;
        public CinemachineFramingTransposerParamater cinemachineFramingTransposer;

        public AimType aim;
        public CinemachineComposerParamater cinemachineComposer;

        public enum BodyType
        {
            DoNothing,
            Cinemachine3rdPersonFollow,
            CinemachineFramingTransposer,
            CinemachineHardLockToTarget,
            CinemachineOrbitalTransposer,
            CinemachineTrackedDolly,
            CinemachineTransposer,
        }
        
        
        public enum AimType
        {
            DoNothing,
            CinemachineComposer,
            CinemachineGroupComposer,
            CinemachineHardLookAt,
            CinemachinePOV,
            CinemachineSameAsFollowTarget,
        }

        //public  CameraState State { get; }


        public void ResetPropertyForSceneCamera()
        {
            var a = Camera.main? Camera.main : null;

            if (a == null)
                return;

            m_Lens.OrthographicSize = a.orthographicSize;
            m_Lens.NearClipPlane = a.nearClipPlane;
            m_Lens.FarClipPlane =a.farClipPlane;
            m_Lens.FieldOfView = a.fieldOfView; 

        }



    }
    [Serializable]
    public class Cinemachine3rdPersonFollowParameter
    {
        [Tooltip("How responsively the camera tracks the target.  Each axis (camera-local) can have its own setting.  Value is the approximate time it takes the camera to catch up to the target's new position.  Smaller values give a more rigid effect, larger values give a squishier one")]
        public Vector3 Damping;
        [Range(0, 10)]
        [Tooltip("How gradually the camera returns to its normal position after having been corrected by the built-in collision resolution system.  Higher numbers will move the camera more gradually back to normal.")]
        public float DampingFromCollision;
        [Range(0, 1)]
        [Tooltip("Specifies how close the camera can get to obstacles")]
        public float CameraRadius;
        [TagField]
        [Tooltip("Obstacles with this tag will be ignored.  It is a good idea to set this field to the target's tag")]
        public string IgnoreTag;
        [Header("Obstacles")]
        [Tooltip("Camera will avoid obstacles on these layers")]
        public LayerMask CameraCollisionFilter;
        [Range(0, 10)]
        [Tooltip("How gradually the camera moves to correct for occlusions.  Higher numbers will move the camera more gradually.")]
        public float DampingIntoCollision;
        [Range(0, 1)]
        [Tooltip("Specifies which shoulder (left, right, or in-between) the camera is on")]
        public float CameraSide;
        [Tooltip("Vertical offset of the hand in relation to the shoulder.  Arm length will affect the follow target's screen position when the camera rotates vertically")]
        public float VerticalArmLength;
        [Header("Rig")]
        [Tooltip("Position of the shoulder pivot relative to the Follow target origin.  This offset is in target-local space")]
        public Vector3 ShoulderOffset;
        [Tooltip("How far baehind the hand the camera will be placed")]
        public float CameraDistance;

    }
    [Serializable]
    public class CinemachineFramingTransposerParamater
    {
        [Tooltip("Offset from the Follow Target object (in target-local co-ordinates).  The camera will attempt to frame the point which is the target's position plus this offset.  Use it to correct for cases when the target's origin is not the point of interest for the camera.")]
        public Vector3 m_TrackedObjectOffset = new  Vector3(0f,0f,10f);
        [Tooltip("If adjusting Orthographic Size, will not set it higher than this.")]
        public float m_MaximumOrthoSize;
        [Tooltip("If adjusting Orthographic Size, will not set it lower than this.")]
        public float m_MinimumOrthoSize;
        [Range(1, 179)]
        [Tooltip("If adjusting FOV, will not set the FOV higher than this.")]
        public float m_MaximumFOV;
        [Range(1, 179)]
        [Tooltip("If adjusting FOV, will not set the FOV lower than this.")]
        public float m_MinimumFOV;
        [Tooltip("Set this to limit how far from the target the camera can get.")]
        public float m_MaximumDistance;
        [Tooltip("Set this to limit how close to the target the camera can get.")]
        public float m_MinimumDistance;
        [Tooltip("The maximum distance away the target that this behaviour is allowed to move the camera.")]
        public float m_MaxDollyOut;
        [Tooltip("The maximum distance toward the target that this behaviour is allowed to move the camera.")]
        public float m_MaxDollyIn;
        [Tooltip("How to adjust the camera to get the desired framing.  You can zoom, dolly in/out, or do both.")]
        public AdjustmentMode m_AdjustmentMode;
        [FormerlySerializedAs("m_FramingMode")]
        [Space]
        [Tooltip("What screen dimensions to consider when framing.  Can be Horizontal, Vertical, or both")]
        public FramingMode m_GroupFramingMode;
        [Tooltip("Force target to center of screen when this camera activates.  If false, will clamp target to the edges of the dead zone")]
        public bool m_CenterOnActivate;
        [Range(-0.5F, 0.5F)]
        [Tooltip("A non-zero bias will move the target position vertically away from the center of the soft zone.")]
        public float m_BiasY;
        [Range(-0.5F, 0.5F)]
        [Tooltip("A non-zero bias will move the target position horizontally away from the center of the soft zone.")]
        public float m_BiasX;
        [Range(0, 2)]
        [Tooltip("When target is within this region, camera will gradually move vertically to re-align towards the desired position, depending on the damping speed.")]
        public float m_SoftZoneHeight;
        [Tooltip("The bounding box of the targets should occupy this amount of the screen space.  1 means fill the whole screen.  0.5 means fill half the screen, etc.")]
        public float m_GroupFramingSize;
        [Space]
        [Tooltip("If checked, then then soft zone will be unlimited in size.")]
        public bool m_UnlimitedSoftZone;
        [Range(0, 2)]
        [Tooltip("When target is within this region, camera will gradually move horizontally to re-align towards the desired position, depending on the damping speed.")]
        public float m_SoftZoneWidth;
        [Range(0, 30)]
        [Tooltip("Controls the smoothness of the lookahead algorithm.  Larger values smooth out jittery predictions and also increase prediction lag")]
        public float m_LookaheadSmoothing;
        [Tooltip("If checked, movement along the Y axis will be ignored for lookahead calculations")]
        public bool m_LookaheadIgnoreY;
        [Range(0, 20)]
        [Space]
        [Tooltip("How aggressively the camera tries to maintain the offset in the X-axis.  Small numbers are more responsive, rapidly translating the camera to keep the target's x-axis offset.  Larger numbers give a more heavy slowly responding camera.  Using different settings per axis can yield a wide range of camera behaviors.")]
        public float m_XDamping;
        [Range(0, 20)]
        [Tooltip("How aggressively the camera tries to maintain the offset in the Y-axis.  Small numbers are more responsive, rapidly translating the camera to keep the target's y-axis offset.  Larger numbers give a more heavy slowly responding camera.  Using different settings per axis can yield a wide range of camera behaviors.")]
        public float m_YDamping;
        [Range(0, 20)]
        [Tooltip("How aggressively the camera tries to maintain the offset in the Z-axis.  Small numbers are more responsive, rapidly translating the camera to keep the target's z-axis offset.  Larger numbers give a more heavy slowly responding camera.  Using different settings per axis can yield a wide range of camera behaviors.")]
        public float m_ZDamping;
        [Tooltip("If set, damping will apply  only to target motion, but not to camera rotation changes.  Turn this on to get an instant response when the rotation changes.  ")]
        public bool m_TargetMovementOnly;
        [Range(0, 1)]
        [Space]
        [Tooltip("This setting will instruct the composer to adjust its target offset based on the motion of the target.  The composer will look at a point where it estimates the target will be this many seconds into the future.  Note that this setting is sensitive to noisy animation, and can amplify the noise, resulting in undesirable camera jitter.  If the camera jitters unacceptably when the target is in motion, turn down this setting, or animate the target more smoothly.")]
        public float m_LookaheadTime;
        [Range(-0.5F, 1.5F)]
        [Tooltip("Vertical screen position for target, The camera will move to position the tracked object here.")]
        public float m_ScreenY = 0.5f;
        [Tooltip("The distance along the camera axis that will be maintained from the Follow target")]
        public float m_CameraDistance;
        [Range(0, 2)]
        [Space]
        [Tooltip("Camera will not move horizontally if the target is within this range of the position.")]
        public float m_DeadZoneWidth;
        [Range(0, 2)]
        [Tooltip("Camera will not move vertically if the target is within this range of the position.")]
        public float m_DeadZoneHeight;
        [FormerlySerializedAs("m_DistanceDeadZoneSize")]
        [Tooltip("The camera will not move along its z-axis if the Follow target is within this distance of the specified camera distance")]
        public float m_DeadZoneDepth;
        [Range(-0.5F, 1.5F)]
        [Space]
        [Tooltip("Horizontal screen position for target. The camera will move to position the tracked object here.")]
        public float m_ScreenX = 0.5f;
    }






    [Serializable]
    public class CinemachineComposerParamater
    {
        [Tooltip("Target offset from the target object's center in target-local space. Use this to fine-tune the tracking target position when the desired area is not the tracked object's center.")]
        public Vector3 m_TrackedObjectOffset;
        [Tooltip("Force target to center of screen when this camera activates.  If false, will clamp target to the edges of the dead zone")]
        public bool m_CenterOnActivate;
        [Range(-0.5F, 0.5F)]
        [Tooltip("A non-zero bias will move the target position vertically away from the center of the soft zone.")]
        public float m_BiasY;
        [Range(0, 2)]
        [Tooltip("When target is within this region, camera will gradually rotate vertically to re-align towards the desired position, depending on the damping speed.")]
        public float m_SoftZoneHeight;
        [Range(0, 2)]
        [Tooltip("When target is within this region, camera will gradually rotate horizontally to re-align towards the desired position, depending on the damping speed.")]
        public float m_SoftZoneWidth;
        [Range(0, 2)]
        [Tooltip("Camera will not rotate vertically if the target is within this range of the position.")]
        public float m_DeadZoneHeight;
        [Range(0, 2)]
        [Tooltip("Camera will not rotate horizontally if the target is within this range of the position.")]
        public float m_DeadZoneWidth;
        [Range(-0.5F, 0.5F)]
        [Tooltip("A non-zero bias will move the target position horizontally away from the center of the soft zone.")]
        public float m_BiasX;
        [Range(-0.5F, 1.5F)]
        [Space]
        [Tooltip("Horizontal screen position for target. The camera will rotate to position the tracked object here.")]
        public float m_ScreenX;
        [Range(0, 20)]
        [Tooltip("How aggressively the camera tries to follow the target in the screen-vertical direction. Small numbers are more responsive, rapidly orienting the camera to keep the target in the dead zone. Larger numbers give a more heavy slowly responding camera. Using different vertical and horizontal settings can yield a wide range of camera behaviors.")]
        public float m_VerticalDamping;
        [Range(0, 20)]
        [Space]
        [Tooltip("How aggressively the camera tries to follow the target in the screen-horizontal direction. Small numbers are more responsive, rapidly orienting the camera to keep the target in the dead zone. Larger numbers give a more heavy slowly responding camera. Using different vertical and horizontal settings can yield a wide range of camera behaviors.")]
        public float m_HorizontalDamping;
        [Tooltip("If checked, movement along the Y axis will be ignored for lookahead calculations")]
        public bool m_LookaheadIgnoreY;
        [Range(0, 30)]
        [Tooltip("Controls the smoothness of the lookahead algorithm.  Larger values smooth out jittery predictions and also increase prediction lag")]
        public float m_LookaheadSmoothing;
        [Range(0, 1)]
        [Space]
        [Tooltip("This setting will instruct the composer to adjust its target offset based on the motion of the target.  The composer will look at a point where it estimates the target will be this many seconds into the future.  Note that this setting is sensitive to noisy animation, and can amplify the noise, resulting in undesirable camera jitter.  If the camera jitters unacceptably when the target is in motion, turn down this setting, or animate the target more smoothly.")]
        public float m_LookaheadTime;
        [Range(-0.5F, 1.5F)]
        [Tooltip("Vertical screen position for target, The camera will rotate to position the tracked object here.")]
        public float m_ScreenY;

    }




        [SerializeField]
    public CinemachineBrainParamater cinemachineBrainParamater;
    [Serializable]
    public class CinemachineBrainParamater
    {

        [Header("タイムスケール")]
        public bool m_IgnoreTimeScale;
        //[Tooltip("If set, this object's Y axis will define the worldspace Up vector for all the virtual cameras.  This is useful for instance in top-down game environments.  If not set, Up is worldspace Y.  Setting this appropriately is important, because Virtual Cameras don't like looking straight up or straight down.")]
        //public Transform m_WorldUpOverride;
        [Header("更新タイミング")]
        public UpdateMethod m_UpdateMethod = UpdateMethod.SmartUpdate;
        [Header("ブレンド更新タイミング")]
        public BrainUpdateMethod m_BlendUpdateMethod = BrainUpdateMethod.LateUpdate;
        [CinemachineBlendDefinitionProperty]
        [Header("ブレンド")]
        public CinemachineBlendDefinition m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, 0.5f);
        [Header("ブレンドアセット")]
        public CinemachineBlenderSettings m_CustomBlends;
        //[Tooltip("This event will fire whenever a virtual camera goes live and there is no blend")]
        //public BrainEvent m_CameraCutEvent;
        //[Tooltip("This event will fire whenever a virtual camera goes live.  If a blend is involved, then the event will fire on the first frame of the blend.")]
        //public VcamActivatedEvent m_CameraActivatedEvent;

        

    }

    public enum CameraType
    {
        Fixed,
        Aim,
        Forcus,
    }
    private List<GameObject> targetObjs;
    private GameObject baseObj;

    private List<GameObject> InstantiatedObjs = new List<GameObject>();

    [NonSerialized]
    public CinemachineVirtualCamera cinemachineVirtualCamera;
    private int roopIndex = 0;

    public override void OnGraphStart(Playable playable)
    {
    
    }

    public void PlayCamrera()
    {
     

        //カメラ移動するなら　始まりと終わりの位置設定と基準位置の指定、クリップ上の時間軸から現在の位置情報を取得



        //int count = 1;
        //if (generateType == CinemachineControlPlayableBehaivour.GenerateType.Solo)
        //{
        //    count = 1;
        //}
        //else
        //{


        //    switch (objectPosition)
        //    {
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Mine:
        //            //未定
        //            count = 1;
        //            break;
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Target:
        //            count = targetObjs.Count;
        //            break;
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Other:
        //            break;
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Free:
        //            break;
        //    }
        //}

        //List<TimelineController> timelineControllers = new List<TimelineController>();
        //for (int i = 0; i < count; i++)
        //{

        //    GameObject Parent = null;

        //    int targetIndex = generateType == CinemachineControlPlayableBehaivour.GenerateType.Solo ? TargetIndex : i;
        //    switch (objectPosition)
        //    {
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Mine:
        //            Parent = baseObj;
        //            break;
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Target:
        //            if (targetIndex >= targetObjs.Count)
        //                continue;

        //            Parent = targetObjs[targetIndex];
        //            break;
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Other:
        //            break;
        //        case CinemachineControlPlayableBehaivour.ObjectPosition.Free:
        //            break;
        //    }
        //    if (gameObject != null)
        //    {
        //        var obj = GameObject.Instantiate(gameObject, Parent.transform);

        //        InstantiatedObjs.Add(obj);
        //        //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

        //        //var exposeName = objectControlClip.sourceGameObject.exposedName;
        //        //ParentPlayableDirector.SetReferenceValue(exposeName, gameObject);
        //    }
        //    else if (Prefab != null)
        //    {


        //        var targetController = GameObject.Instantiate(Prefab, Parent.transform);

        //        InstantiatedObjs.Add(targetController.gameObject);

        //        //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

        //        //var exposeName = objectControlClip.sourceGameObject.exposedName;
        //        //ParentPlayableDirector.SetReferenceValue(exposeName, targetController);
        //    }
        //}

    }

    public void PlayCameras()
    {

        //Follow使用時はカメラのZ位置を考慮しないとまずい
        switch (cameraType)
        {
            case CameraType.Fixed:
                break;
            case CameraType.Aim:
                break;
            case CameraType.Forcus:
                switch (targetType)
                {
                    case ObjectPosition.Mine:
                    cinemachineVirtualCamera.Follow = baseObj.transform;
                        break;
                    case ObjectPosition.Target:
                        if (targetMultiType == TargetMultiType.All)
                        {
                            if (targetObjs.Count > roopIndex)
                                cinemachineVirtualCamera.Follow = targetObjs[roopIndex].transform;
                        }
                        else
                        {
                            if(targetObjs.Count > targetIndex)
                                cinemachineVirtualCamera.Follow = targetObjs[targetIndex].transform;
                        }
                        break;
                    case ObjectPosition.Other:
                        break;
                    case ObjectPosition.Free:
                        break;
                }
                break;

        }

    }

    public void ProcessFrameCameras(float progress)
    {
        Vector3 setPos = Vector3.Lerp(Position, MovedPosition, progress);
        Vector3 setRot = Vector3.Lerp(Rotation, MovedRotation, progress);

        if(cinemachineVirtualCamera == null)
        {
            return;
        }

        if( fixedPosFlag.x)
        {
            setPos.x = cinemachineVirtualCamera.transform.localPosition.x;
        }
        if (fixedPosFlag.y)
        {
            setPos.y = cinemachineVirtualCamera.transform.localPosition.y;
        }
        if (fixedPosFlag.z)
        {
            setPos.z = cinemachineVirtualCamera.transform.localPosition.z;
        }
        cinemachineVirtualCamera.transform.localPosition = setPos;
        cinemachineVirtualCamera.transform.localEulerAngles = setRot;
    }


    public void SetObjs(GameObject _baseObj, List<GameObject> _targetObjs)
    {
        baseObj = _baseObj;
        targetObjs = _targetObjs;
    }

    public void DeleteObjs()
    {
#if UNITY_EDITOR
        //プレイ中でなければ処理を行わない
        if (!EditorApplication.isPlaying)
        {
            return;
        }
#endif
        foreach (var obj in InstantiatedObjs)
            GameObject.Destroy(obj);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        DeleteObjs();
        base.OnPlayableDestroy(playable);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        //if (waitTimeline.trigger == true)
        //{
        //    waitTimeline.trigger = false;
        //    return;
        //}
#if UNITY_EDITOR
        //プレイ中でなければ処理を行わない
        if (!EditorApplication.isPlaying)
        {
            return;
        }
#endif
        //何故か最初のフレームに呼ばれる（info.FrameIDは０ではない） <-まじこれ
        if (playable.GetTime() != 0)
        {

            //ループ判定
            if (targetMultiType == TargetMultiType.All)
            {
                roopIndex++;

                if (roopIndex >= targetObjs.Count)
                {
                    roopIndex = 0;
                }
            }
        }
    }
}
