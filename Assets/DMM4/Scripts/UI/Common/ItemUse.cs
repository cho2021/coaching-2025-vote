using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class ItemUseNode { 
    public string icon_url;
    public string before_text;
    public string after_text;
}


/// <summary>
/// アイテム消費系ウィンドウ
/// </summary>
public class ItemUse : MonoBehaviour
{

    [SerializeField]
    GameObject Icon;

    [SerializeField]
    Text beforeText;

    [SerializeField]
    Text afterText;

    public void Init(ItemUseNode node)
    {
        TextureAssetsManager.Instance.LoadTexture(Icon, node.icon_url);
        beforeText.text = node.before_text;
        afterText.text = node.after_text;
        gameObject.SetActive(true);
    }



}

public static class ItemUseUtil
{

    /// <summary>
    /// 消費確認ウィンドウの表示準備
    /// </summary>
    public static void SetPlayGachaWindow(GachaNode select_gachaNode, StoneDataModel stoneData, GachaCanvasManager.GachaShotType gachaShotType, out bool itemuse, out List<ItemUseNode> items)
    {
        itemuse = true;
        items = new List<ItemUseNode>();

        //何連
        int shot_num = 1;
        if (gachaShotType == GachaCanvasManager.GachaShotType.SHOT)
        {
            shot_num = select_gachaNode.shot_num;
        }

        //支払いタイプによる分岐
        switch (select_gachaNode.payment_type)
        {
            case (int)DefineGameData.PaymentType.STONE:
                {
                    //石増減表示
                    int num = (gachaShotType == GachaCanvasManager.GachaShotType.ONE) ? select_gachaNode.payment_num : select_gachaNode.payment_shot_num;

                    int use_stone_free = (num >= stoneData.stone_free) ? stoneData.stone_free : num;
                    int use_stone = num - use_stone_free;
                    items.Add(new ItemUseNode()
                    {
                        before_text = stoneData.stone_free.ToString(),
                        after_text = (stoneData.stone_free - use_stone_free).ToString(),
                        icon_url = select_gachaNode.stone_free_url,
                    });
                    items.Add(new ItemUseNode()
                    {
                        before_text = stoneData.stone.ToString(),
                        after_text = (stoneData.stone - use_stone).ToString(),
                        icon_url = select_gachaNode.stone_url,
                    });
                }
                break;

            case (int)DefineGameData.PaymentType.PURCHASE_STONE_ONLY:
                {
                    //石増減表示
                    int num = (gachaShotType == GachaCanvasManager.GachaShotType.ONE) ? select_gachaNode.payment_num : select_gachaNode.payment_shot_num;

                    items.Add(new ItemUseNode()
                    {
                        before_text = stoneData.stone.ToString(),
                        after_text = (stoneData.stone - num).ToString(),
                        icon_url = select_gachaNode.stone_url,
                    });
                }
                break;

            case (int)DefineGameData.PaymentType.MONEY:
                {

                }
                break;

            case (int)DefineGameData.PaymentType.ITEM:
                {
                    int num = (gachaShotType == GachaCanvasManager.GachaShotType.ONE) ? select_gachaNode.payment_num : select_gachaNode.payment_shot_num;
                    items.Add(new ItemUseNode()
                    {
                        before_text = select_gachaNode.user_item_num.ToString(),
                        after_text = (select_gachaNode.user_item_num - num).ToString(),
                        icon_url = select_gachaNode.user_item_url,
                    });
                }
                break;

            case (int)DefineGameData.PaymentType.PLATFORM_POINT:
                { 
                    itemuse = false; 
                }
                break;

            case (int)DefineGameData.PaymentType.STONE_OR_ITEM:
                {
                    if (select_gachaNode.user_item_num > 0)
                    {
                        //アイテム増減表示
                        items.Add(new ItemUseNode()
                        {
                            before_text = select_gachaNode.user_item_num.ToString(),
                            after_text = (select_gachaNode.user_item_num - shot_num).ToString(),
                            icon_url = select_gachaNode.user_item_url,
                        });
                    }
                    else
                    {
                        //石増減表示
                        int num = (gachaShotType == GachaCanvasManager.GachaShotType.ONE) ? select_gachaNode.payment_num : select_gachaNode.payment_shot_num;

                        int use_stone_free = (num >= stoneData.stone_free) ? stoneData.stone_free : num;
                        int use_stone = num - use_stone_free;
                        items.Add(new ItemUseNode()
                        {
                            before_text = stoneData.stone_free.ToString(),
                            after_text = (stoneData.stone_free - use_stone_free).ToString(),
                            icon_url = select_gachaNode.stone_free_url,
                        });
                        items.Add(new ItemUseNode()
                        {
                            before_text = stoneData.stone.ToString(),
                            after_text = (stoneData.stone - use_stone).ToString(),
                            icon_url = select_gachaNode.stone_url,
                        });
                    }
                }
                break;
        }
    }
}
