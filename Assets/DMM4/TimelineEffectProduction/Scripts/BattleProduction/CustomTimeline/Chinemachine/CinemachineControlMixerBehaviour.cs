using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using static CinemachineControlPlayableBehaviour;

public class CinemachineControlMixerBehaviour : BaseMixerBehaviour
{
    protected int ActiveIndex = -1;

    public List<TimelineClip> Clips { get; internal set; }

    public Dictionary<int, CinemachineVirtualCamera> CinemachineVirtualCameras = new Dictionary<int, CinemachineVirtualCamera>();


    private CinemachineBrainParamater defaultParamator = null;
    private CinemachineBrain targetBrain =  null;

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
                    OnClipEnable(playable.GetInput(ActiveIndex), ActiveIndex, inputWeight, playerData as CinemachineBrain);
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
        if(ActiveIndex >= 0)
        {
            OnClipPlaying(playable.GetInput(ActiveIndex));
        }


    }

    public override void OnGraphStop(Playable playable)
    {
#if UNITY_EDITOR 
        if (!EditorApplication.isPlaying)
        {
            return;
        }

#endif
        if (targetBrain == null)
        {
            return;
        }
        foreach (var t in CinemachineVirtualCameras)
        {
            if(t.Value != null && t.Value.gameObject != null)
               GameObject.Destroy(t.Value.gameObject);
        }
        CinemachineVirtualCameras.Clear();
        CinemachineVirtualCameras = null;

        targetBrain.m_BlendUpdateMethod = defaultParamator.m_BlendUpdateMethod;
        targetBrain.m_CustomBlends = defaultParamator.m_CustomBlends;
        targetBrain.m_DefaultBlend = defaultParamator.m_DefaultBlend;
        targetBrain.m_IgnoreTimeScale = defaultParamator.m_IgnoreTimeScale;
        targetBrain.m_UpdateMethod = defaultParamator.m_UpdateMethod;
    }

    // トラックの最初のフレームで呼ばれる        
    protected override void OnTrackStart(Playable playable)
    {


    }

    // あるクリップが再生された最初のフレームで呼ばれる
    // エディタ上では、指しているクリップが代わった場合に都度呼ばれる
    protected virtual void OnClipEnable(Playable playable, int enabledIndex, float weight, CinemachineBrain cinemachineBrain)
    {
        var playableInput = (ScriptPlayable<CinemachineControlPlayableBehaviour>)playable;
        var cinemachinePlayable = playableInput.GetBehaviour();
        if (defaultParamator == null)
        {
            defaultParamator = new CinemachineBrainParamater()
            {
                m_BlendUpdateMethod = cinemachineBrain.m_BlendUpdateMethod,
                m_CustomBlends = cinemachineBrain.m_CustomBlends,
                m_DefaultBlend = cinemachineBrain.m_DefaultBlend,
                m_IgnoreTimeScale = cinemachineBrain.m_IgnoreTimeScale,
                m_UpdateMethod = cinemachineBrain.m_UpdateMethod
            };

            targetBrain = cinemachineBrain;
        }
        if (playableInput.GetBehaviour().cinemachineBrainParamater != null)
        {
            var paramater = cinemachinePlayable.cinemachineBrainParamater;
            targetBrain.m_BlendUpdateMethod = paramater.m_BlendUpdateMethod;
            targetBrain.m_CustomBlends = paramater.m_CustomBlends;
            targetBrain.m_DefaultBlend = paramater.m_DefaultBlend;
            targetBrain.m_IgnoreTimeScale = paramater.m_IgnoreTimeScale;
            targetBrain.m_UpdateMethod = paramater.m_UpdateMethod;
        }
        if(!CinemachineVirtualCameras .ContainsKey(cinemachinePlayable.CameraIndex))
        {
            var target = cinemachinePlayable.cinemachineVirtualCamera;
            CinemachineVirtualCameras.Add(cinemachinePlayable.CameraIndex, target);
        }
        else
        {
            cinemachinePlayable.cinemachineVirtualCamera = CinemachineVirtualCameras[cinemachinePlayable.CameraIndex];
        }

        if (CinemachineVirtualCameras[cinemachinePlayable.CameraIndex] != null)
        {
            CinemachineVirtualCameras[cinemachinePlayable.CameraIndex].gameObject.SetActive(true);
        }
        playableInput.GetBehaviour().PlayCameras();


    }

    // クリップのあるフレームから、クリップのないフレームへ移った場合に呼ばれる
    // エディタ上では、指しているクリップがなくなった場合に都度呼ばれる
    protected override void OnClipDisable(Playable playable, int disabledIndex)
    {
    }

    // あるクリップの最後のフレームで呼ばれる
    protected override void OnClipEnded(Playable inputPlayable)
    {
        var playableInput = (ScriptPlayable<CinemachineControlPlayableBehaviour>)inputPlayable;
        var cinemachinePlayable = playableInput.GetBehaviour();

        if (CinemachineVirtualCameras != null &&CinemachineVirtualCameras.Count>cinemachinePlayable.CameraIndex && CinemachineVirtualCameras[cinemachinePlayable.CameraIndex] != null)
        {
            CinemachineVirtualCameras[cinemachinePlayable.CameraIndex].gameObject.SetActive(false);
        }
    }

    public void OnClipPlaying(Playable playable)
    {

        var playableInput = (ScriptPlayable<CinemachineControlPlayableBehaviour>)playable;


        playableInput.GetBehaviour().ProcessFrameCameras(GetPlayableProgress(playable));
    }

    private float GetPlayableProgress(Playable playable)
    {
        var getTime = playable.GetTime();
        var duration = playable.GetDuration();
        var progress = Mathf.Clamp01((float)(getTime / duration));

        return progress;
    }
}