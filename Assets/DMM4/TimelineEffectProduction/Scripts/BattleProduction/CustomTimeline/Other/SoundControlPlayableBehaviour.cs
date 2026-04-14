using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class SoundControlPlayableBehaviour : BasePlayableBehaviour
{
    [Header("再生ID")]
    public int PlayId;

    [Header("再生する音")]
    public AudioClip audio;
    //[Serializable]
    //public enum TargetType
    //{
    //    One,
    //    All
    //}
    //[Header("対象Index")]
    //public int TargetIndex;


    //[Header("生成タイプ")]
    //public GenerateType generateType;

    //private List<Action> Reactions = new List<Action>();

    public AudioSource audioSource;

    private int roopIndex = 0;

    //public enum GenerateType
    //{
    //    Solo,
    //    Multi,

    //}
    public void SetAudio()
    {
    }

    public void PlayAudio()
    {
        audioSource.PlayOneShot(audio);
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
            //if (targetType == TargetType.All)
            //{
                //roopIndex++;

                //if (roopIndex >= Reactions.Count)
                //{
                //    roopIndex = 0;
                //}
            //}


        }
    }
}