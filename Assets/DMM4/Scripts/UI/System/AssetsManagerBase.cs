using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AssetsManagerBase : MonoBehaviour
{

    //ロード中カウント用
    public int LoadingCount = 0; //まだ未使用

    //byte配列のメモリ保持用
    public Dictionary<string, byte[]> AssetsBytePointa = new Dictionary<string, byte[]>();

    //assetのメモリ保持用
    public Dictionary<string, UnityEngine.Object> AssetsObjectPointa = new Dictionary<string, UnityEngine.Object>();

    //コルーチンポインタ
    public Dictionary<string, Coroutine> CoroutinePointa = new Dictionary<string, Coroutine>();


    public void MemoryFree()
    {
        AssetsBytePointa = new Dictionary<string, byte[]>();
        AssetsObjectPointa = new Dictionary<string, UnityEngine.Object>();
    }



    /// <summary>
    /// Resorcesからロード
    /// </summary>
    public void AssetsResourcesLoader(string iid, string url, Action<UnityEngine.Object> onComplete = null)
    {
        if (CoroutinePointa.ContainsKey(iid))
        {
            if(CoroutinePointa[iid] != null) StopCoroutine(CoroutinePointa[iid]);
            CoroutinePointa.Remove(iid);
        }
        Coroutine col = StartCoroutine(AssetsResourcesLoaderCoroutine(url, onComplete));
        CoroutinePointa.Add(iid, col);
    }
    IEnumerator AssetsResourcesLoaderCoroutine(string url, Action<UnityEngine.Object> onComplete = null)
    {
        //ポインタにあるならそっち
        if (AssetsObjectPointa.ContainsKey(url))
        {
            DebugLogger.Log("AssetsObjectPointa " + url);
            onComplete(AssetsObjectPointa[url]);
            yield break;
        }

        DebugLogger.Log("AssetsResourcesLoaderCoroutine " + url);

        ResourceRequest resourceRequest = Resources.LoadAsync(url);
        while (!resourceRequest.isDone)
        {
            yield return null;
        }
        if (!AssetsObjectPointa.ContainsKey(url))
        {
            DebugLogger.Log("AssetsObjectPointa save " + url);
            AssetsObjectPointa.Add(url, resourceRequest.asset);
        }
        onComplete(resourceRequest.asset);
        yield break;
    }

    /// <summary>
    /// 外部からDL
    /// </summary>
    public void AssetsDownLoader(string iid, string url, Action<byte[]> onComplete = null)
    {
        if (CoroutinePointa.ContainsKey(iid))
        {
            if(CoroutinePointa[iid] != null) StopCoroutine(CoroutinePointa[iid]);
            CoroutinePointa.Remove(iid);
        }
        Coroutine col = StartCoroutine(AssetsDownLoaderCoroutine(url, onComplete));
        CoroutinePointa.Add(iid, col);
    }
    IEnumerator AssetsDownLoaderCoroutine(string url, Action<byte[]> onComplete = null)
    {

        //メモリ上にあるならそっち
        if (AssetsBytePointa.ContainsKey(url))
        {
            DebugLogger.Log("AssetsBytePointa " + url);
            onComplete(AssetsBytePointa[url]);
            yield break;
        }




        //-------------------------------------------------------------
        ////wwwのパターン

        //キャッシュ対策でクエリを持っておく
        string base_url = url;
        string base_query = "";
        if (url.Contains("?"))
        {
            string[] tmp_url = url.Split('?');
            base_url = tmp_url[0];
            base_query = tmp_url[1];
        }

        string path = "";
        path = AwsUtil.CloudFrontRequestURL.CreateURL(base_url);
        DebugLogger.Log(path);

        bool strage_save_flg = false;
        bool set_memory_flg = true;//一旦メモリ削減思考を基準で。
        string strage_path = "";
        string strage_path_dir = "";
        bool localFlg = false;

#if UNITY_ANDROID

        //Android版ではメモリ節約
        //set_memory_flg = false;

        //パス変換
        AssetsManager.UrlToResPathServerFile(base_url, out strage_path, out strage_path_dir, "", base_query);
        DebugLogger.Log("AssetsDownLoaderCoroutine WWW strage_path " + strage_path);
        DebugLogger.Log("AssetsDownLoaderCoroutine WWW strage_path_dir " + strage_path_dir);

        //フォルダが無ければ作成
        AssetsManager.CreateDirectory(strage_path_dir);

        if (!File.Exists(strage_path))
        {
            //ファイルが無いのでDLする
            DebugLogger.Log("[Directory.Exists]texture false "+ path);
            DebugLogger.Log("[Directory.Exists]texture false strage_path:"+ path);
            strage_save_flg = true;
        }
        else
        {
            //ファイルが有る

            //ローカルファイルロードへ
            path = "file://" + strage_path;
            localFlg = true;
            DebugLogger.Log("[Directory.Exists]texture true "+ path);
        }
        //#endif
        
#endif

        DebugLogger.Log("WWW path " + path);

        int cnt = 3; //3回はリトライ
        while (cnt > 0)
        {
            //リクエスト
            var request = UnityWebRequest.Get(path);
            yield return request.SendWebRequest();
            DebugLogger.Log("WWW request.result["+ cnt + "] " + request.result);

            if (request.result != UnityWebRequest.Result.Success)
            {
                //error
                cnt--;
                DebugLogger.Log("WWW continue " + request.result);
                continue;
            }


            //DLしたデータ
            byte[] bytes = request.downloadHandler.data;
            DebugLogger.Log("WWW end " + path);

            if (localFlg)
            {
                //復号化する
                bytes = AESManager.AESDecord(bytes);
            }


            //ストレージに保存
            if (string.IsNullOrEmpty(request.error))
            {
#if UNITY_ANDROID
                if (strage_save_flg && strage_path != "")
                {
                    DebugLogger.Log("save " + strage_path);
                    //暗号化しつつ保存
                    File.WriteAllBytes(strage_path, AESManager.AESEncord(bytes));
                }
#endif
                //メモリに持つ
                if (set_memory_flg && !AssetsBytePointa.ContainsKey(url))
                {
                    DebugLogger.Log("AssetsBytePointa save " + strage_path);
                    AssetsBytePointa.Add(url, bytes);
                }
            }

            onComplete(bytes);

            break;
        }

    }






}
