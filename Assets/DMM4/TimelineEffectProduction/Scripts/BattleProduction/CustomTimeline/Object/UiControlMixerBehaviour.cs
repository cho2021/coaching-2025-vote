using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class UiControlMixerBehaviour : BaseMixerBehaviour
{

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {

        //var trackBinding = playerData as TimelineClip; // タイムラインインスタンス
        //if (trackBinding == null)
        //    return;

        //switch(trackBinding)

        //double time = trackBinding.Director.time;
        //for (int i = 0; i < Clips.Count; i++)
        //{
        //    var clip = Clips[i];
        //    var playableInput = (ScriptPlayable<UiControlPlayableBehaivour>)playable.GetInput(i);
        //    var input = playableInput.GetBehaviour();
        //    if (clip.start <= time && time <= clip.end) // クリップ時間のみ再生
        //        trackBinding.OnEvent(input.PlayId);
        //}


        {
#if UNITY_EDITOR
            //プレイ中でなければ処理を行わない
            if (!EditorApplication.isPlaying)
            {
                return;
            }

#endif
            if (ActiveIndex >= 0)
            {
                var inputPlayable = playable.GetInput(ActiveIndex);
                if (inputPlayable.GetPlayState() == PlayState.Paused && inputPlayable.GetTime() > 0f)
                {
                    OnClipEnded(inputPlayable);
                }
            }

            var presented = false;
            var inputCount = playable.GetInputCount();
            for (var i = 0; i < inputCount; i++)
            {
                var inputWeight = playable.GetInputWeight(i);
                if (inputWeight > 0f)
                {
                    if (ActiveIndex != i)
                    {
                        ActiveIndex = i;
                        OnClipEnable(playable.GetInput(ActiveIndex), ActiveIndex, inputWeight, playerData as Transform);
                    }
                    presented = true;
                    break;
                }
            }

            // クリップのないフレーム
            if (!presented && ActiveIndex >= 0)
            {
                OnClipDisable(playable, ActiveIndex);
                ActiveIndex = -1;
            }
            if (ActiveIndex >= 0)
            {
                OnClipPlaying(playable.GetInput(ActiveIndex));
            }
        }
    }

    protected void OnClipEnable(Playable playable, int enabledIndex, float weight, Transform uiParaent)
    {
        var playableInput = (ScriptPlayable<UiControlPlayableBehaviour>)playable;


        //クリップもってきて？
        playableInput.GetBehaviour().PlayObjects(uiParaent);

    }

    public override void OnClipPlaying(Playable playable)
    {

        //var playableInput = (ScriptPlayable<UiControlPlayableBehaviour>)playable;


        //playableInput.GetBehaviour().ProcessFrameObjects(GetPlayableProgress(playable));


    }
    protected override void OnClipEnded(Playable playable)
    {
        var playableInput = (ScriptPlayable<UiControlPlayableBehaviour>)playable;


        //クリップもってきて？
        playableInput.GetBehaviour().EndObjects();
    }
}