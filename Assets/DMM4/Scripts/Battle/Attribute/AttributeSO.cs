using System.Collections.Generic;
using UnityEngine;
using static Attribute;

[CreateAssetMenu(fileName = "AttributeSO", menuName = "DMM4/AttributeSO")]
public class AttributeSO : ScriptableObject
{
    public List<AttributeArmorType> attributeArmorTypeList = new List<AttributeArmorType>();
    public List<AttributeDamageType> attributeDamageTypeList = new List<AttributeDamageType>();

    public static AttributeSO LoadSO(){
        return Resources.Load<AttributeSO>("Scriptable/Attribute/AttributeSO");
    }

    #region runtime code
    public static AttributeSO Instance;
    public static AttributeSO Init()
    {
        if (Instance == null)
        {
            Instance = LoadSO();
        }
        return Instance;
    }

    public static AttributeSO GetSO() { return Init(); }
    public static List<AttributeArmorType> GetAttributeArmorList() { return Init().attributeArmorTypeList; }
    public static List<AttributeDamageType> GetAttributeDamageList() { return Init().attributeDamageTypeList; }

    public static string[] armorlb;
    public static string[] damagelb;
    public static void UpdateLabel()
    {
        armorlb = new string[GetAttributeArmorList().Count];
        for (int i = 0; i < GetAttributeArmorList().Count; i++) armorlb[i] = i + " - " + GetAttributeArmorList()[i].name;

        damagelb = new string[GetAttributeDamageList().Count];
        for (int i = 0; i < GetAttributeDamageList().Count; i++) damagelb[i] = i + " - " + GetAttributeDamageList()[i].name;
    }
    #endregion

}
