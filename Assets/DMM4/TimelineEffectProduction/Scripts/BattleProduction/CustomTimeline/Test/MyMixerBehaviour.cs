using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
/// <summary> トラックの振る舞い </summary>
public class MyMixerBehaviour : PlayableBehaviour
{
    public List<TimelineClip> Clips;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        var trackBinding = playerData as TestInstanceObject; // タイムラインインスタンス
        if (trackBinding == null)
            return;

        double time = trackBinding.Director.time;
        for (int i = 0; i < Clips.Count; i++)
        {
            var clip = Clips[i];
            var playableInput = (ScriptPlayable<MyPlayableBehaviour>)playable.GetInput(i);
            var input = playableInput.GetBehaviour();
            if (clip.start <= time && time <= clip.end) // クリップ時間のみ再生
                trackBinding.OnEvent(input.PlayId);
        }
    }
}