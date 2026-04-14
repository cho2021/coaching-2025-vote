using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ショップ一覧用 NodeのClass
/// </summary>
public class ShopNode
{
    public int id = 0;
    public string name = "";
    public string description = "";
    public int payment_type = 0;
    public int payment_num = 0;
    public string payment_unit = "";
    public int limit_num = 0;
    public int soldout_hide = 0;
    public string start_date = "";
    public string end_date = "";
    public string img_url = "";
    public int user_num = 0;
}

/// <summary>
/// ショップ一覧用 TableScrollViewer
/// </summary>
public class ShopTableScrollViewer : TableScrollViewerBase
{
}
