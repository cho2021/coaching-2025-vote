using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[TrackColor(0.2f, 0.63f, 1.0f)] // Ç±ÇÃÇ†ÇΩÇËÇÕGUIÇÃå©ÇΩñ⁄Ç‚êßñÒèåè
[TrackClipType(typeof(BaseClip))]
//[TrackBindingType(typeof(UiControlInstanceObject))]
public class BaseControlTrack : TrackAsset 
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<BaseMixerBehaviour>.Create(graph, inputCount);
        mixer.GetBehaviour().Clips = new List<TimelineClip>(GetClips());
        mixer.GetBehaviour().director = go.GetComponent<PlayableDirector>();
        return mixer;
    }
    //public void SetDirector(PlayableDirector director)
    //{
    //    //mixer.GetBehaviour().director = director;
    //    return;
    //}
}
