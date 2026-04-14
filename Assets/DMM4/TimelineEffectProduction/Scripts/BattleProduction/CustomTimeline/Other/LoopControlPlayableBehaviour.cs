using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class LoopControlPlayableBehaviour : BasePlayableBehaviour
{
    [Header("ループ数")]
    public int loopNum;

    [Header("ループタイプ")]
    public LoopType loopType; 

    [Serializable]
    public enum LoopType
    {
        Set,
        TargetNum
    }

    private int index = 0;
    [NonSerialized]
    public PlayableDirector director;


    private int roopIndex = 0;
    private List<GameObject> targetObjs;

    //[Serializable]
    //public enum ControlType
    //{
    //    Generate,
    //    Move
    //}
    //public enum ObjectPosition
    //{
    //    Mine,
    //    Target,
    //    Other,//マスとかなんとかを指定できる想定
    //    Free

    //}
    //public enum GenerateType
    //{
    //    Solo,
    //    Multi,

    //}

    public void SetTargetObjs(List<GameObject> _targetObjs)
    {
        targetObjs = _targetObjs;
    }
    public override void OnGraphStart(Playable playable)
    {

    }

    public void PlayObjects()
    {
        
    }


    public void ProcessFrameObjects(float progress)
    {

    }


    public void DeleteObjs()
    {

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

            roopIndex++;
            switch (loopType)
            {
                case LoopType.Set:
                    if (roopIndex >= loopNum)
                    {
                        return;
                    }
                    break;
                case LoopType.TargetNum:
                    if (roopIndex >= targetObjs.Count)
                    {
                        return;
                    }
                    break;
            }
            //ループ判定

            if (roopIndex < targetObjs.Count)
            {
                director.time -= playable.GetDuration();
            }
        }
    }
}