using Newtonsoft.Json;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static InputWindowManager;

public class ShopConfirmWindowContent : WindowContentBase
{
    [SerializeField]
    Button buttonOk;

    [SerializeField]
    Text ShopInfoText = null;

    private ShopNode selectShopNode;



    public void init(ShopNode shopNode)
    {
        selectShopNode = shopNode;
        ShopInfoText.text = selectShopNode.name;

        //出てくる演出
        canvasState.PlayAnimationIn();
    }


    //購入
    public void ButtonOK()
    {

        NowLoadingManager.showTextOnly();

        //通信
        networkManager.GetResponsesFromServer<SimpleResponse>(
        DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", //個数は仕組み出来次第反映
        (responses) =>
        {
            NowLoadingManager.hide();

            DebugLogger.Log(responses);

            HideView(()=> {
                onSuccessAction?.Invoke(responses.msg);
            });

        });
        //multi test
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
        //networkManager.GetResponsesFromServer<SimpleResponse>(DefineServerInfo.SHOP_BUY + $"?shopid={selectShopNode.id}&num=1", (responses) => { });
    }


    public void ActiveOkButton()
    {
        //buttonOk.interactable = inputField.text != "";
    }

}
