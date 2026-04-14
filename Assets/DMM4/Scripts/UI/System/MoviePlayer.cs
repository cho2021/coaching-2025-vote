using Naninovel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using AwsUtil;

public class MoviePlayer
{
    public GameObject gameObject;

    private RawImage _rawImage;
    public RawImage rawImage
    {
        get
        {
            if (_rawImage == null) _rawImage = gameObject.GetComponent<RawImage>();
            if (_rawImage == null)
            {
                gameObject.AddComponent<RawImage>();
                _rawImage = gameObject.GetComponent<RawImage>();
            }
            return _rawImage;
        }
    }

    private VideoPlayer _videoPlayer;
    public VideoPlayer videoPlayer
    {
        get
        {
            if (_videoPlayer == null) _videoPlayer = gameObject.GetComponent<VideoPlayer>();
            if (_videoPlayer == null)
            {
                gameObject.AddComponent<VideoPlayer>();
                _videoPlayer = gameObject.GetComponent<VideoPlayer>();
            }
            return _videoPlayer;
        }
    }

    public string url;
    public Action OnLoaded;
    public Action OnPlayStart;
    public Action OnPlayFinish;
    private bool isLoadAndPlay = false;

    public enum VideoPlayerType { 
        Once,
        Loop
    }

    public MoviePlayer(GameObject _obj, string _url, bool reset = false, VideoPlayerType videoPlayerType = VideoPlayerType.Loop)
    {
        gameObject = _obj;
        url = _url;
        _ = init(reset, videoPlayerType);
    }

    async UniTask init(bool reset, VideoPlayerType videoPlayerType)
    {
        if (reset && videoPlayer != null)
        {
            GameObject.Destroy(gameObject.GetComponent<VideoPlayer>());
            _videoPlayer = null;
            videoPlayer.targetTexture = null;
            rawImage.texture = videoPlayer.targetTexture;
            rawImage.enabled = false;

            await UniTask.DelayFrame(1);
        }

        //if (!videoPlayer.isPrepared)
        if (videoPlayer.url == "")
        {
            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = AwsUtil.CloudFrontRequestURL.CreateURL(url);
            DebugLogger.Log($"[MoviePlayer]url:{videoPlayer.url}");
            videoPlayer.isLooping = (videoPlayerType == VideoPlayerType.Loop);
            videoPlayer.playOnAwake = false;

            videoPlayer.prepareCompleted += OnCompletePrepare;
            videoPlayer.started += OnStarted;
            videoPlayer.loopPointReached += OnLoopPointReached;

            videoPlayer.targetTexture = new RenderTexture(Screen.width, Screen.height, 24); //今の画面サイズからRenderTexture動的生成
            rawImage.texture = videoPlayer.targetTexture;
            rawImage.enabled = false;
        }
    }

    /// <summary>
    /// ロードして再生
    /// </summary>
    public void Play()
    {
        isLoadAndPlay = true;
        if (!videoPlayer.isPrepared)
        {
            DebugLogger.Log($"[MoviePlayer]Play !isPrepared");
            videoPlayer.Prepare();
        }
        else
        {
            DebugLogger.Log($"[MoviePlayer]Play ok");
            videoPlayer.Play();
            rawImage.enabled = true;
        }
    }

    /// <summary>
    /// ロードのみ
    /// </summary>
    public void Load()
    {
        isLoadAndPlay = false;
        if (!videoPlayer.isPrepared)
        {
            videoPlayer.Prepare();
        }
        else
        {
            videoPlayer.Pause();
            rawImage.enabled = false;
        }
    }

    void OnStarted(VideoPlayer videoPlayer)
    {
        OnPlayStart?.Invoke();
    }
    void OnCompletePrepare(VideoPlayer videoPlayer)
    {
        OnLoaded?.Invoke();
        if (isLoadAndPlay)
        {
            videoPlayer.Play();
            rawImage.enabled = true;
        }
        else
        {
            videoPlayer.Pause();
        }
    }
    void OnLoopPointReached(VideoPlayer videoPlayer)
    {
        OnPlayFinish?.Invoke();
    }
}