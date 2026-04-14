using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopCanvasManager : CanvasManagerBase
{

    [SerializeField]
    GameObject shop_chara;

    [SerializeField]
    private ShopTableScrollViewer shopTableScrollViewer;

    private List<ShopNode> shop_list;

    private string confirm_window_name = "ShopConfirmWindow";
    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                //↓全部終わったら終わり
                onComplete?.Invoke();
            },

            //home_index
            StartCoroutine(shop_index_coroutine(true, () => {
                DebugLogger.Log("サーバーから取得OK");
            }))

            //他あれば追加

            );

        yield break;
    }
    /// <summary>
    /// shop_indexのリクエスト
    /// </summary>
    public IEnumerator shop_index_coroutine(bool shop_data_reset=true, Action OnComplete=null)
    {
        DebugLogger.Log("home_index_coroutine start");
        int wait = 0;

        wait++;
        networkManager.GetResponsesFromServer(
        DefineServerInfo.SHOP_INDEX,
        (responses) =>
        {
            wait--;
            var tmp = responses;
            DebugLogger.Log(responses);


            if (tmp.user_data != null)
            {
                //UserDataLocalDB user = new UserDataLocalDB();
                //user.AddOrUpdateUserData(responses.user_data);

                //ヘッダー更新
                GlobalMenuManager.Instance.SetHeaderParams_UserData(responses.user_data);
            }

            if (tmp.shop_canvas != null)
            {
                DebugLogger.Log("bg " + tmp.shop_canvas.bg);

                //背景画像取得
                if (tmp.shop_canvas.bg != "")
                {
                    wait++;
                    TextureAssetsManager.Instance.GetTexture(tmp.shop_canvas.bg, (tex) => {
                        canvasState.BgTexture = tex;
                        wait--;
                    });
                }

                //お気に入りキャラ
                if (tmp.shop_canvas.shop_chara != "")
                {
                    wait++;
                    TextureAssetsManager.Instance.LoadTexture(shop_chara, tmp.shop_canvas.shop_chara, () =>
                    {
                        wait--;
                    });
                }

                //ショップリスト
                DebugLogger.Log("tmp.shop_canvas.shop_list " + tmp.shop_canvas.shop_list.Count);
                shop_list = tmp.shop_canvas.shop_list;
                if (shop_data_reset)
                {
                    SetShopList();
                }
                else
                {
                    RefreshShopList();
                }
                    

            }
        });

        yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        OnComplete.Invoke();

        yield break;
    }


    public override void Free()
    {
        shopTableScrollViewer.reset();
    }






    /// <summary>
    /// ショップリスト作成
    /// </summary>
    private void SetShopList()
    {
        shopTableScrollViewer.reset();

        //TableScrollView作成
        shopTableScrollViewer.CreateTableScroll(
            shop_list,
            (obj) => {
                //Nodeをクリックした際の処理
                ShopNode param = (ShopNode)obj;
                DebugLogger.Log($"[Shop]{param.id} {param.name}");

                //購入ウィンドウ
                ShowConfirm(param,
                    (str)=> {
                        PopupWindowManager.PopupMiddleCenter(str,"","",()=> {

                            //リロード
                            NowLoadingManager.showTextOnly();
                            CoroutineUtil.Instance.WhenAllCoroutine(
                                () =>
                                {
                                    NowLoadingManager.hide();
                                },
                                StartCoroutine(shop_index_coroutine(false, () => {}))
                                );

                        });
                    },
                    (str) => {
                        if(str != "") PopupWindowManager.PopupMiddleCenter(str);
                    });
            });

    }

    /// <summary>
    /// 内容リロード
    /// </summary>
    private void RefreshShopList()
    {
        shopTableScrollViewer.Refresh<ShopNode>(shop_list);
    }


    /// <summary>
    /// 購入ウィンドウ
    /// </summary>
    public void ShowConfirm(ShopNode param, Action<string> OnSuccess, Action<string> OnCancel)
    {
        GameObject obj = InstatntFront(confirm_window_name);
        ShopConfirmWindowContent _p = obj.GetComponent<ShopConfirmWindowContent>();
        _p.init(param);
        _p.SetSuccessAction(OnSuccess);
        _p.SetCancelAction(OnCancel);
    }






    public void ButtonChangeCanvasTitle()
    {
        ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_TITLE);
    }

    public void ButtonChangeCanvasHome()
    {
        ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_HOME);
    }




}
