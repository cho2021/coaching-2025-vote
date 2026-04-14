using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class SpineBoneControlPlayableBehaviour : BasePlayableBehaviour
{
    //大体発動者のみになりそう
    [Header("対象オブジェクト種類")]
    [SerializeField]
    public ObjenctTargetType targetType;
    [Header("動作タイプ")]
    [SerializeField]
    public ControlType controlType;
    [Header("ループ設定")]
    [SerializeField]
    public bool isLoop;

    //対象Spine
    private SkeletonAnimation animation;
    public SpineController targetController;

    //Spine
    [Header("SpineAsset")]
    [SerializeField]
    public AnimationReferenceAsset animationReference;

    //Spine
    [Header("PlayType")]
    [SerializeField]
    public PlayType playType;

    //アセットロードで持ってこれるよう
    [Header("AnimationReferenceAsset名")]
    [SerializeField]
    public string animationReferenceAssetName;

    [SerializeField]
    public string controlBoneName;


    [SerializeField]
    public ControlParamater controlParamater;

    public Transform targetBone;
    public Vector3 defPos;

    //移動先対象
    [Header("移動先対象")]
    [SerializeField]
    public MoveTargetType moveTargetType;

    //移動先対象
    [Header("移動先対象Index")]
    [SerializeField]
    public int moveTargetTypeIndex;

    [Header("複数タイプ")]
    [SerializeField]
    public MultiType multiType;


    public List<GameObject> moveTargetObjs = new List<GameObject>();



    private int roopIndex;

    public enum PlayType
    {
        Main,
        Sub
    }
    public enum MultiType
    {
        Solo,
        All
    }
   
    // いらないかな
    //public enum ControlType
    //{
    //    Mine,
    //    Target,
    //    Other,
    //    Free

    //}
    public enum MoveTargetType
    {
        Fix,
        Mine,
        ToTarget,
        Target,
        Other,
        Free

    }
    [Serializable]
    public class ControlParamater
    {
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

        [Header("MoveToDefaultPosition")]
        [SerializeField]
        public bool DefaultPositionFlag = false;

    }

    public void ProcessFrameObjects(float progress)
    {


        Vector3 setPos = targetBone.localPosition;
        Vector3 setRot = targetBone.localEulerAngles;

        switch (moveTargetType)
        {
            case MoveTargetType.Fix:
                setPos = Vector3.Lerp(controlParamater.Position, controlParamater.MovedPosition, progress);
                setRot = Vector3.Lerp(controlParamater.Rotation, controlParamater.MovedRotation, progress);
                break;
            case MoveTargetType.Mine:
                setPos = Vector3.Lerp(controlParamater.Position, moveTargetObjs[0].transform.localPosition, progress);
                setRot = Vector3.Lerp(controlParamater.Rotation, controlParamater.MovedRotation, progress);
                break;
            case MoveTargetType.ToTarget:
                if (moveTargetObjs.Count > roopIndex)
                {

                    var p = moveTargetObjs[roopIndex].transform.position;
                    p = targetBone.parent.InverseTransformVector(p-targetController.transform.position);

                    //キャラの向き はフリップ機能使用した


                    setPos = Vector3.Lerp(controlParamater.Position, p + controlParamater.MovedPosition, progress);
                    setRot = Vector3.Lerp(controlParamater.Rotation, controlParamater.MovedRotation, progress);
                }
                break;
            case MoveTargetType.Target:
                if (moveTargetObjs.Count > roopIndex)

                {
                    var p2 = moveTargetObjs[roopIndex].transform.position;
                    p2 = targetBone.parent.InverseTransformVector(p2 - targetController.transform.position);

                    setPos = Vector3.Lerp(p2+ controlParamater.Position, p2+ controlParamater.MovedPosition, progress);
                    setRot = Vector3.Lerp(controlParamater.Rotation, controlParamater.MovedRotation, progress);
                }
                break;
            case MoveTargetType.Other:
                break;
            case MoveTargetType.Free:
                break;
        }
        targetBone.localPosition = setPos;
        targetBone.localEulerAngles = setRot;



        //controlObjs.Select((value, index) => new { index, value })
        //.ToList().ForEach(_ =>
        //{
        //    if (controlParamater.GridFlag)
        //    {

        //        //グリッドの位置を対象のオブジェクトのローカル位置に変換

        //        var p = Vector3.zero;
        //        if (_.value.transform.parent != null)
        //        {
        //            p = _.value.transform.parent.InverseTransformPoint(controlParamater.TargetGrid.transform.position);
        //        }
        //        else
        //        {
        //            p = controlParamater.TargetGrid.transform.position;
        //        }
        //        setPos = Vector3.Lerp(controlObjsDefPos[_.index] + controlParamater.Position, p, progress);

        //        _.value.transform.position = setPos;
        //        _.value.transform.localEulerAngles = setRot + controlObjsDefRot[_.index];

        //    }
        //    else
        //    {
        //        if (controlParamater.DefaultPositionFlag)
        //        {
        //            Vector3 target = Vector3.zero;
        //            if (objectPosition == ObjectPosition.Mine)
        //            {
        //                target = baseObjResetPos;
        //            }
        //            else if (objectPosition == ObjectPosition.Target)
        //            {
        //                target = targetObjsResetPos[_.index];
        //            }
        //            setPos = Vector3.Lerp(controlParamater.Position, target, progress);
        //        }
        //        _.value.transform.localPosition = setPos + controlObjsDefPos[_.index];
        //        _.value.transform.localEulerAngles = setRot + controlObjsDefRot[_.index];
        //    }

        //});
        // InstantiatedObjs.Select((value, index) => new { index, value })
        //.ToList().ForEach(_ =>
        //{
        //    _.value.transform.localPosition = setPos + InstantiatedObjsDefPos[_.index];
        //    _.value.transform.localEulerAngles = setRot + InstantiatedObjsDefRot[_.index];
        //});
    }

    internal void StopSpines()
    {
        if (targetBone != null)
        {
            targetBone.GetComponent<SkeletonUtilityBone>().position = false;
            targetBone.GetComponent<SkeletonUtilityBone>().rotation = false;
        }
    }

    public override void OnGraphStart(Playable playable)
    {
    }

    public void PlaySpines()
    {

        int count = 1;

        if (targetBone != null)
        {
            targetBone.GetComponent<SkeletonUtilityBone>().position = true;
            targetBone.GetComponent<SkeletonUtilityBone>().rotation = true;
        }
        //if (generateType == ObjectControlPlayableBehaivour.GenerateType.Solo)
        //{
        //    count = 1;
        //}
        //else
        //{


        //    switch (targetType)
        //    {
        //        case TargetType.Mine:
        //            //未定
        //            count = 1;
        //            break;
        //        case TargetType.Target:
        //            //count = targetObjs.Count;
        //            break;
        //        case TargetType.Other:
        //            break;
        //        case TargetType.Free:
        //            break;
        //    }
        //}

        //    switch (objectPosition)
        //    {
        //        case TargetType.Mine:
        //            controlObjs.Add(baseObj);
        //        targeController = baseObj
        //            break;
        //        case TargetType.Target:
        //            if (targetIndex >= targetObjs.Count)
        //                continue;

        //            controlObjs.Add(targetObjs[targetIndex]);
        //            break;
        //        case TargetType.Other:
        //            break;
        //        case TargetType.Free:
        //            break;
        //    }


        //}

#if UNITY_EDITOR
        //プレイ中でなければ処理を行わない
        if (!EditorApplication.isPlaying)
        {
            return;
        }
#endif
        //switch (playType)
        //{
        //    case PlayType.Main:
        //        targetController.PlayAnimation(SpineController.mainTrackIndex, animationReference, isLoop);
        //        break;
        //    case PlayType.Sub:
        //        targetController.PlayAnimation(SpineController.subTrackIndex, animationReference, isLoop);
        //        break;
        //}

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
            if (multiType == MultiType.All)
            {
                roopIndex++;

                //対象　敵とかの個数をやるので起動時に取得を追加
                if (roopIndex >= moveTargetObjs.Count)
                {
                    roopIndex = 0;
                }
            }
        }
    }
}