using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[TrackColor(0.909f, 0.407f, 0.172f)] // ‚±‚Ì‚ ‚½‚è‚ÍGUI‚ÌŒ©‚½–Ú‚â§–ñğŒ
[TrackClipType(typeof(UiControlClip))]
[TrackBindingType(typeof(Transform))] //ui‚Ìe
public class UiControlTrack : BaseControlTrack
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<UiControlMixerBehaviour>.Create(graph, inputCount);
        mixer.GetBehaviour().Clips = new List<TimelineClip>(GetClips());
        return mixer;
    }

}
