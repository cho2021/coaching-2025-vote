using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Attribute;

public class AttributeTableEditorWindow : BaseEditorWindow
{
    [MenuItem("DMM4/Tools/ArrtributeTableEditor", false, 11)]
    private static void OpenDamageTableEditor() { Init(); }
    
    private AttributeSO so;

    private static AttributeTableEditorWindow window;

    public static void Init()
    {
        // Get existing open window or if none, make a new one:
        window = (AttributeTableEditorWindow)EditorWindow.GetWindow(typeof(AttributeTableEditorWindow));
        window.minSize = new Vector2(800, 600);
    }

    private enum _Tab { Armor, Damage }
    private _Tab tab = _Tab.Armor;
    bool delete = false;

    public void OnGUI()
    {
        //TBE.InitGUIStyle();

        if (!CheckIsPlaying()) return;

        if (window == null) Init();

        if (so == null) so = AttributeSO.LoadSO();
        int startX = 0; int startY = 0;


        if (GUI.Button(new Rect(10, 10, 100, 30), "ñhå‰ëÆê´í«â¡"))
        {
            AttributeArmorType armorType = new AttributeArmorType();
            armorType.name = "ñhå‰ëÆê´";
            so.attributeArmorTypeList.Add(armorType);
            AttributeSO.UpdateLabel();
        }
        if (GUI.Button(new Rect(120, 10, 100, 30), "çUåÇëÆê´í«â¡"))
        {
            AttributeDamageType damageType = new AttributeDamageType();
            damageType.name = "çUåÇëÆê´";
            so.attributeDamageTypeList.Add(damageType);
            AttributeSO.UpdateLabel();
        }

        
        List<AttributeDamageType> damageTypeList = so.attributeDamageTypeList;
        List<AttributeArmorType> armorTypeList = so.attributeArmorTypeList;


        Rect visibleRect = new Rect(10, 50, window.position.width - 20, 300);
        Rect contentRect = new Rect(10, 50, 118 + damageTypeList.Count * 105, 5 + (armorTypeList.Count + 1) * 25);

        GUI.Box(visibleRect, "");
        scrollPos = GUI.BeginScrollView(visibleRect, scrollPos, contentRect);

        startY = 60; startX = 20;
        for (int i = 0; i < damageTypeList.Count; i++)
        {
            AttributeDamageType dmgType = damageTypeList[i];
            if (selectID == i && tab == _Tab.Damage) GUI.color = new Color(0, 1, 1, 1);
            if (GUI.Button(new Rect(startX += 105, startY, 100, 20), dmgType.name))
            {
                selectID = i; tab = _Tab.Damage;
                delete = false;
                GUI.FocusControl("");
            }
            GUI.color = Color.white;
        }


        startY = 60;
        for (int i = 0; i < armorTypeList.Count; i++)
        {
            startX = 20;

            AttributeArmorType armorType = armorTypeList[i];
            if (selectID == i && tab == _Tab.Armor) GUI.color = new Color(0, 1, 1, 1);
            if (GUI.Button(new Rect(startX, startY += 25, 100, 20), armorType.name))
            {
                selectID = i; tab = _Tab.Armor;
                delete = false;
                GUI.FocusControl("");
            }
            GUI.color = Color.white;

            if (armorType.modifiers.Count != damageTypeList.Count)
            {
                while (armorType.modifiers.Count < damageTypeList.Count) armorType.modifiers.Add(1);
                while (armorType.modifiers.Count > damageTypeList.Count) armorType.modifiers.RemoveAt(armorType.modifiers.Count - 1);
                EditorUtility.SetDirty(so);
            }

            startX += 110;
            for (int j = 0; j < damageTypeList.Count; j++)
            {
                armorType.modifiers[j] = EditorGUI.DelayedFloatField(new Rect(startX, startY, 90, 20), armorType.modifiers[j]);
                startX += 105;
            }
        }

        GUI.EndScrollView();


        startX = 10; startY = 360;

        if (selectID >= 0)
        {
            DAType daInstance = null;
            if (tab == _Tab.Damage)
            {
                selectID = Mathf.Min(selectID, damageTypeList.Count - 1);
                if (selectID <= -1) return;
                daInstance = damageTypeList[selectID];
            }
            if (tab == _Tab.Armor)
            {
                selectID = Mathf.Min(selectID, armorTypeList.Count - 1);
                if (selectID <= -1) return;
                daInstance = armorTypeList[selectID];
            }

            GUI.Label(new Rect(startX, startY, 200, 17), "ëÆê´:");
            daInstance.name = EditorGUI.DelayedTextField(new Rect(startX + 80, startY, 150, 17), daInstance.name);

            string label = "";
            if (tab == _Tab.Damage)
            {
                for (int i = 0; i < armorTypeList.Count; i++)
                {
                    label += " - cause " + (armorTypeList[i].modifiers[selectID] * 100).ToString("f0") + "% damage to " + armorTypeList[i].name + "\n";
                }
            }
            if (tab == _Tab.Armor)
            {
                for (int i = 0; i < damageTypeList.Count; i++)
                {
                    label += " - take " + (armorTypeList[selectID].modifiers[i] * 100).ToString("f0") + "% damage from " + damageTypeList[i].name + "\n";
                }
            }
            GUI.Label(new Rect(startX, startY += spaceY + 10, window.position.width - 20, 150), label);


            startX = 300; startY = 360;

            if (!delete)
            {
                if (GUI.Button(new Rect(startX, startY, 80, 20), "çÌèú")) delete = true;
            }
            else if (delete)
            {
                if (GUI.Button(new Rect(startX, startY, 80, 20), "ÉLÉÉÉìÉZÉã")) delete = false;
                GUI.color = Color.red;
                if (GUI.Button(new Rect(startX += 90, startY, 80, 20), "ämíË"))
                {
                    if (tab == _Tab.Damage) damageTypeList.RemoveAt(selectID);
                    if (tab == _Tab.Armor) armorTypeList.RemoveAt(selectID);
                    AttributeSO.UpdateLabel();
                    selectID = -1;
                }
                GUI.color = Color.white;
            }
        }


        if (GUI.changed) EditorUtility.SetDirty(so);

        return;
    }
}
