using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ScriptableObjectManager : AssetsManagerBase
{
    public static ScriptableObjectManager Instance { get; private set; }

    private int _cnt = 0;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }

    //シンプルにScriptableObjectを返す
    public void GetScriptableObject(string url, Action<ScriptableObject> OnComplete)
    {
        _cnt++;
        LoadScriptableObject("a" + _cnt, url, (so) => {
            OnComplete?.Invoke(so);
        });
    }

    public void GetGroupScriptableObject(string assetLabel, Action<IList<ScriptableObject>> OnComplete)
    {
        _cnt++;
        AssetLabelReference temp = new AssetLabelReference();
        temp.labelString = assetLabel;
        LoadGroupScriptableObject(temp, (so) =>
        {
            OnComplete?.Invoke(so);
        });
    }

    /// <summary>
    /// 内部か外部かからScriptableObjectを返す
    /// </summary>
    /// <param name="url"></param>
    /// <param name="OnComplete"></param>
    private void LoadScriptableObject(string iid, string url, Action<ScriptableObject> OnComplete)
    {
        
        //Addressables
        AddressablesManager.Instance.LoadScriptableObject(
            url,
            (result) => {
                OnComplete(result);
            }
            );
        
        //if (url.Contains("Scriptable/"))
        //{
        //    //Addressables
        //    AddressablesManager.Instance.LoadScriptableObject(
        //        url,
        //        (result) => {
        //            OnComplete(result);
        //        }
        //        );
        //}
        //else if (!url.Contains("http"))
        //{
        //    //そもそもResourcesのローカルファイルならそっち
        //    AssetsResourcesLoader(iid, url, (asset) => {
        //        if (CoroutinePointa.ContainsKey(iid)) CoroutinePointa.Remove(iid);

        //        DebugLogger.Log("asset type " + asset.GetType() + " " + asset.name);
        //        ScriptableObject so = asset as ScriptableObject;
        //        OnComplete(so);
        //    });
        //}
        //else
        //{
        //    AssetsDownLoader(iid, url, (AssetsBytes) => {
        //        if (CoroutinePointa.ContainsKey(iid)) CoroutinePointa.Remove(iid);

        //        var assetBundle = AssetBundle.LoadFromMemory(AssetsBytes);
        //        ScriptableObject so = assetBundle.LoadAsset<ScriptableObject>(name);
        //        assetBundle.Unload(false);

        //        OnComplete(so);
        //    });
        //}
    }

    private void LoadGroupScriptableObject(AssetLabelReference assetLabel, Action<IList<ScriptableObject>> OnComplete)
    {
        AddressablesManager.Instance.LoadGroupScriptableObject(
            assetLabel,
            (result) =>
            {
                OnComplete(result);
            }
            );
    }
}
