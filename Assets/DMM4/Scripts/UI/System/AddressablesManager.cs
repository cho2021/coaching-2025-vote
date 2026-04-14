using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Assertions;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using UnityEngine.Video;

public class AddressablesManager : MonoBehaviour
{
    public static AddressablesManager Instance { get; private set; }

    private const string DOMAIN_REPLACE_WORD = "DefineResourcesURL";//AddressableProfileより。[]は勝手に外れるのでこれで…
    
    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;


    }

    /// <summary>
    /// Prefabsのロード
    /// </summary>
    /// <param name="AddressableName">AddressablesのName</param>
    /// <param name="OnComplete"></param>
    public void LoadPrefabs(string AddressableName, Action<GameObject> OnComplete)
    {
        StartCoroutine(LoadAddressableCol<GameObject>(AddressableName, (result)=> {

            //実体化
            GameObject obj = Instantiate(result,  new Vector3(0f, 0f, 0f), Quaternion.identity);
            obj.name = obj.name.Replace("(Clone)", "");
            OnComplete(obj);

        }));
    }


    /// <summary>
    /// AudioClipのロード
    /// </summary>
    /// <param name="AddressableName">AddressablesのName</param>
    /// <param name="OnComplete"></param>
    public void LoadAudioClip(string AddressableName, Action<AudioClip> OnComplete)
    {
        StartCoroutine(LoadAddressableCol<AudioClip>(AddressableName, (result) => {
            OnComplete(result);
        }));
    }


    public void LoadScriptableObject(string AddressableName, Action<ScriptableObject> OnComplete)
    {
        StartCoroutine(LoadAddressableCol<ScriptableObject>(AddressableName, (result) => {
            OnComplete(result);
        }));
    }

    public void LoadGroupScriptableObject(AssetLabelReference assetLabel, Action<IList<ScriptableObject>> OnComplete)
    {
        StartCoroutine(LoadAddressableCol<ScriptableObject>(assetLabel, (result) => {
            OnComplete(result);
        }));
    }

    /// <summary>
    /// Textureのロード
    /// </summary>
    /// <param name="AddressableName">AddressablesのName</param>
    /// <param name="OnComplete"></param>
    public void LoadTexture2D(string AddressableName, Action<Texture2D> OnComplete)
    {
        StartCoroutine(LoadAddressableCol<Texture2D>(AddressableName, (result) => {
            OnComplete(result);
        }));
    }


    /// <summary>
    /// VideoClipのロード
    /// </summary>
    /// <param name="AddressableName">AddressablesのName</param>
    /// <param name="OnComplete"></param>
    public void LoadVideoClip(string AddressableName, Action<VideoClip> OnComplete)
    {
        StartCoroutine(LoadAddressableCol<VideoClip>(AddressableName, (result) => {
            OnComplete(result);
        }));
    }







    IEnumerator LoadAddressableCol<T>(string AddressablePath, Action<T> OnComplete)
    {
        DebugLogger.Log("LoadAddressableCol " + AddressablePath);

        //URLセット用処理
        SetInternalIdTransformFunc();

        DebugLogger.Log("LoadAddressableCol " + AddressablePath);

        //AssetsのDL
        var handle = Addressables.LoadAssetAsync<T>(AddressablePath);

        while (!handle.IsDone) { yield return null; }
        
        DebugLogger.Log("LoadAddressableCol IsDone");

        OnComplete(handle.Result);

        yield break;
    }

    IEnumerator LoadAddressableCol<T>(AssetLabelReference assetLabel,Action<IList<T>> OnComplete)
    {
        //AssetsのDL
        var handle = Addressables.LoadAssetsAsync<T>(assetLabel, null);
        while (!handle.IsDone) { yield return null; }
        OnComplete(handle.Result);
        yield break;
    }
    

    public void UpdateCatalog()
    {
        StartCoroutine(UpdateCatalogCol());
    }
    //IEnumerator ClearCatalogCol()
    //{
    //    var path = $"{Application.persistentDataPath}/com.unity.addressables";
    //    var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);

    //    foreach (var file in files)
    //    {
    //        File.Delete(file);
    //    }

    //    yield return new WaitForSeconds(1f);

    //    Addressables.UpdateCatalogs(true);

    //    //ダウンロード済みのを削除
    //    Addressables.ClearDependencyCacheAsync(true);

    //    yield return new WaitForSeconds(1f);

    //    StartCoroutine(UpdateCatalogCol());

    //    yield break;
    //}
    IEnumerator UpdateCatalogCol()
    {
        DebugLogger.Log("UpdateCatalogCol");

        //URLセット用処理
        SetInternalIdTransformFunc();

        DebugLogger.Log("Addressables BuildPath " + Addressables.BuildPath);
        DebugLogger.Log("Addressables LibraryPath " + Addressables.LibraryPath);
        DebugLogger.Log("Addressables PlayerBuildDataPath " + Addressables.PlayerBuildDataPath);
        DebugLogger.Log("Addressables RuntimePath " + Addressables.RuntimePath);
        DebugLogger.Log("Addressables ResourceLocators " + Addressables.ResourceLocators);

        //更新チェック
        // 変更されたカタログのロケータID一覧を取得
        var checkUpdatesHandle = Addressables.CheckForCatalogUpdates(false);
        DebugLogger.Log("checkUpdatesHandle " + checkUpdatesHandle.GetDownloadStatus());
        while (!checkUpdatesHandle.IsDone) { yield return null; }
        var updates = checkUpdatesHandle.Result;
        Addressables.Release(checkUpdatesHandle);
        if (updates.Count >= 1)
        {
            Debug.Log("Addressables.UpdateCatalogs " + updates.Count);

            // カタログを更新する
            // 引数を指定しない（catalogをnullに指定する）とすべてのカタログを更新
            Addressables.UpdateCatalogs();

            // 特定のカタログだけフィルタリングして渡すこともできる
            //Addressables.UpdateCatalogs(updates);

            //ダウンロード済みのを削除
            Addressables.ClearDependencyCacheAsync(updates);
        }

        //// Webから新しいカタログを取得。ファイルパスかURL
        //string naninovel_catalog = "https://d2lst0dlcqvt3b.cloudfront.net/Addressable/Naninovel/Android/catalog_0.0.1.json";
        //var requestCatalog = Addressables.LoadContentCatalog(naninovel_catalog);
        //yield return requestCatalog;
        //Assert.AreEqual(AsyncOperationStatus.Succeeded, requestCatalog.Status);
        //// カタログを追加
        //Addressables.AddResourceLocator();

        yield break;
    }



    /// <summary>
    /// URLセット用処理
    /// </summary>
    [Obsolete]
    private void SetInternalIdTransformFunc()
    {
        //URLセット用処理
        Addressables.ResourceManager.InternalIdTransformFunc = (resourceLocation) =>
        {
            string url = resourceLocation.InternalId;

            url = url.Replace(DOMAIN_REPLACE_WORD, DefineGameData.RESOURCES_URL);
            
            if (url.Contains(DefineGameData.RESOURCES_URL))
            {
                url = url.Replace("//catalog", "/catalog");
                url = url.Replace("\\", "/");
                if (url.Contains(".json"))
                {
                    string[] tmp_url = url.Split('?');
                    url = tmp_url[0];
                }
#if UNITY_EDITOR
                url = url.Replace("/WebGL/", "/StandaloneWindows64/");
                url = url.Replace("/Android/", "/StandaloneWindows64/");
#endif
                if (!url.Contains("Expires="))
                {
                    url = AwsUtil.CloudFrontRequestURL.CreateURL(url);
                }
            }

#if UNITY_WEBGL
            //WebGLのカタログの情報がキャッシュされるのを防ぐ
            if (url.Contains("StreamingAssets/aa/catalog.json") || url.Contains("StreamingAssets/aa/settings.json"))
            {
                url = url + "?rnd=" + UnityEngine.Random.RandomRange(0, 99999999).ToString();
            }
#endif
//#if UNITY_Android
            //if (url.Contains(".mp4"))
            //{
            //    url = url.Replace("Assets/Naninovel", "https://testdmm4.saikyo.biz/app_data/StreamingAssets");
            //}
//#endif

            DebugLogger.Log("resourceLocation.InternalId " + resourceLocation.InternalId);
            DebugLogger.Log("url " + url);
            return url;
        };

    }
}
