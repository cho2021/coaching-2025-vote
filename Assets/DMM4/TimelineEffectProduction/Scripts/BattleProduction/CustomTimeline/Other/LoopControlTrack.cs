using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[TrackColor(0.184f, 0.25f, 0.788f)]
[TrackClipType(typeof(LoopControlClip))]
//[TrackBindingType(typeof(UiControlInstanceObject))]
public class LoopControlTrack : BaseControlTrack
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<LoopControlMixerBehaviour>.Create(graph, inputCount);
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
