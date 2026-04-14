using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class ReactionControlPlayableBehaviour : BasePlayableBehaviour
{
    [Header("再生ID")]
    public int PlayId;
    [Header("対象数")]
    public TargetType targetType;

    //[Serializable]
    //public enum TargetType
    //{
    //    One,
    //    All
    //}
    [Header("対象Index")]
    public int TargetIndex;


    [Header("生成タイプ")]
    public GenerateType generateType;

    private List<Action> Reactions = new List<Action>();

    private int roopIndex = 0;

    //public enum GenerateType
    //{
    //    Solo,
    //    Multi,

    //}
    public void SetReactions(List<Action> reactions)
    {
        Reactions = reactions;
    }

    public void PlayReactions()
    {
        int count = 1;
        if (generateType == GenerateType.Solo)
        {
            count = 1;
        }
        else
        {
            count = Reactions.Count;
        }
        for (int i = 0; i < Reactions.Count; i++)
        {
            int targetIndex = generateType == GenerateType.Solo ? TargetIndex+ roopIndex : i;
            if (Reactions.Count <= targetIndex)
                continue;
            var react = Reactions[targetIndex];
            react?.Invoke();
        }
    }
    public override void OnGraphStart(Playable playable)
    {
       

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
            if (targetType == TargetType.All)
            {
                roopIndex++;

                if (roopIndex >= Reactions.Count)
                {
                    roopIndex = 0;
                }
            }
        }
    }
}