using Naninovel;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AdvUtil : MonoBehaviour
{
    public static AdvUtil Instance { get; private set; }
    public StringParameter scriptName;
    public GameObject AdvCanvas;
    public RawImage AdvRenderTexture;
    [SerializeField]
    GameObject DummyCanvas;

    private string lastPlayScriptName = "";

    public enum AdvMode
    {
        ADV,
        TALK
    }

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        AdvRenderTexture.gameObject.SetActive(false);
        DummyCanvas?.SetActive(false);


    }

    public void StartADVAsync(string scene = "", AdvMode advMode = AdvMode.ADV, string label = null)
    {
        DebugLogger.Log("[NaniTest]" + "StartADV " + scene);
        scriptName.SetValue(scene, out _);
        _ = StartNani(advMode, label);
    }
    async UniTask StartNani(AdvMode advMode = AdvMode.ADV, string label = null)
    {
        if (scriptName is null || !scriptName.HasValue) return;


        //モードによる分岐
        switch (advMode)
        {
            case AdvMode.ADV:
                {
                    NowLoadingManager.showFadeBlack(this);

                    await UniTask.Delay(Mathf.CeilToInt(NowLoadingManager.FadeTime * 1000f));
                }
                break;
            case AdvMode.TALK:
                {
                    if (!Engine.Initialized)
                    {
                        NowLoadingManager.show();
                        await UniTask.DelayFrame(1);
                    }
                }
                break;
        }

        //初期化
        if (!Engine.Initialized)
        {
            //NowLoadingManager.showFull();
            //DummyCanvas?.SetActive(true);
            await NaninovelManager.Instance.StartEngine();
        }
        else
        {
            //常駐させていたものを表示化 Naninovel側処理
            GameObject UI = Engine.FindObject("UI");
            if (UI != null)
            {
                CanvasGroup cg = UI.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.alpha = 1f;
                    cg.blocksRaycasts = true;
                }
            }
        }

        IScriptPlayer player = Engine.GetService<IScriptPlayer>();

        //カスタム変数上書き
        var val = "";
        Engine.GetService<ICustomVariableManager>().TryGetVariableValue("G_PlayerName", out val);
        DebugLogger.Log($"[NaniTest]G_PlayerName:{val}");
        Engine.GetService<ICustomVariableManager>().TrySetVariableValue("G_PlayerName", GlobalMenuManager.Instance.global_user_data.name);
        Engine.GetService<ICustomVariableManager>().TrySetVariableValue("G_flag_speech_setting", true);//主人公のセリフON/OFF設定済みにしておくテスト
        Engine.GetService<ICustomVariableManager>().TrySetVariableValue("G_flag_speech_on", player.PlayerSpeechMode); 

        //カメラ設定
        Camera naniCamera;
        Camera naniUiCamera;
        NaninovelManager.Instance.InitAdvCanvas(out naniCamera, out naniUiCamera);



        DebugLogger.Log($"[NaniTest]StartADV {scriptName.Value} : {label}");

        //再生
        if (lastPlayScriptName != scriptName)
        {
            // ステートをリセット。
            var stateManager = Engine.GetService<IStateManager>();
            await stateManager.ResetStateAsync();
        }
        lastPlayScriptName = scriptName;

        //カメラをONにする
        naniCamera.enabled = true;
        naniUiCamera.enabled = true;

        //シナリオ再生開始
        await NaninovelManager.Instance.StartADV(scriptName, label);
        var inputManager = Engine.GetService<IInputManager>();
        inputManager.ProcessInput = true;

        DebugLogger.Log($"[NaniTest]StartADVOK {scriptName.Value} : {label}");


        //一拍待つ
        switch (advMode)
        {
            case AdvMode.ADV:
                {
                    await UniTask.Delay(1000);
                    NowLoadingManager.hide();
                }
                break;
            case AdvMode.TALK:
                {
                    NowLoadingManager.hide();
                }
                break;
        }
        DummyCanvas?.SetActive(false);



        //ADV中待機
        await NaninovelManager.Instance.isPlayingUpdateProc();




        //終了演出
        DebugLogger.Log($"[NaniTest]EndADV[{advMode}] {scriptName.Value}");
        //モードによる分岐
        switch (advMode)
        {
            case AdvMode.ADV:
                {
                    DebugLogger.Log($"[NaniTest]EndADV hideBlockRaycastFadeBlack");
                    NowLoadingManager.hideBlockRaycastFadeBlack(this);
                }
                break;
            case AdvMode.TALK:
                {
                }
                break;
        }
        DebugLogger.Log($"[NaniTest]EndADV finish");
    }

}
