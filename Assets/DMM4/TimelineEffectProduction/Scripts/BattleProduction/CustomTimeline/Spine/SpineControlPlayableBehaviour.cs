using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class SpineControlPlayableBehaviour : BasePlayableBehaviour
{

    //大体発動者のみになりそう
    [Header("対象オブジェクト種類")]
    [SerializeField]
    public TargetType targetType;

    //対象Spine
    private SkeletonAnimation animation;
    public SpineController targetController;

    //Spine   アセットの扱いをどうするか次第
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


    //基本共通のアニメーションは選択可能に　
    [Header("アニメーション名")]
    [SerializeField]
    public AnimationName animationName = AnimationName.NONE;

    [Header("実行アニメループ")]
    public bool execAnimationLoop;

    [Header("終了後移行アニメーション名")]
    [SerializeField]
    public AnimationName afterAnimationName = AnimationName.NONE;

    [Header("終了後移行アニメループ")]
    public bool execAfterAnimationLoop;

    //移動先対象
    [Header("移動先対象")]
    [SerializeField]
    public MoveTargetType moveTargetType;



    [Header("反転")]
    [SerializeField]
    public bool FlipX;

    [Serializable]
    public enum AnimationName
    {
        NONE,
        IDLE,
        ATTACK,
        SKILL,
        RUN,
    }


    public enum PlayType
    {
        Main,
        Sub
    }
    public enum TargetType
    {
        Mine,
        Target,
        Other,
        Free

    }
    public enum MoveTargetType
    {
        Fix,
        Mine,
        Target,
        Other,
        Free

    }
    public override void OnGraphStart(Playable playable)
    {
    }

    public void PlaySpines(bool isAfter = false)
    {

        int count = 1;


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

        if (animationName ==  AnimationName.NONE)
        {
            switch (playType)
            {
                case PlayType.Main:
                    targetController.PlayAnimation(SpineController.mainTrackIndex, animationReference, execAnimationLoop);
                    break;
                case PlayType.Sub:
                    targetController.PlayAnimation(SpineController.subTrackIndex, animationReference, execAnimationLoop);
                    break;
            }
        }
        else
        {
            if (isAfter)
            {
                switch (playType)
                {
                    case PlayType.Main:
                        targetController.PlayAnimation(SpineController.mainTrackIndex, afterAnimationName.ToString(), execAfterAnimationLoop);
                        break;
                    case PlayType.Sub:
                        targetController.PlayAnimation(SpineController.subTrackIndex, afterAnimationName.ToString(), execAfterAnimationLoop);
                        break;
                }
            }
            else
            {
                switch (playType)
                {
                    case PlayType.Main:
                        targetController.PlayAnimation(SpineController.mainTrackIndex, animationName.ToString(), execAnimationLoop);
                        break;
                    case PlayType.Sub:
                        targetController.PlayAnimation(SpineController.subTrackIndex, animationName.ToString(), execAnimationLoop);
                        break;
                }
            }
        }
        //反転処理
        if (!isAfter && FlipX)
            targetController.FlipX = !targetController.FlipX;
    }
}