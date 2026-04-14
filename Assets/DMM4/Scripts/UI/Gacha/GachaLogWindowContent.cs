using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class GachaLogModel
{
    public string name = "";
    public string result = "";
    public int rank = 0;
    public string date = "";
}
public class ResponseGachaLogModel
{
    //response受け取り
    public List<GachaLogModel> log_data;
    public GachaNode m_gacha;
}

public class GachaLogWindowContent : WindowContentBase
{
    private ResponseGachaLogModel response_gacha_log;

    [SerializeField]
    Text GachaTitle;  //ガチャ名

    [SerializeField]
    SimpleTableScrollViewer LogListScrollViewer;  //ログ一覧

    [SerializeField]
    GameObject NoData;


    /// <summary>
    /// responseデータ受け取り
    /// </summary>
    public void SetGachaLogModel(ResponseGachaLogModel _resGachaRateModel)
    {
        response_gacha_log = _resGachaRateModel;

        //ガチャ名
        GachaTitle.text = response_gacha_log.m_gacha.name;

        //ない時のテキスト
        NoData.SetActive(response_gacha_log.log_data.Count == 0);

        //リスト生成
        LogListScrollViewer.CreateTableScroll<GachaLogModel>(response_gacha_log.log_data, (node) => {

            //押したら内容切り替え

        });
    }


}
