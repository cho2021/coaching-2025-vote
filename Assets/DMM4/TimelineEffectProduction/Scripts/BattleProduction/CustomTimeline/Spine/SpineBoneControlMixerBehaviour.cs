using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SpineBoneControlMixerBehaviour : BaseMixerBehaviour
{


    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        var time = playable.GetTime();
        if (time <= 0)
        {
            OnTrackStart(playable);
        }
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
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
                    OnClipEnable(playable.GetInput(ActiveIndex), ActiveIndex, inputWeight);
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
    public void OnClipPlaying(Playable playable)
    {

        var playableInput = (ScriptPlayable<SpineBoneControlPlayableBehaviour>)playable;


        playableInput.GetBehaviour().ProcessFrameObjects(GetPlayableProgress(playable));


    }

    // トラックの最初のフレームで呼ばれる        
    protected virtual void OnTrackStart(Playable playable)
    {
    }

    // あるクリップが再生された最初のフレームで呼ばれる
    // エディタ上では、指しているクリップが代わった場合に都度呼ばれる
    protected virtual void OnClipEnable(Playable playable, int enabledIndex, float weight)
    {
        var playableInput = (ScriptPlayable<SpineBoneControlPlayableBehaviour>)playable;

        playableInput.GetBehaviour().PlaySpines();
    }

    // クリップのあるフレームから、クリップのないフレームへ移った場合に呼ばれる
    // エディタ上では、指しているクリップがなくなった場合に都度呼ばれる
    protected virtual void OnClipDisable(Playable playable, int disabledIndex)
    {
    }

    // あるクリップの最後のフレームで呼ばれる
    protected virtual void OnClipEnded(Playable inputPlayable)
    {
      
        var playableInput = (ScriptPlayable<SpineBoneControlPlayableBehaviour>)inputPlayable;

        playableInput.GetBehaviour().StopSpines();
    }
    private float GetPlayableProgress(Playable playable)
    {
        var getTime = playable.GetTime();
        var duration = playable.GetDuration();
        var progress = Mathf.Clamp01((float)(getTime / duration));

        return progress;
    }
}