using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using UnityEngine;
using UnityEngine.UI;

public class SoundAssetsManager : AssetsManagerBase
{

    public static SoundAssetsManager Instance { get; private set; }

    private int _cnt = 0;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }




    //シンプルにAudioClipを返す
    public void GetAudioClip(string url, Action<AudioClip> OnComplete)
    {
        _cnt++;
        LoadAudio("a" + _cnt, url, (clip) => {
            OnComplete?.Invoke(clip);
        });
    }


    /// <summary>
    /// 画像
    /// </summary>
    public void PlayLoadSe(string url, Action onComplete = null)
    {
        _cnt++;
        LoadAudio("a" + _cnt, url, (clip)=> {
            SoundManager.Instance.PlaySe(clip);
            onComplete?.Invoke();
        });

    }

    /// <summary>
    /// 内部か外部かからAudioClipを返す
    /// </summary>
    /// <param name="url"></param>
    /// <param name="OnComplete"></param>
    private void LoadAudio(string iid, string url, Action<AudioClip> OnComplete)
    {
        if (url.Contains("Addressables/"))
        {
            //Addressables
            AddressablesManager.Instance.LoadAudioClip(
                url,
                (result) => {
                    OnComplete(result);
                }
                );
        }
        else if (!url.Contains("http"))
        {
            //そもそもResourcesのローカルファイルならそっち
            AssetsResourcesLoader(iid, url, (asset) => {
                if (CoroutinePointa.ContainsKey(iid)) CoroutinePointa.Remove(iid);

                DebugLogger.Log("asset type " + asset.GetType() + " " + asset.name);
                AudioClip clip = asset as AudioClip;
                OnComplete(clip);
            });
        }
        else
        {
            AssetsDownLoader(iid, url, (AssetsBytes) => {
                if (CoroutinePointa.ContainsKey(iid)) CoroutinePointa.Remove(iid);

                var assetBundle = AssetBundle.LoadFromMemory(AssetsBytes);
                AudioClip clip = assetBundle.LoadAsset<AudioClip>(name);
                assetBundle.Unload(false);

                OnComplete(clip);
            });
        }
    }







}
