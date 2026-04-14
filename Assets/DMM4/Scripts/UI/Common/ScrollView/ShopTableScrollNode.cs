using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopTableScrollNode : TableScrollNodeBase
{

    //見た目に必要なものを用意
    [SerializeField]
    Text ShopName = null;

    [SerializeField]
    Text ShopPrice = null;

    [SerializeField]
    Text LimitNum = null;

    [SerializeField]
    Text OpenDate = null;

    [SerializeField]
    GameObject ShopImg;

    [SerializeField]
    GameObject Soldout;

    /// <summary>
    /// 映る際に見た目反映
    /// </summary>
    public override void onShow(int itemIndex)
    {
        ShopNode shopNode = (ShopNode)table[itemIndex];
        ShopName.text = shopNode.name;
        ShopPrice.text = $"{(shopNode.payment_unit)} {shopNode.payment_num}";
        LimitNum.text = (shopNode.limit_num == 0) ? "無制限" : $"購入数{shopNode.user_num}/{shopNode.limit_num}";
        OpenDate.text = (shopNode.start_date == shopNode.end_date) ? " " : $"{shopNode.start_date} ～ {shopNode.end_date}";

        //キャラアイコンロード
        TextureAssetsManager.Instance.LoadTexture(ShopImg, shopNode.img_url);

        //売り切れ
        bool flg_soldout = (shopNode.limit_num > 0 && shopNode.user_num >= shopNode.limit_num);
        Soldout.SetActive(flg_soldout);
        FocusOnly = flg_soldout;
    }

}
