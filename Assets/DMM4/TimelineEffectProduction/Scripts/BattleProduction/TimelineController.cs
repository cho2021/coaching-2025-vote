using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Spine.Unity.Playables;
using Spine.Unity;

public class TimelineController : MonoBehaviour
{



    public PlayableDirector playableDirector;






    //必要なアセットリストのスクリプタブルオブジェクト→初期ロード等を行っておけるように
    //解放はアセットのマネージャークラスとかで想定


    void Start()
    {
        TimelineAsset timelineAsset = (TimelineAsset)playableDirector.playableAsset;
        foreach (var track in timelineAsset.GetOutputTracks())
        {
            if (!(track is SpineAnimationStateTrack))
                continue;
            foreach (var clip in track.GetClips())
            {
                var spineClip = clip.asset as SpineAnimationStateClip;
                var clipName = spineClip.template.animationReference.Animation.Name;
                var animationClip = Resources.Load<AnimationReferenceAsset>("ReferenceAssets/" + clipName);
                spineClip.template.animationReference = animationClip;
            }
        }



        Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void Play()
    {
        //playableDirector.Play();
    }

}
