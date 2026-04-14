using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class GachaRateCharacterModel
{
    public string name = "";
    public string par = "";
    public int rank = 0;
}
public class GachaRateModel
{
    //ガチャ段階ごとのデータ
    public string name = ""; //ボタンラベル名
    public string rank_rate_1 = "0";
    public string rank_rate_2 = "0";
    public string rank_rate_3 = "0";
    public List<GachaRateCharacterModel> character_list;
    public string msg = ""; 
}
public class ResponseGachaRateModel
{
    //response受け取り
    public List<GachaRateModel> gacha_rate;
    public GachaNode m_gacha;
}

public class GachaRateWindowContent : WindowContentBase
{
    private ResponseGachaRateModel response_gacha_rate;

    [SerializeField]
    Text GachaTitle;  //ガチャ名

    [SerializeField]
    Text GachaMsg;  //ガチャ注意文

    [SerializeField]
    SimpleTableScrollViewer GachaRateGroupScrollViewer;  //ガチャ段階切り替えボタン

    [SerializeField]
    GachaRateTableScrollView CharacterListScrollViewer;  //キャラ一覧

    [SerializeField]
    Text[] RankRate;  //レアリティ別提供割合表示

    [SerializeField]
    GameObject ButtonRankRateLeft;
    [SerializeField]
    GameObject ButtonRankRateRight;

    /// <summary>
    /// responseデータ受け取り、上部ガチャ段階切り替えボタン生成
    /// </summary>
    public void SetGachaRateModel(ResponseGachaRateModel _resGachaRateModel)
    {
        response_gacha_rate = _resGachaRateModel;

        //ガチャ名
        GachaTitle.text = response_gacha_rate.m_gacha.name;
        GachaMsg.text = "";

        //段階切り替えボタン作成
        SetGachaRankRateButton();

        //1番目選択
        AddSelectIndex(-9999);
    }

    //ガチャ段階切り替えボタン作成
    private void SetGachaRankRateButton()
    {
        if (response_gacha_rate == null) return;

        //ボタン生成
        GachaRateGroupScrollViewer.CreateTableScroll<GachaRateModel>(response_gacha_rate.gacha_rate, (node) => {

            //押したら内容切り替え
            GachaRateModel gacha_rate = node as GachaRateModel;
            DebugLogger.Log(gacha_rate.name);

            SetCharacterList(gacha_rate.character_list);

            //レアリティ別提供割合描画
            RankRate[0].text = gacha_rate.rank_rate_1;
            RankRate[1].text = gacha_rate.rank_rate_2;
            RankRate[2].text = gacha_rate.rank_rate_3;
            RankRate[0].gameObject.transform.parent.gameObject.SetActive(gacha_rate.rank_rate_1 != "0");
            RankRate[1].gameObject.transform.parent.gameObject.SetActive(gacha_rate.rank_rate_2 != "0");
            RankRate[2].gameObject.transform.parent.gameObject.SetActive(gacha_rate.rank_rate_3 != "0");

            //注意書き
            GachaMsg.text = gacha_rate.msg;
        });

        //左右ボタンは5個以上から
        ButtonRankRateLeft.SetActive(response_gacha_rate.gacha_rate.Count >= 5);
        ButtonRankRateRight.SetActive(response_gacha_rate.gacha_rate.Count >= 5);
    }

    public void AddSelectIndex(int i=0)
    {
        GachaRateGroupScrollViewer.AddIndex(i);
    }

    private void SetCharacterList(List<GachaRateCharacterModel> gachaRateCharacterModels)
    {
        CharacterListScrollViewer.CreateTableScroll<GachaRateCharacterModel>(gachaRateCharacterModels, (node) => {

        });
    }

}
