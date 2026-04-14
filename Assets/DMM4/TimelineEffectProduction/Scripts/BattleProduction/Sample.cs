using Spine.Unity;
using Spine.Unity.Playables;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class Sample : MonoBehaviour
{
    public string spineName;
    public GameObject spine;
    void Start()
    {
        PlayableDirector timeline = GetComponent<PlayableDirector>();
        SkeletonAnimation spineObject = spine.GetComponent<SkeletonAnimation>();

        // タイムラインインスタンスの設定
        foreach (var playableAssetOutput in timeline.playableAsset.outputs)
        {
            if (playableAssetOutput.streamName == "Spine Animation Track" ||
                playableAssetOutput.streamName == "Spine Animation State Track")
            {
                timeline.SetGenericBinding(playableAssetOutput.sourceObject, spineObject);
            }
        }

        // アニメーションクリップの設定
        TimelineAsset timelineAsset = (TimelineAsset)timeline.playableAsset;
        foreach (var track in timelineAsset.GetOutputTracks())
        {
            if (!(track is SpineAnimationStateTrack))
                continue;
            foreach (var clip in track.GetClips())
            {
                var spineClip = clip.asset as SpineAnimationStateClip;
                var clipName = spineClip.template.animationReference.Animation.Name;
                var animationClip = Resources.Load<AnimationReferenceAsset>("ReferenceAssets/"+clipName);
                spineClip.template.animationReference = animationClip;
            }
        }
    }
}
