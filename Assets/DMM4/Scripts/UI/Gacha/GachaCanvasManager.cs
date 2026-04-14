using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class GachaNode
{
    //DB
    public int id;
    public string name;
    public int sort_order;
    public string img;
    public int category;
    public int gacha_type;
    public int payment_type;
    public int payment_num;
    public int payment_shot_num;
    public int payment_id;
    public int one_sale_type;
    public int one_sale_price;
    public int shot_sale_type;
    public int shot_sale_price;
    public int step_max;
    public int step_loop;
    public int step_loop_max;
    public int step_try_today;
    public int step_reload_type;
    public int rate_rank1;
    public int rate_rank2;
    public int rate_rank3;
    public int shot_confirm_num_rank2;
    public int shot_confirm_num_rank3;
    public int limit_time_seconds;
    public int show_flg;
    public int show_flg_num;
    public int discontinued;
    public string start_date;
    public string end_date;
    public string create_date;

    //追加データ
    public bool enable_one;
    public bool enable_shot;
    public bool enable_payment_one;
    public bool enable_payment_shot;
    public int shot_num;
    public int next_step_num;
    public int next_loop_num;
    public bool sale_one;
    public bool sale_shot;
    public int user_item_num;
    public string user_item_url;
    public string stone_url;
    public string stone_free_url;
}

public class GachaCanvasManager : CanvasManagerBase
{

    private List<GachaNode> gacha_list;
    private GachaNode select_gachaNode;
    private ResponseGachaRateModel response_gacha_rate;
    private ResponseGachaLogModel response_gacha_log;
    private UserDataModel user_data;

    [SerializeField]
    Transform GachaButtonGroup;

    [SerializeField]
    GameObject GachaButtonNode;

    [SerializeField]
    Text GachaInfoText;

    [SerializeField]
    GameObject GachaPlayButtonOne;

    [SerializeField]
    GameObject GachaPlayButtonShot;

    [SerializeField]
    GameObject step;

    [SerializeField]
    GameObject loop;

    [SerializeField]
    GameObject GachaInfoButton;

    [SerializeField]
    GameObject GachaRateButton;

    [SerializeField]
    GameObject GachaLogButton;

    public enum GachaShotType { 
        ONE = 1,
        SHOT = 2
    }
    public enum GachaType
    {
        NORMAL = 0,
        SHOT_ONLY = 1,
        N = 2,
        STEP = 3
    }

    const string step_base = "ステップ@";
    const string loop_base = "@周目";

    private StoneDataModel stoneData;

