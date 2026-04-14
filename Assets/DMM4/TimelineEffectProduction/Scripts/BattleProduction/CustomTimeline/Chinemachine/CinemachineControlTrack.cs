using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using static Cinemachine.CinemachineBrain;

[Serializable]
[TrackColor(0.584f, 0.392f, 0.803f)]
[TrackClipType(typeof(CinemachineControlClip))]
[TrackBindingType(typeof(Cinemachine.CinemachineBrain))]
public class CinemachineControlTrack : BaseControlTrack
{
    
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<CinemachineControlMixerBehaviour>.Create(graph, inputCount);
        mixer.GetBehaviour().Clips = new List<TimelineClip>(GetClips());
        return mixer;
    }

}
