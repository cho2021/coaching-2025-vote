using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using static TimelineManager;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class TestPlayableBehaviour : BasePlayableBehaviour
{

    public Vector3 vector3;

    private Vector3 baseVector3;

    [NonSerialized]
    public PlayableDirector director;


    private int roopIndex = 0;
    private GameObject mine;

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
    //    Grid,//マス指定　大体中心に行かせたい用
    //    Other,//他の物を指定できる想定 未定
    //    Free

    //}
    //public enum GenerateType
    //{
    //    Solo,
    //    Multi,

    //}
    public override void OnGraphStart(Playable playable)
    {
    }

    public void PlayObjects()
    {
        baseVector3 = mine.transform.localPosition;
    }


    public void ProcessFrameObjects(float progress)
    {

        Debug.Log(vector3);

        mine.transform.localPosition = vector3;
    }

    public void DeleteObjs()
    {
        mine.transform.localPosition = baseVector3;

#if UNITY_EDITOR
        //プレイ中でなければ処理を行わない
        if (!EditorApplication.isPlaying)
        {
            return;
        }
#endif
        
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
      
    }

    public void SetObjs(GameObject baseObj, List<GameObject> targetObjs)
    {
        mine = baseObj;
    }
}