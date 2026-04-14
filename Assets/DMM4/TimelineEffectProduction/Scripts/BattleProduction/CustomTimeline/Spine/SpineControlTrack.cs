using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[TrackColor(0.929f, 0.349f, 0.588f)]
[TrackClipType(typeof(SpineControlClip))]
//[TrackBindingType(typeof(UiControlInstanceObject))]
public class SpineControlTrack : BaseControlTrack 
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<SpineControlMixerBehaviour>.Create(graph, inputCount);
        mixer.GetBehaviour().Clips = new List<TimelineClip>(GetClips());
        return mixer;
    }

}