    private const string gacha_rate_window_name = "GachaRateWindow";
    private const string gacha_log_window_name = "GachaLogWindow";

    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                //↓全部終わったら終わり
                onComplete?.Invoke();
            },

            //index
            StartCoroutine(gacha_index_coroutine(() => {
                DebugLogger.Log("サーバーから取得OK");
            }))

            //他あれば追加

            );

        yield break;
    }

    /// <summary>
    /// gacha_indexのリクエスト
    /// </summary>
    public IEnumerator gacha_index_coroutine(Action OnComplete = null)
    {
        int wait = 0;

        wait++;
        networkManager.GetResponsesFromServer(
        DefineServerInfo.GACHA_INDEX,
        (responses) =>
        {
            wait--;
            var tmp = responses;
            DebugLogger.Log(responses);


            if (tmp.user_data != null)
            {
                //ヘッダー更新
                user_data = tmp.user_data;
                GlobalMenuManager.Instance.SetHeaderParams_UserData(tmp.user_data);
            }

            if (tmp.stone_data != null)
            {
                stoneData = tmp.stone_data;
            }

            if (tmp.gacha_canvas != null)
            {
                DebugLogger.Log("bg " + tmp.gacha_canvas.bg);

                //背景画像取得
                if (tmp.gacha_canvas.bg != "")
                {
                    wait++;
                    TextureAssetsManager.Instance.GetTexture(tmp.gacha_canvas.bg, (tex) => {
                        canvasState.BgTexture = tex;
                        wait--;
                    });
                }

                ////お気に入りキャラ
                //if (tmp.shop_canvas.shop_chara != "")
                //{
                //    wait++;
                //    TextureAssetsManager.Instance.LoadTexture(shop_chara, tmp.shop_canvas.shop_chara, () =>
                //    {
                //        wait--;
                //    });
                //}

                //ガチャリスト
                DebugLogger.Log("tmp.gacha_canvas.gacha_list " + tmp.gacha_canvas.gacha_list.Count);
                gacha_list = tmp.gacha_canvas.gacha_list;
                SetGachaList();


            }
        });

        yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        OnComplete.Invoke();

        yield break;
    }
    public override void Free()
    {
        ViewReset();
    }


    /// <summary>
    /// 表示リセット
    /// </summary>
    public void ViewReset()
    {
        select_gachaNode = null;
        GachaInfoText.text = "";
        if (step != null) step.GetComponent<Text>().text = "";
        if (loop != null) loop.GetComponent<Text>().text = "";
        step.SetActive(false);
        loop.SetActive(false);
        GachaPlayButtonOne.SetActive(false);
        GachaPlayButtonShot.SetActive(false);
        GachaInfoButton.SetActive(false);
        GachaRateButton.SetActive(false);
        GachaLogButton.SetActive(false);
    }


    /// <summary>
    /// 仮挙動
    /// </summary>
    private void SetGachaList()
    {
        
        foreach (Transform child in GachaButtonGroup.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (GachaNode gachaNode in gacha_list)
        {
            GameObject obj = Instantiate(GachaButtonNode, GachaButtonGroup);
            Button btn = obj.GetComponentInChildren<Button>();
            obj.GetComponentInChildren<Text>().text = gachaNode.name;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(()=> {

                select_gachaNode = gachaNode;
                GachaInfoView();

            });
        }
    }

    /// <summary>
    /// 選択したガチャの情報を表示
    /// </summary>
    private void GachaInfoView()
    {

        string t = "";
        Type type = typeof(GachaNode);
        FieldInfo[] fields = type.GetFields();
        int cnt = 0;
        foreach (FieldInfo f in fields)
        {
            t = t + $"[{f.Name}] {f.GetValue(select_gachaNode)}"+(cnt%3 == 2 ? "\n" : "  ");
            cnt++;
        }
        GachaInfoText.text = t;


        GachaInfoButton.SetActive(true);
        GachaRateButton.SetActive(true);
        GachaLogButton.SetActive(true);


        if (select_gachaNode.gacha_type != (int)GachaType.STEP)
        {
            step.SetActive(false);
            loop.SetActive(false);
        }
        else
        {
            if (select_gachaNode.step_max > 0)
            {
                step.GetComponent<Text>().text = step_base.Replace("@", select_gachaNode.next_step_num.ToString());
                step.SetActive(true);
            }
            if (select_gachaNode.gacha_type == (int)GachaCanvasManager.GachaType.STEP)
            {
                loop.GetComponent<Text>().text = loop_base.Replace("@", select_gachaNode.next_loop_num.ToString());
                loop.SetActive(true);
            }
        }

        GachaPlayButtonOne.GetComponent<GachaButtonContent>().init(select_gachaNode, GachaShotType.ONE);
        GachaPlayButtonShot.GetComponent<GachaButtonContent>().init(select_gachaNode, GachaShotType.SHOT);
        switch (select_gachaNode.gacha_type) {
            case (int)GachaType.NORMAL:
                GachaPlayButtonOne.SetActive(true);
                GachaPlayButtonShot.SetActive(true);
                break;
            case (int)GachaType.SHOT_ONLY:
                GachaPlayButtonOne.SetActive(false);
                GachaPlayButtonShot.SetActive(true);
                break;
            case (int)GachaType.N:
                GachaPlayButtonOne.SetActive((select_gachaNode.shot_num > 1));
                GachaPlayButtonShot.SetActive(true);
                break;
            case (int)GachaType.STEP:
                GachaPlayButtonOne.SetActive(false);
                GachaPlayButtonShot.SetActive(true);
                break;
        }

    }

    /// <summary>
    /// ガチャまわすボタンからの確認ウィンドウ
    /// </summary>
    public void PlayGachaOne()
    {
        bool itemuse = true;
        List<ItemUseNode> items = new List<ItemUseNode>();
        ItemUseUtil.SetPlayGachaWindow(select_gachaNode, stoneData, GachaShotType.ONE, out itemuse, out items);

        string msg = $"{select_gachaNode.name}を1連まわします";
        
        if (itemuse)
        {
            PopupWindowManager.PopupItemUse(msg, "ガチャ確認", "まわす", "まわさない", items, () => {
                PlayGacha(GachaShotType.ONE);
            });
        }
        else
        {
            PopupWindowManager.PopupYesNoMiddleCenter(msg, "ガチャ確認", "まわす", "まわさない", () => {
                PlayGacha(GachaShotType.ONE);
            });
        }
        PopupWindowManager.exOkButtoninteractable(select_gachaNode.enable_payment_one);
    }
    public void PlayGachaShot()
    {

        bool itemuse = true;
        List<ItemUseNode> items = new List<ItemUseNode>();
        ItemUseUtil.SetPlayGachaWindow(select_gachaNode, stoneData, GachaShotType.SHOT, out itemuse, out items);

        string msg = $"{select_gachaNode.name}を{select_gachaNode.shot_num}連まわします";

        if (itemuse)
        {
            PopupWindowManager.PopupItemUse(msg, "ガチャ確認", "まわす", "まわさない", items, () => {
                PlayGacha(GachaShotType.SHOT);
            });
        }
        else
        {
            PopupWindowManager.PopupYesNoMiddleCenter(msg, "ガチャ確認", "まわす", "まわさない", () => {
                PlayGacha(GachaShotType.SHOT);
            });
        }
        PopupWindowManager.exOkButtoninteractable(select_gachaNode.enable_payment_shot);
    }


    /// <summary>
    /// ガチャまわす
    /// </summary>
    private void PlayGacha(GachaShotType gachaShot)
    {
        if (select_gachaNode == null)
        {
            return;
        }

        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                //リロード
                NowLoadingManager.showTextOnly();
                Free();
                StartCoroutine(OnEnableCoroutine(()=> {
                    NowLoadingManager.hide();
                }));
            },

            StartCoroutine(PlayGacha_coroutine(gachaShot,()=> { }))

            //他あれば追加

            );
    }
    private IEnumerator PlayGacha_coroutine(GachaShotType gachaShot, Action OnComplete = null)
    {
        int wait = 0;
        string gacha_order_id = "";

        NowLoadingManager.showTextOnly();
        //----------------------------------------------------------
        //決済タイプによっては決済フェーズ

        if (select_gachaNode.payment_type == (int)DefineGameData.PaymentType.PLATFORM_POINT)
        {
            wait++;
            networkManager.PostResponsesFromServer<MasterStoneModel>(
            DefineServerInfo.GACHA_PURCHASE,
            (responses) =>
            {
                DebugLogger.Log(responses);

                //サーバーから取得してくる
                MasterStoneModel stone_data = new MasterStoneModel();
                stone_data.id = responses.id;
                stone_data.price = responses.price;
                stone_data.title = responses.title;
                stone_data.type = responses.type;
                stone_data.description = responses.description;
                stone_data.image_url = responses.image_url;

                //ガチャデータ
                stone_data.type_id = select_gachaNode.id;
                stone_data.num = (gachaShot == GachaShotType.ONE) ? 1 : select_gachaNode.shot_num;
                stone_data.gacha_shot_type = (int)gachaShot;

                dmmApiManager.purchaseRequest(stone_data,
                    (result, order_id) =>
                    {
                        //success
                        wait--;
                        gacha_order_id = order_id;
                    },
                    (result) =>
                    {
                        //error
                        PopupWindowManager.Popup(result);
                    });

            }, null, new Dictionary<string, string>() {
            { "gacha_id", select_gachaNode.id.ToString() },
            { "shot_type", ((int)gachaShot).ToString() },
            });


            yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        }




        //----------------------------------------------------------
        //ガチャ実行フェーズ

        string msg = "";
        wait++;
        networkManager.PostResponsesFromServer<SimpleResponse>(
        DefineServerInfo.GACHA_PLAY,
        (responses) =>
        {
            wait--;

            var tmp = responses;
            DebugLogger.Log(responses);

            msg = responses.msg;

        },null,new Dictionary<string, string>() {
            { "gacha_id", select_gachaNode.id.ToString() },
            { "shot_type", ((int)gachaShot).ToString() },
            { "order_id", gacha_order_id },
            { "user_token", user_data.token.ToString() },
        });


        yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        //----------------------------------------------------------



        NowLoadingManager.hide();


        PopupWindowManager.PopupMiddleCenter(msg, "", "", () => {


        });

        OnComplete?.Invoke();

        yield break;
    }



    /// <summary>
    /// ガチャ詳細表示
    /// </summary>
    public void ShowGachaInfoWebView()
    {
        WebViewManager.Instance.Open($"gacha_info?id={select_gachaNode.id}");
    }


    /// <summary>
    /// ガチャ提供割合表示
    /// </summary>
    public void ShowGachaRate()
    {
        if (select_gachaNode == null)
        {
            return;
        }

        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                GameObject obj = InstatntFront(gacha_rate_window_name);
                GachaRateWindowContent _p = obj.GetComponent<GachaRateWindowContent>();
                _p.init();
                _p.SetGachaRateModel(response_gacha_rate);


            },

            StartCoroutine(ViewGachaRate_coroutine(() => { }))

            //他あれば追加

            );
    }
    private IEnumerator ViewGachaRate_coroutine(Action OnComplete = null)
    {
        int wait = 0;

        NowLoadingManager.showTextOnly();

        wait++;
        networkManager.PostResponsesFromServer<ResponseGachaRateModel>(
        DefineServerInfo.GACHA_RATE,
        (responses) =>
        {
            wait--;
            DebugLogger.Log(responses);
            response_gacha_rate = responses;

        }, null, new Dictionary<string, string>() {
            { "gacha_id", select_gachaNode.id.ToString() },
        });

        yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        //----------------------------------------------------------



        NowLoadingManager.hide();

        OnComplete?.Invoke();

        yield break;
    }










    /// <summary>
    /// ガチャ履歴割合表示
    /// </summary>
    public void ShowGachaLog()
    {
        if (select_gachaNode == null)
        {
            return;
        }

        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                GameObject obj = InstatntFront(gacha_log_window_name);
                GachaLogWindowContent _p = obj.GetComponent<GachaLogWindowContent>();
                _p.init();
                _p.SetGachaLogModel(response_gacha_log);


            },

            StartCoroutine(ViewGachaLog_coroutine(() => { }))

            //他あれば追加

            );
    }
    private IEnumerator ViewGachaLog_coroutine(Action OnComplete = null)
    {
        int wait = 0;

        NowLoadingManager.showTextOnly();

        wait++;
        networkManager.PostResponsesFromServer<ResponseGachaLogModel>(
        DefineServerInfo.GACHA_LOG,
        (responses) =>
        {
            wait--;
            DebugLogger.Log(responses);
            response_gacha_log = responses;

        }, null, new Dictionary<string, string>() {
            { "gacha_id", select_gachaNode.id.ToString() },
        });

        yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        //----------------------------------------------------------



        NowLoadingManager.hide();

        OnComplete?.Invoke();

        yield break;
    }

}
