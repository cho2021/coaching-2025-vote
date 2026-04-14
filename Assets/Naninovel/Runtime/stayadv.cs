using UnityEngine;
namespace Naninovel
{
    //単純に停止してゲーム側に操作を返す

    [CommandAlias("stayadv")]
    public class stayadv : Command
    {
        public override UniTask ExecuteAsync(AsyncToken asyncToken = default)
        {
            // Naninovel入力を無効にします。
            var inputManager = Engine.GetService<IInputManager>();
            inputManager.ProcessInput = false;

            // スクリプトプレーヤーを停止。
            var scriptPlayer = Engine.GetService<IScriptPlayer>();
            scriptPlayer.Stop();


            //Raycastをゲーム側へ
            GameObject AdvCanvas = GameObject.Find("AdvCanvas");
            if (AdvCanvas != null)
            {
                CanvasGroup cg = AdvCanvas.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.blocksRaycasts = false;
                }
            }

            GameObject UI = Engine.FindObject("UI");
            if (UI != null)
            {
                CanvasGroup cg = UI.GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.blocksRaycasts = false;
                }
            }


            return UniTask.CompletedTask;
        }
    }
}