using CodeStage.AntiCheat.ObscuredTypes;
using System.Collections.Generic;
using UnityEngine;
public struct DefineGameData 
{
   
    public static readonly string OneSignalAppID = "ab02b758-d290-4927-b856-28870b1fd793";

#if SB
    public const string SERVER_URL = "https://testdmm4.saikyo.biz/";
    public const string DMM_APP_ID = "685338";  //アプリID
    public const string UPDATE_URL = "https://www.dmm.co.jp/app/-/appstore/download?action=detail&content_id="+ DMM_APP_ID + "&is_digital=0";
    public const string RESOURCES_URL = "https://dja6bo108gfe4.cloudfront.net/";
#else
    public const string SERVER_URL = "https://testdmm4.saikyo.biz/";    //
    public const string DMM_APP_ID = "685338";  //アプリID
    public const string UPDATE_URL = "https://www.dmm.co.jp/app/-/appstore/download?action=detail&content_id="+ DMM_APP_ID + "&is_digital=0";
    public const string RESOURCES_URL = "https://d1lhpw2p91ra0q.cloudfront.net/";
#endif

#if UNITY_EDITOR
    public const string OS_TYPE = "3";
#elif UNITY_ANDROID
    public const string OS_TYPE = "2";
#elif UNITY_WEBGL
    public const string OS_TYPE = "1";
#else
    public const string OS_TYPE = "0";
#endif

    public const string ITEM_TYPE_STARSTONE = "1";
    public const string ITEM_TYPE_STARSTONE_FREE = "2";
    public const string ITEM_TYPE_FRIEND_POINT = "3";
    public const string QUEST_START = "1";
    public const string QUEST_END = "2";
    public const string LocalDB = "DataBase.db";

    public enum PaymentType
    {
        STONE = 0,
        PURCHASE_STONE_ONLY = 1,
        MONEY = 2,
        ITEM = 3,
        PLATFORM_POINT = 4,
        STONE_OR_ITEM = 5,
    }
    public enum StoneType
    {
        STONE = 1,
        GACHA = 2,
        SHOP = 3
    }
}

public struct DefineErrorCode
{
    public const string ERROE_MASTER_DATA_UPDATE ="1";
    public const string ERROR_DB_UPDATE = "2";
    public const string ERROR_INVALID_DATA = "3";
    public const string ERROR_INVALID_SCHEDULE = "4";
    public const string ERROE_COST_SHORTAGE = "5";
    public const string ERROE_FORCE_UPDATE = "6";

    public const int ERROE_NETWORK_MAINTENANCE = 503;
    public const int ERROE_NETWORK_SERVER = 404;
    public const string MESSAGE_ERROE_NETWORK_SERVER = "サーバーエラー";
    public const string POPUP_ERROR_CLOSE = "close";
    public const string POPUP_ERROR_TITLE = "title";

    public static string MESSAGE_APP_VERSION
    {
        get
        {
#if UNITY_ANDROID
            return "新しいバージョンがあります。\nアップデートをお願いします。";
#else    
            return "新しいバージョンがあります。\nリロードをお願いします。";
#endif
        }
    }

}

public struct DefineServerInfo
{
    public const string HOME_INDEX = "home_index";
    public const string SHOP_INDEX = "shop_index";
    public const string SHOP_BUY = "shop_buy";
    public const string GACHA_INDEX = "gacha_index";
    public const string GACHA_PLAY = "gacha_play";
    public const string GACHA_RATE = "gacha_rate";
    public const string GACHA_LOG = "gacha_log";
    public const string GACHA_PURCHASE = "gacha_purchase";
    public const string USERDATA = "UserData";
    public const string QUEST_CONTROLLER = "user_quest";
    public const string USERDATA_CONTROLLER = "UserDataTest";
    public const string USERDATA_SETNAME = "userdata_settext";
}

public static class BattleInfo
{
    //Animation
    public enum AnimationState
    {
        IDLE,
        WALK,
        ATTACK,
        DAMAGE,
        DEAD
    }
    //TimeScale
    public static ObscuredInt battleTimeScale = 1;
    public static readonly ObscuredInt iconSpeed = battleTimeScale * 10;
    //BattleFieldSize
    public static readonly int gridHeight = 3;
    public static readonly int gridWidth = 3;
    //Position and Color
    public static readonly Vector3 SkillPos = new Vector3(0f, 0f, 40f);
    public static readonly Color32 DefaultGridColor = new Color32(255, 255, 255, 255);
    public static readonly Color32 MarkGridColor = new Color32(255, 0, 0, 255);

    public enum StateType
    {
        INIT,
        START,
        WAIT,
        ACTION,
        PERFORM,
        CHECK,
        END
    }
    public enum BuffType
    {
        EnergyRecovey,
        BanSkill,
        Confusion,
        CutDamage,
        DeathCount,
        PAtk,
        Posion,
        Speed
    }
    
    #region Skill
    public enum CostType
    {
        HP = 1,
        ENERGY
    }
    
    public enum TargetType
    {
        ENEMY = 1,
        HERO,
        SELF
    }

    public enum SkillSetType
    {
        NROMAL = 1,
        ACTIVE,
        PASSIVE
    }

    public enum SkillType
    {
        ATTACK = 1,
        ENERGYRECOVERY,
        ADDBUFF
    }

    public enum SkillReferType
    {
        HP = 1, 
        ENERGYRECOVERY, 
        ATTACK, 
        DEFENCE,
        ATTRIBUTEMASTER,
        DEFENCERESISTANCE,
        SPEED,
        ENERGYMAX,
        HPMAX
    }

    public enum TriggerType
    {
        ONSAMEATTRIBUTE = 1,
        ONHPPERCENT,
    }
    
    public enum TiggerCalcutionType
    {
        LESS = 1,
        MORE,
        EQUAL,
        LESSOREQUAL,
        MOREOREQUAL,
        NOTEQUAL
    }
    #endregion
    
    #region Chara
    public enum CharaType
    {
        ENEMY,
        HERO
    }
    
    public enum Race
    {
        HUMAN,
        ELF,
        ORC,
        UNDEAD,
        DRAGON,
        BEAST,
        GOD,
        DEMON,
        MACHINE,
        OTHER
    }

    public enum Role
    {  
        TANK,
        DPS,
        HEALER,
        SUPPORT,
        OTHER
    }
    
    public enum Weapon
    {  
        SWORD,
        AXE,
        SPEAR,
        BOW,
        STAFF,
        OTHER
    }

    public enum Constellation
    {
        AQUARIUS,
        PISCES,
        ARIES,
        TAURUS,
        GEMINI,
        CANCER,
        LEO,
        VIRGO,
        LIBRA,
        SCORPIO,
        SAGITTARIUS,
        CAPRICORN,
        OTHER
    }

    public enum Side
    {
        
    }

    public enum Rarity
    {

    }
    #endregion
    
    #region AI
    public enum AIActionPattern
    {
        ATTACK,
        DEFEND,
        BUFF,
        DEBUFF,
        HEAL,
        SUMMON,
        MOVE,
        ESCAPE
    }
    #endregion
}