using System.Collections.Generic;
using UnityEngine;
using static BattleInfo;
using CodeStage.AntiCheat.ObscuredTypes;

[CreateAssetMenu(fileName = "BaseStarBook", menuName = "DMM4/BaseStarBook")]
public class StarBookSO : ScriptableObject
{
    public ObscuredString starBookName;
    public Sprite icon;
    public ObscuredInt starBookId;
    
    public ObscuredInt canEquipCharaId;
    public ObscuredShort canEquipAttribute;
    public ObscuredShort canEquipRace;
    public ObscuredShort canEquipRole;
    public ObscuredShort canEquipWeapon;
    public ObscuredShort canEquipConstellation;

    public ObscuredInt hpFactor;
    public ObscuredInt energyFactor;
    public ObscuredInt energyRecoveryFactor;
    public ObscuredInt attackFactor;
    public ObscuredInt defenceFactor;
    public ObscuredInt attributeMasterFactor;
    public ObscuredInt criticalFactor;
    public ObscuredInt speedFactor;

    public StarBookSO GetStarBookNewInstance()
    {
        var newInstance =  CreateInstance<StarBookSO>();
        newInstance.starBookName = starBookName;
        newInstance.icon = icon;
        newInstance.starBookId = starBookId;
        
        newInstance.canEquipCharaId = canEquipCharaId;
        newInstance.canEquipAttribute = canEquipAttribute;
        newInstance.canEquipRace = canEquipRace;
        newInstance.canEquipRole = canEquipRole;
        newInstance.canEquipWeapon = canEquipWeapon;
        newInstance.canEquipConstellation = canEquipConstellation;
        
        newInstance.hpFactor = hpFactor;
        newInstance.energyFactor = energyFactor;
        newInstance.energyRecoveryFactor = energyRecoveryFactor;
        newInstance.attackFactor = attackFactor;
        newInstance.defenceFactor = defenceFactor;
        newInstance.attributeMasterFactor = attributeMasterFactor;
        newInstance.criticalFactor = criticalFactor;
        newInstance.speedFactor = speedFactor;
        return newInstance;
    }
}
