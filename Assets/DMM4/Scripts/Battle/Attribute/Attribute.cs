using System.Collections.Generic;
using UnityEngine;
using static AttributeSO;
using CodeStage.AntiCheat.ObscuredTypes;

public class Attribute : MonoBehaviour
{
    private static List<AttributeArmorType> attributeArmorTypeList = new List<AttributeArmorType>();
    private static List<AttributeDamageType> attributeDamageTypeList = new List<AttributeDamageType>();

    public static List<AttributeDamageType> GetAllAttrbuteDamageType()
    {
        return attributeDamageTypeList;
    }

    public static List<AttributeArmorType> GetAllAttrbuteArmorType()
    {
        return attributeArmorTypeList;
    }

    private static bool init = false;
    public static void Init()
    {
        if (init)
            return;
        init = true;
        LoadSO();
    }

    public static void LoadSO()
    {
        AttributeSO so = AttributeSO.LoadSO();
        attributeArmorTypeList = so.attributeArmorTypeList;
        attributeDamageTypeList = so.attributeDamageTypeList;
    }

    public static ObscuredFloat GetMultiplier(int dmgID = 0, int armorID = 0)
    {
        Init();
        
        armorID = Mathf.Max(0, armorID); 
        dmgID = Mathf.Max(0, dmgID);
        
        if (armorID >= 0 
            && armorID < attributeArmorTypeList.Count
            && dmgID >= 0
            && dmgID < attributeDamageTypeList.Count)
        {
            return attributeArmorTypeList[armorID].modifiers[dmgID];
        }
        return 1f;
    }

    [System.Serializable]
    public class DAType
    {
        public string name = "";
    }
    [System.Serializable]
    public class AttributeDamageType : DAType
    {

    }
    [System.Serializable]
    public class AttributeArmorType : DAType
    {
        public List<ObscuredFloat> modifiers = new List<ObscuredFloat>();
    }
}
