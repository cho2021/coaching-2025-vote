using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class TitleCanvasManager : CanvasManagerBase
{
    [SerializeField]
    private Text VersionText;

    [SerializeField]
    private CanvasGroup CgWhite;

    private float FadeTime = 0.5f;

    public override void OnEnableProc()
    {
        //Enable時からalpha1
        canvasGroup.alpha = 1f;
    }

    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        NowLoadingManager.showTextOnly();
        CgWhite.alpha = 1f;

        //タイトル画面画像DL処理を入れる予定



        yield return new WaitForSeconds(1f);

        //白非表示
        float time = 0;
        while (time <= FadeTime)
        {
            time += Time.deltaTime;
            CgWhite.alpha = 1f - (time / FadeTime);
            yield return null;
        }
        CgWhite.alpha = 0f;


        onComplete?.Invoke();
        yield break;
    }

    public override void Init()
    {
        //バージョン表記
        VersionText.text = DefineDataVersion.VersionTemp.Replace("@", DefineDataVersion.Version);


        //キャッシュクリア関係
        ScreenCanvasManager.Instance.MemoryFree();


        //Addressablesリロード
        AddressablesManager.Instance.UpdateCatalog();


    }

    public override void Free()
    {
    }



    public void ButtonTapToStart()
    {
        dmmApiManager.ReLogin((string device_id, string session_id) => {

            ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_HOME);

        });
    }
}
