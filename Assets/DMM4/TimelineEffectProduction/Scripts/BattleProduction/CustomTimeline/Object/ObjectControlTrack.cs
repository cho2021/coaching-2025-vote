using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[TrackColor(0.27f, 0.858f, 0.878f)]
[TrackClipType(typeof(ObjectControlClip))]
//[TrackBindingType(typeof(UiControlInstanceObject))]
public class ObjectControlTrack : BaseControlTrack
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<ObjectControlMixerBehaviour>.Create(graph, inputCount);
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
