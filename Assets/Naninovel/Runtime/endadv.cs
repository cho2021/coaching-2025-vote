using UnityEngine;
namespace Naninovel
{
    [CommandAlias("endadv")]
    public class endadv : Command
    {
        public override async UniTask ExecuteAsync(AsyncToken asyncToken = default)
        {

            // Naninovel入力を無効にします。
            var inputManager = Engine.GetService<IInputManager>();
            inputManager.ProcessInput = false;

            // スクリプトプレーヤーを停止。
            var scriptPlayer = Engine.GetService<IScriptPlayer>();
            scriptPlayer.Stop();

            // ステートをリセット。
            var stateManager = Engine.GetService<IStateManager>();
            await stateManager.ResetStateAsync();

            // カメラを切り替え。
            var naniCamera = Engine.GetService<ICameraManager>().Camera;
            naniCamera.enabled = false;


            //色々消す
            GameObject AdvRenderTexture = GameObject.Find("AdvRenderTexture");
            if (AdvRenderTexture != null) AdvRenderTexture.SetActive(false);

            GameObject AdvCanvas = GameObject.Find("AdvCanvas");
            if (AdvCanvas != null) AdvCanvas.SetActive(false);


            //最終的には破棄します…
            Engine.Destroy();
        }
    }
}