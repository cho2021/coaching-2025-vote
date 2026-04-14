using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BootCanvasManager : CanvasManagerBase
{

    [SerializeField]
    private CanvasGroup CgLogo;

    [SerializeField]
    private AudioClip TitleCall;

    [SerializeField]
    private GameObject SkipButton;

    private float FadeTime = 0.5f;

    private Coroutine _LogoAnimCol = null;
    private Coroutine _LogoAnimSkipCol = null;

    private bool skip = false;

    private bool voice_playing = false;


    public override void OnEnableProc()
    {
        //最初から見えててOK
        canvasGroup.alpha = 1f;

        //Addressablesリロード catalogのURLセットも兼ねる
        AddressablesManager.Instance.UpdateCatalog();

        //Naninovelプリロードを兼ねる
        NaninovelManager.Instance.GetNaninovelAudioVolume();
    }

    public override void Init()
    {
        skip = false;
        CgLogo.alpha = 0f;
        voice_playing = false;
        SkipButton.SetActive(false);
    }

    public override void StartProc()
    {
        //再生開始
        LogoAnim();
    }



    private void LogoAnim()
    {
        if (_LogoAnimCol != null) StopCoroutine(_LogoAnimCol);

        _LogoAnimCol = StartCoroutine(LogoAnimCoroutine());

    }

    IEnumerator LogoAnimCoroutine()
    {
        //yield return new WaitForSeconds(1f);

        float time = 0f;
        bool wait = false;

        //音量注意が先に出るのでskipボタン非表示
        SkipButton.SetActive(false);

        yield return new WaitForSeconds(0.5f);



#if UNITY_EDITOR
#if BOOT_SKIP
        ButtonTap();
        yield break;
#endif
#endif


        wait = true;
        PopupWindowManager.PopupButtonIn(
            "\n\n\nこのゲームは音声が再生されます。\n音量にご注意ください。",
            "",
            "わかりました",
            new Dictionary<string, Action>() {
                {
                    "設定する", 
                    ()=>{
                        NaninovelManager.Instance.ShowSettingUI();
                    } 
                }
            },
            ()=> {
                wait = false;
            });
        PopupWindowManager.exChageBlackBack(0f);

        while (wait)
        {
            yield return null;
        }

        //skipボタン表示
        SkipButton.SetActive(true);

        //DebugLogger.Log("LogoAnimCoroutine");
        yield return new WaitForSeconds(0.5f);

        //ロゴ表示
        time = 0;
        while (time <= FadeTime)
        {
            time += Time.deltaTime;
            CgLogo.alpha = (time / FadeTime);
            //DebugLogger.Log("LogoAnimCoroutine CgLogo.alpha " + CgLogo.alpha);
            yield return null;
        }
        CgLogo.alpha = 1f;

        //「まどれーぬかんぱにー！」
        SoundManager.Instance.PlayVoice(TitleCall);
        voice_playing = true;

        yield return new WaitForSeconds(2f);

        //ここからスキップさせない
        SkipButton.SetActive(false);

        //ロゴ非表示
        time = 0;
        while (time <= FadeTime)
        {
            time += Time.deltaTime;
            CgLogo.alpha = 1f - (time / FadeTime);
            //DebugLogger.Log("LogoAnimCoroutine CgLogo.alpha " + CgLogo.alpha);
            yield return null;
        }
        CgLogo.alpha = 0f;

        yield return new WaitForSeconds(0.5f);

        AnimEnd();

        yield break;
    }

    private void AnimEnd()
    {
        //タイトル画面へ
        ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_TITLE);
    }


    public void ButtonTap()
    {
        if (skip) return;

        //スキップさせる
        if (_LogoAnimCol != null) StopCoroutine(_LogoAnimCol);
        if (_LogoAnimSkipCol != null) StopCoroutine(_LogoAnimSkipCol);

        skip = true;

        _LogoAnimSkipCol = StartCoroutine(LogoAnimSkipCoroutine(()=> {
            AnimEnd();
        }));
    }

    IEnumerator LogoAnimSkipCoroutine(Action OnComplete)
    {
        //一瞬見える
        CgLogo.alpha = 1f;

        //「まどれーぬかんぱにー！」
        if(!voice_playing) SoundManager.Instance.PlayVoice(TitleCall);

        yield return new WaitForSeconds(0.2f);

        OnComplete?.Invoke();
        yield break;
    }
}
