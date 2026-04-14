using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class GachaButtonContent : MonoBehaviour
{
    [SerializeField]
    Button btn;

    [SerializeField]
    GameObject label;

    [SerializeField]
    GameObject payment_icon;

    [SerializeField]
    GameObject payment_num;

    [SerializeField]
    GameObject sale_text;

    const string label_base = "@連まわす";
    const string sale_type_1 = "初回@";
    const string sale_type_2 = "毎日初回@";
    const string sale_type_free = "1日1回無料";

    private enum GachaSaleType { 
        None = 0,
        FIRST,
        EVERYDAY
    }

    public void reset()
    {
        if (label != null)          label.GetComponent<Text>().text = "";
        if (payment_icon != null)   payment_icon.GetComponent<Image>().sprite = null;
        if (payment_num != null)    payment_num.GetComponent<Text>().text = "";
        if (sale_text != null)      sale_text.GetComponent<Text>().text = "";
        sale_text.SetActive(false);
    }

    public void init(GachaNode gachaNode, GachaCanvasManager.GachaShotType gachaShotType)
    {
        reset();


        switch (gachaNode.payment_type)
        {
            case (int)DefineGameData.PaymentType.STONE:
                TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.stone_free_url);
                break;

            case (int)DefineGameData.PaymentType.PURCHASE_STONE_ONLY:
                TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.stone_url);
                break;

            case (int)DefineGameData.PaymentType.MONEY:
                //TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.user_item_url);
                break;

            case (int)DefineGameData.PaymentType.ITEM:
                TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.user_item_url);
                break;

            case (int)DefineGameData.PaymentType.PLATFORM_POINT:
                TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.user_item_url);
                break;

            case (int)DefineGameData.PaymentType.STONE_OR_ITEM:
                if (gachaNode.user_item_num > 0)
                {
                    TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.user_item_url);
                }
                else
                {
                    TextureAssetsManager.Instance.LoadTexture(payment_icon, gachaNode.stone_free_url);
                }
                break;
        }


        switch (gachaShotType)
        {
            case GachaCanvasManager.GachaShotType.ONE:
                btn.interactable = gachaNode.enable_one;
                label.GetComponent<Text>().text = label_base.Replace("@", "1");
                payment_num.GetComponent<Text>().text = gachaNode.payment_num.ToString();

                if (gachaNode.sale_one)
                {
                    if (gachaNode.one_sale_type == (int)GachaSaleType.EVERYDAY && gachaNode.one_sale_price == 0)
                    {
                        sale_text.GetComponent<Text>().text = sale_type_free;
                    }
                    else
                    {
                        sale_text.GetComponent<Text>().text = (gachaNode.one_sale_type == (int)GachaSaleType.FIRST ? sale_type_1 : sale_type_2).Replace("@", (gachaNode.one_sale_price == 0 ? "無料" : gachaNode.one_sale_price.ToString()));
                    }
                    sale_text.SetActive(true);
                }

                break;
            case GachaCanvasManager.GachaShotType.SHOT:
                btn.interactable = gachaNode.enable_shot;
                label.GetComponent<Text>().text = label_base.Replace("@", gachaNode.shot_num.ToString());
                payment_num.GetComponent<Text>().text = gachaNode.payment_shot_num.ToString();

                if (gachaNode.sale_shot)
                {
                    if (gachaNode.shot_sale_type == (int)GachaSaleType.EVERYDAY && gachaNode.shot_sale_price == 0)
                    {
                        sale_text.GetComponent<Text>().text = sale_type_free;
                    }
                    else
                    {
                        sale_text.GetComponent<Text>().text = (gachaNode.shot_sale_type == (int)GachaSaleType.FIRST ? sale_type_1 : sale_type_2).Replace("@", (gachaNode.shot_sale_price == 0 ? "無料" : gachaNode.shot_sale_price.ToString()));
                    }
                    sale_text.SetActive(true);
                }
                break;
        }


    }
}
