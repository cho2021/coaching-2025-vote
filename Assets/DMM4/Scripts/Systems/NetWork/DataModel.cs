using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;


[JsonObject]
public class SimpleResponse
{
    [JsonProperty("msg")]
    public string msg { get; set; }

    [JsonProperty("ver")]
    public string ver { get; set; }
}
#region User
[Serializable]
public class UserDataModel
{
    public int user_id {get;set;}
    public int device_id {get;set;}
    public int platform_id {get;set;}
    public string name {get;set;}
    public string pf_nickname{get;set;}
    public string appeal {get;set;}
    public int level {get;set;}
    public int exp {get;set;}
    public int starstone {get;set;}
    public int starstone_free {get;set;}
    public int friend_point {get;set; }
    public int token { get; set; }
    public int tutorial_progress{get;set;}
}

[Serializable]
public class UserLoginModel{

}

[Serializable]
public class UserQuestModel
{
    public int user_id;
    public int quest_id;
    public int status;
    public int score;
    public string clear_time;
}

[Serializable]
public class UserCharacterModel{

}

[Serializable]
public class UserPresentModel{

}
#endregion

#region Master
[Serializable]
public class MasterLoginItemModel{

}

[Serializable]
public class MasterQuestModel 
{
    public uint id;
    public uint type;
    public string name;
    public string detail;
    public ushort difficulty;
    public ushort star;
    public ushort cost;
    public uint open_id;
    public ushort open_condition;
    public uint open_value;
    public string icon;
    public string bg;
    public ushort open_day;
    public string open_at;
    public string close_at;
}

[Serializable]
public class MasterQuestGroupMode
{
    public uint id;
    public string name;
    public string detail;
    public string icon;
    public string bg;
    public ushort open_day;
    public string open_at;
    public string close_at;
}

[Serializable]
public class MasterCharacterModel{

}

[Serializable]
public class MasterGachaModel{

}

[Serializable]
public class MasterShopModel{

}

[Serializable]
public class MasterActiveSkillMode
{
    public ObscuredInt id;
    public string name;
    public string icon;
    public string description;
    public ObscuredInt skillType;
    public ObscuredInt targetType;
    public ObscuredInt costTpye;
    public ObscuredInt costValue;
    public ObscuredInt cd;
    public ObscuredVector2Int[] skillRange;
    public ObscuredInt count;
    public BaseBuffSO[] buffs;
    public ObscuredVector2Int moveCoord;
    //public string excutorEffect;
    //public string inflictedCharaEffect;
}

/// <summary>
/// 課金アイテムデータ 課金石はもちろん、便宜上課金直回しのガチャのデータも同梱予定
/// </summary>
[Serializable]
public class MasterStoneModel
{
    public int id;
    public string title;
    public int price;
    public string description;
    public string image_url;
    public int type;
    public int type_id;
    public int num;
    public int gacha_shot_type;
}

#endregion

#region Canvas
[Serializable]
public class HomeCanvasDataModel
{
    public string bg;
    public string favo_chara;
    public List<HomeCanvasDataModel_home_chara> home_chara;
}
public class HomeCanvasDataModel_home_chara
{
    public string url;
    public string name;
    public string text;
}


[Serializable]
public class ShopCanvasDataModel
{
    public string bg;
    public string shop_chara;
    public List<ShopNode> shop_list;
}

[Serializable]
public class GachaCanvasDataModel
{
    public string bg;
    public List<GachaNode> gacha_list;
}

#endregion

[Serializable]
public class StoneDataModel
{
    public int stone;
    public int stone_free;
}

[Serializable]
public class ResponseObjects
{
	public int                      master_data_version;
	public UserDataModel            user_data;
    public UserLoginModel           user_login;
	public UserQuestModel[]         user_quest;
    public UserCharacterModel[]     user_character;
    public UserPresentModel[]       user_present;
    public MasterLoginItemModel[]   master_login_item;
	public MasterQuestModel[]       master_quest;
    public MasterCharacterModel[]   master_character;
    public MasterGachaModel[]       master_gacha;
    public MasterShopModel[]        master_shop;
    public HomeCanvasDataModel      home_canvas;
    public ShopCanvasDataModel      shop_canvas;
    public GachaCanvasDataModel     gacha_canvas;
    public StoneDataModel           stone_data;
}