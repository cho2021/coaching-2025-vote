using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestSceneManager : MonoBehaviour
{
    [SerializeField]
    NetworkManager networkManager;

    [SerializeField]
    DmmApiManager dmmApiManager;



    public void testLoginButton()
    {
        dmmApiManager.testDebugText("[NetworkManager][testLoginButton]", true);

        dmmApiManager.ReLogin((string device_id, string session_id) => {

            dmmApiManager.testDebugText("[NetworkManager][testLoginButton][device_id]" + device_id);
            dmmApiManager.testDebugText("[NetworkManager][testLoginButton][session_id]" + session_id);

        });
    }
    public void testUserData()
    {
        networkManager.GetResponsesFromServer(
            DefineServerInfo.USERDATA_CONTROLLER,
            (responses) => {
                var tmp = responses;
                if (tmp.user_data != null && !string.IsNullOrEmpty(tmp.user_data.user_id.ToString()))
                {
                    UserDataLocalDB user = new UserDataLocalDB();
                    user.AddOrUpdateUserData(responses.user_data);
                }
            });
    }


    /// <summary>
    /// デバッグ用テキスト処理
    /// </summary>
    public void testPurchaseRequest()
    {
        dmmApiManager.testDebugText("[testPurchaseRequest]", true);
        MasterStoneModel stone_data = new MasterStoneModel();
        stone_data.id = 99;
        stone_data.price = 120;
        stone_data.title = "テスト課金アイテム";
        stone_data.type = 1;
        stone_data.description = "テスト課金アイテムです";
        dmmApiManager.purchaseRequest(stone_data, 
            (result, order_id) => {
                //success
                PopupWindowManager.Popup(result);
            }, 
            (result) => {
                //error
                PopupWindowManager.Popup(result);
            });

        //PopupWindowManager.Popup("わーい");
    }

    public void testPopup()
    {
        PopupWindowManager.Popup("テストポップアップ");
    }
    public void testPopupTitle()
    {
        PopupWindowManager.PopupTitle("テストポップアップ タイトルへ");
    }

    public void testInput()
    {
        dmmApiManager.testDebugText("[testInput]", true);

        InputWindowManager.show(InputWindowManager.SetTextType.NAME, 
            (inputText)=> {
                //OKボタン(通信)後に何かあれば
                //dmmApiManager.testDebugText("送ったよ");
                dmmApiManager.testDebugText("[testInput]ok " + inputText);
            },
            (inputText) => {
                //閉じるボタン後に何かあれば
                //PopupWindowManager.Popup("閉じたよ");
            });
    }
    public void testInputComment()
    {
        dmmApiManager.testDebugText("[testInputComment]", true);

        InputWindowManager.show(InputWindowManager.SetTextType.COMMENT,
            (inputText) => {
                //OKボタン(通信)後に何かあれば
                //dmmApiManager.testDebugText("送ったよ");
                dmmApiManager.testDebugText("[testInputComment]ok "+ inputText);
            },
            (inputText) => {
                //閉じるボタン後に何かあれば
                //PopupWindowManager.Popup("閉じたよ");
            });
    }

    public void testNowLoadingShow(){
        NowLoadingManager.show();
    }
    public void testNowLoadingHide(){
        NowLoadingManager.hide();
    }
}
