using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[TrackColor(0.788f, 0.803f, 0.047f)]
[TrackClipType(typeof(SpineBoneControlClip))]
//[TrackBindingType(typeof(UiControlInstanceObject))]
public class SpineBoneControlTrack : BaseControlTrack
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<SpineBoneControlMixerBehaviour>.Create(graph, inputCount);
        mixer.GetBehaviour().Clips = new List<TimelineClip>(GetClips());
        return mixer;
    }

}
