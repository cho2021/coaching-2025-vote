using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animation))]

public class CanvasStateController : MonoBehaviour
{
    [SerializeField]
    public Texture BgTexture = null;

    [SerializeField]
    public AnimationClip AnimationIn;

    [SerializeField]
    public AnimationClip AnimationOut;

    private Animation _animation;

    /// <summary>
    /// Canvas表示時にやりたいこと
    /// </summary>
    public UnityEvent OnEnableAction;

    /// <summary>
    /// 画面In演出時にやりたいこと
    /// </summary>
    public UnityEvent OnAnimInAction;

    /// <summary>
    /// 画面Out演出時にやりたいこと
    /// </summary>
    public UnityEvent OnAnimOutAction;

    /// <summary>
    /// Canvas非表示時にやりたいこと
    /// </summary>
    public UnityEvent OnDisableAction;

    //継承先のInitフラグ
    private bool _IsInit = false;
    public bool IsInit { 
        get { return _IsInit; }
        set { _IsInit = value; } 
    }

    private void Awake()
    {
        _animation = gameObject.GetComponent<Animation>();

#if UNITY_EDITOR
        NativeLeakDetection.Mode = NativeLeakDetectionMode.EnabledWithStackTrace;
#endif
    }

    public void PlayAnimationIn(Action onPlay = null, Action onComplete = null)
    {
        DebugLogger.Log("PlayAnimationIn");
        PlayAnimation(AnimationIn, onPlay, onComplete);
    }
    public void PlayAnimationOut(Action onPlay = null, Action onComplete = null)
    {
        DebugLogger.Log("PlayAnimationOut");
        PlayAnimation(AnimationOut, onPlay, onComplete);
    }

    private void PlayAnimation(AnimationClip anim, Action onPlay = null, Action onComplete=null)
    {
        if(anim == null)
        {
            onComplete?.Invoke();
            return;
        }

        anim.legacy = true;
        anim.wrapMode = WrapMode.Once;

        StartCoroutine(PlayAnimationCoroutine(anim, onPlay, onComplete));
    }

    IEnumerator PlayAnimationCoroutine(AnimationClip anim, Action onPlay = null, Action onComplete=null)
    {
        //DebugLogger.Log("PlayAnimationCoroutine");

        onPlay?.Invoke();

        _animation.AddClip(anim, anim.name);
        _animation.Play(anim.name);

        //再生後は1フレーム待つ
        yield return null;

        while (_animation.isPlaying)
        {
            //DebugLogger.Log("_animation.isPlaying " + anim.name);
            yield return null;
        }

        //_animation.RemoveClip(anim);

        onComplete?.Invoke();

        yield break;
    }



}
