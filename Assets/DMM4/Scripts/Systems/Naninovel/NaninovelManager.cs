using Naninovel;
using Naninovel.Commands;
using Naninovel.UI;
using UnityEngine;

public class NaninovelManager : MonoBehaviour
{
    public static NaninovelManager Instance { get; private set; }
    public BooleanParameter resetState;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }

    public async UniTask StartEngine()
    {
        await RuntimeInitializer.InitializeAsync();
    }

    public void DestroyEngine(){
         Engine.Destroy();
    }

    public async UniTask StartADV(StringParameter scriptName,StringParameter label = null,AsyncToken asyncToken = default){
        if (!(scriptName is null) && scriptName.HasValue)
        {
            var scriptPlayer = Engine.GetService<IScriptPlayer>();
            Debug.Log("[NaniTest]" + "PreloadAndPlayAsync " + scriptName + " " + label);
            await scriptPlayer.PreloadAndPlayAsync(scriptName, label: label);
        }
    }
    public async UniTask isPlayingUpdateProc(AsyncToken asyncToken = default)
    {
        var scriptPlayer = Engine.GetService<IScriptPlayer>();
        IAudioManager audioManager = Engine.GetService<IAudioManager>();

        int previousScreenHeight = Screen.height;
        int previousScreenWidth = Screen.width;
        while (scriptPlayer.Playing)
        {
            //音量更新も兼ねる
            GetAudioVolume(audioManager);

            if (Screen.height != previousScreenHeight || Screen.width != previousScreenWidth)
            {
                //画面サイズ変わったらRenderTexture再生成
                Camera naniCamera;
                Camera naniUiCamera;
                InitAdvCanvas(out naniCamera, out naniUiCamera);
                previousScreenHeight = Screen.height;
                previousScreenWidth = Screen.width;
            }

            await AsyncUtils.WaitEndOfFrameAsync(asyncToken);
        }
    }

    public async UniTask StopADV(AsyncToken asyncToken = default){
        //disable naninovel input
        var inputManager = Engine.GetService<IInputManager>();
        inputManager.ProcessInput = false;

        //stop script player
        var scriptPlayer = Engine.GetService<IScriptPlayer>();
        scriptPlayer.Stop();

        //hide text printer
        var hidePriter = new HidePrinter();
        hidePriter.ExecuteAsync(asyncToken).Forget();

        //reset state
        if (resetState)
        {
            var stateManager = Engine.GetService<IStateManager>();
            await stateManager.ResetStateAsync();
        }

        //switch camera
        var naniCamera = Engine.GetService<ICameraManager>().Camera;
        naniCamera.enabled = false;
    }


    public void PurgeCache()
    {
        //var manager = Engine.GetService<IResourceProviderManager>();
        //if (manager is null)
        //{
        //    Debug.LogError("Failed to retrieve provider manager.");
        //    return;
        //}
        //var googleDriveProvider = manager.GetProvider(ResourceProviderConfiguration.GoogleDriveTypeName) as GoogleDriveResourceProvider;
        //if (googleDriveProvider is null)
        //{
        //    Debug.LogError("Failed to retrieve google drive provider.");
        //    return;
        //}
        //googleDriveProvider.PurgeCache();
    }





    /// <summary>
    /// Naninovel開始時のカメラ処理
    /// </summary>
    public void InitAdvCanvas(out Camera naniCamera, out Camera naniUiCamera)
    {
        //カメラ設定
        naniCamera = Engine.GetService<ICameraManager>().Camera;
        naniUiCamera = Engine.GetService<ICameraManager>().UICamera;

        if (naniCamera.targetTexture != null) naniCamera.targetTexture.Release();
        if (naniUiCamera.targetTexture != null) naniUiCamera.targetTexture.Release();

        naniCamera.clearFlags = CameraClearFlags.SolidColor;
        naniCamera.backgroundColor = new Color(255, 255, 255, 0);
        naniCamera.targetTexture = new RenderTexture(Screen.width, Screen.height, 24); //今の画面サイズからRenderTexture動的生成

        naniUiCamera.clearFlags = CameraClearFlags.SolidColor;
        naniUiCamera.backgroundColor = new Color(255, 255, 255, 0);
        naniUiCamera.targetTexture = naniCamera.targetTexture; //RenderTextureは同じものに投影

        //AdvCanvasのRenderTextureに投影
        AdvUtil.Instance.AdvRenderTexture.texture = naniCamera.targetTexture;
        AdvUtil.Instance.AdvRenderTexture.gameObject.SetActive(true);
        AdvUtil.Instance.AdvCanvas.SetActive(true);
        AdvUtil.Instance.AdvCanvas.GetComponent<CanvasGroup>().blocksRaycasts = true;
    }





    /// <summary>
    /// 音量同期するだけ
    /// </summary>
    public void GetNaninovelAudioVolume()
    {
        _ = GetNaninovelAudioVolumeTask();
    }
    async UniTask GetNaninovelAudioVolumeTask(AsyncToken asyncToken = default)
    {
        await RuntimeInitializer.InitializeAsyncGetAudio();

        GetAudioVolume();

        await UniTask.DelayFrame(1);

        //終了処理を実行させる
        var endadvCommand = new endadv();
        await endadvCommand.ExecuteAsync(asyncToken);

    }
    private void GetAudioVolume(IAudioManager audioManager = null)
    {
        if(audioManager == null) audioManager = Engine.GetService<IAudioManager>();
        //Debug.Log($"audioManager.MasterVolume:{audioManager.MasterVolume}");
        //Debug.Log($"audioManager.BgmVolume:{audioManager.BgmVolume}");
        //Debug.Log($"audioManager.SfxVolume:{audioManager.SfxVolume}");
        //Debug.Log($"audioManager.VoiceVolume:{audioManager.VoiceVolume}");

        SoundManager.MasterVolume = audioManager.MasterVolume;
        SoundManager.BgmVolume = audioManager.BgmVolume;
        SoundManager.SeVolume = audioManager.SfxVolume;
        SoundManager.VoiceVolume = audioManager.VoiceVolume;
    }




    /// <summary>
    /// 設定画面のみ表示
    /// </summary>
    public void ShowSettingUI()
    {
        _ = ShowSettingUITask();
    }
    async UniTask ShowSettingUITask(AsyncToken asyncToken = default)
    {
        NowLoadingManager.showTextOnly();


        await RuntimeInitializer.InitializeAsyncGetAudio();

        //カメラ設定
        Camera naniCamera;
        Camera naniUiCamera;
        InitAdvCanvas(out naniCamera, out naniUiCamera);


        NowLoadingManager.hide();

        //画面表示
        IUIManager uiManager = Engine.GetService<IUIManager>();
        uiManager.GetUI<ISettingsUI>()?.Show();

        //カメラをONにする
        naniCamera.enabled = true;
        naniUiCamera.enabled = true;

        //表示中

        //音量同期
        IAudioManager audioManager = Engine.GetService<IAudioManager>();
        //アスペクト比対応
        int previousScreenHeight = Screen.height;
        int previousScreenWidth = Screen.width;
        while ((bool)uiManager.GetUI<ISettingsUI>()?.Visible)
        {
            GetAudioVolume(audioManager);

            if (Screen.height != previousScreenHeight || Screen.width != previousScreenWidth)
            {
                //画面サイズ変わったらRenderTexture再生成
                InitAdvCanvas(out naniCamera, out naniUiCamera);
                previousScreenHeight = Screen.height;
                previousScreenWidth = Screen.width;
            }

            await AsyncUtils.WaitEndOfFrameAsync(asyncToken);
        }

        ////終了処理を実行させる
        //var endadvCommand = new endadv();
        //await endadvCommand.ExecuteAsync(asyncToken);

        //色々消す
        AdvUtil.Instance.AdvRenderTexture.gameObject.SetActive(false);
        AdvUtil.Instance.AdvCanvas.SetActive(false);

        //最終的には破棄します…
        Engine.Destroy();

    }




}
