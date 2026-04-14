using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using UnityEngine;
using UnityEngine.UI;

public class TextureAssetsManager : AssetsManagerBase
{

    public static TextureAssetsManager Instance { get; private set; }

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }




    //シンプルにテクスチャを返す
    private int _cnt = 0;
    public void GetTexture(string url, Action<Texture> OnComplete)
    {
        _cnt++;
        LoadTexture2D("t"+_cnt, url, (tex) => {
            OnComplete(tex);
        });
    }


    /// <summary>
    /// 画像
    /// </summary>
    public void LoadTexture(GameObject target, string url, Action onComplete = null, string dummy_path="")
    {
        //どっちでも対応できるようにRawImageとImage取得
        RawImage rawimage = target.GetComponent<RawImage>();
        Image image = target.GetComponent<Image>();
        if (rawimage == null && image == null)
        {
            DebugLogger.LogError("Graphics miss " + target.name);
            return;
        }

        //ロード中ダミー
        //気が向いたら作る
        //if(dummy_path == "")
        //{
        //    image.texture = Texture2D.whiteTexture;
        //}
        //else
        //{
        //    
        //}


        //貼り付け
        LoadTexture2D(target.GetInstanceID().ToString(), url , (tex)=> {
            if (target == null) return;
            if (rawimage != null)
            {
                rawimage.texture = tex;
            }
            if (image != null)
            {
                image.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
            }
            onComplete?.Invoke();
        });

    }

    /// <summary>
    /// 内部か外部かからTexture2Dを返す
    /// </summary>
    /// <param name="iid">コルーチン管理用にInstanceIDが欲しい</param>
    /// <param name="url"></param>
    /// <param name="OnComplete"></param>
    private void LoadTexture2D(string iid, string url, Action<Texture2D> OnComplete)
    {
        if (url.Contains("Addressables/"))
        {
            //Addressables
            AddressablesManager.Instance.LoadTexture2D(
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

                DebugLogger.Log("asset type " + asset.GetType());
                Texture2D tex = asset as Texture2D;
                OnComplete(tex);
            });
        }
        else
        {
            //画像をDL
            AssetsDownLoader(iid, url, (AssetsBytes) => {
                if (CoroutinePointa.ContainsKey(iid)) CoroutinePointa.Remove(iid);

                Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                tex.LoadImage(AssetsBytes);
                OnComplete(tex);
            });
        }
    }



}
