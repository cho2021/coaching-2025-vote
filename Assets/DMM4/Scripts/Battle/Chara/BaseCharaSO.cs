using System.Collections.Generic;
using UnityEngine;
using static BattleInfo;
using CodeStage.AntiCheat.ObscuredTypes;

[CreateAssetMenu(fileName = "BaseChara", menuName = "DMM4/Chara/BaseChara")]
public class BaseCharaSO :ScriptableObject
{
    public ObscuredString charaName;
    public Sprite icon;
    //メモ　村上　行動準アイコン更新用
    public Sprite queueIcon;
    public Sprite brokeImg;
    public CharaType charaType;
    public ObscuredInt charaId;
    public ObscuredInt level;
    public ObscuredInt hp;
    public ObscuredInt energyMax;
    public ObscuredInt energyRecovery;
    public ObscuredInt attack;
    public ObscuredInt defence;
    public ObscuredInt attributeType;
    public ObscuredInt attributeMaster;
    public ObscuredFloat criticalChance;
    public ObscuredFloat criticalMultiplier;
    public ObscuredFloat defenceResistance;
    public ObscuredInt speed;
    public ObscuredInt breakMax;
    public ObscuredInt breakValue;

    public Race race;
    public Role role;
    public Weapon weapon;
    public Constellation constellation;
    public StarBookSO starBook;
    public Side side;
    public Rarity rarity;

    //public ObscuredInt poisionResistance;
    //public ObscuredInt venomResistance;
    //public ObscuredInt darkResistance;
    //public ObscuredInt blindResistance;
    //public ObscuredInt confuseResistance;
    //public ObscuredInt curseResistance;
    //public ObscuredInt silenceResistance;
    //public ObscuredInt enchantResistance;
    //public ObscuredInt swoonResistance;
    //public ObscuredInt petrifactionResistance;
    //public ObscuredInt freezeResistance;
    //public ObscuredInt fearResistance;
    //public ObscuredInt sealResistance;
    //public ObscuredInt undeadResistance;

    public List<SkillSetSO> activeSkillSets= new List<SkillSetSO>();
    public List<SkillSetSO> passiveSkillSets = new List<SkillSetSO>();
    
 
    public GameObject model;
    public ObscuredVector2Int Coord;

    //public virtual BaseCharaSO GetCharaNewInstance();
    public virtual BaseCharaSO SetNewInstancePara(BaseCharaSO template, BaseCharaSO newValue)
    {
        //newValue.charaName = template.charaName;
        //newValue.icon = template.icon;
        //newValue.brokeImg = template.brokeImg;
        //newValue.charaType = template.charaType;
        //newValue.charaId = template.charaId;
        //newValue.level = template.level;
        //newValue.hp = template.hp;
        //newValue.energyMax = template.energyMax;
        //newValue.attack = template.attack;
        //newValue.defence = template.defence;
        //newValue.defenceResistance = template.defenceResistance;
        //newValue.attributeMaster = template.attributeMaster;
        //newValue.criticalChance = template.criticalChance;
        //newValue.criticalMultiplier = template.criticalMultiplier;
        //newValue.speed = template.speed;
        //newValue.attributeType = template.attributeType;
        //newValue.race = template.race;
        //newValue.poisionResistance = template.poisionResistance;
        //newValue.venomResistance = template.venomResistance;
        //newValue.darkResistance = template.darkResistance;
        //newValue.blindResistance = template.blindResistance;
        //newValue.confuseResistance = template.confuseResistance;
        //newValue.curseResistance = template.curseResistance;
        //newValue.silenceResistance = template.silenceResistance;
        //newValue.enchantResistance = template.enchantResistance;
        //newValue.swoonResistance = template.swoonResistance;
        //newValue.petrifactionResistance = template.petrifactionResistance;
        //newValue.freezeResistance = template.freezeResistance;
        //newValue.fearResistance = template.fearResistance;
        //newValue.sealResistance = template.sealResistance;
        //newValue.undeadResistance = template.undeadResistance;
        //newValue.activeSkillSets = template.activeSkillSets;
        //newValue.model = template.model;
        //newValue.Coord = template.Coord;
        return newValue;
    }
}
