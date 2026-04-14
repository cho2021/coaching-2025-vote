using CodeStage.AntiCheat.ObscuredTypes;
using System;

public class CharaStatus {
    #region Event
    public event Action<float> OnHPChanged;
    public event Action<float> OnEnergyChanged;
    public event Action<ObscuredFloat> OnAttributeChanged;
    public event Action OnHPMaxChanged;
    public event Action OnEnergyMaxChanged;
    public event Action OnDealHPDamaged;
    public event Action OnDealEnergyCost;
    public event Action OnHPHealed;
    public event Action OnEnergyHealed;
    public event Action OnDealDefenceResistance;
    public event Action OnDealEnergyRecovery;
    public event Action OnDealAttributeMaster;
    public event Action OnDealCriticalRate;
    public event Action<int> OnDead;
    #endregion

    #region Properties
    public ObscuredInt HPMax              { get; private set; }
    public ObscuredInt EnergyMax          { get; private set; }
    public ObscuredInt HP                 { get; private set; }
    public ObscuredInt Energy             { get; private set; }
    public ObscuredInt Attack               { get; private set; }
    public ObscuredInt Defence              { get; private set; }
    public ObscuredFloat DefenceRate        { get; private set; }
    public ObscuredFloat DefenceResistance  { get; private set; }
    public ObscuredInt AttributeMaster      { get; private set; }
    public ObscuredFloat CriticalChance     { get; private set; }
    public ObscuredFloat CriticalMultiplier { get; private set; }
    public ObscuredInt Speed                { get; private set; }
    public ObscuredInt BreakMax             { get; private set; }
    public ObscuredInt EnergyRecovery       { get; private set; }

    private ObscuredShort taunt = 0;
    private ObscuredShort Taunt
    {
        get
        {
            if(taunt == 0)
                return GridManager.Instance.GetTauntByCoord(chara.BaseProp.Coord);
            return taunt;
        }
    }
    private CharacterManager chara;
    #endregion

    #region Constructor
    public CharaStatus(CharacterManager _chara) {
        chara = _chara;
        HPMax = _chara.BaseProp.hp;
        HP = HPMax;
        Energy = 0;
        EnergyMax = _chara.BaseProp.energyMax;
        EnergyRecovery = _chara.BaseProp.energyRecovery;
        Attack = _chara.BaseProp.attack;
        Defence = _chara.BaseProp.defence;
        AttributeMaster = _chara.BaseProp.attributeMaster;
        CriticalChance = _chara.BaseProp.criticalChance;
        CriticalMultiplier = _chara.BaseProp.criticalMultiplier;
        Speed = _chara.BaseProp.speed;
        DefenceResistance = _chara.BaseProp.defenceResistance;
        DefenceRate = 1f;
    }
    #endregion

    #region HP & Energy
    public void DealHPDamage(ObscuredInt amount) {
        HP -= amount;
        if (HP < 0) HP = 0;
        OnHPChanged?.Invoke((float)HP /HPMax);
        OnDealHPDamaged?.Invoke();
        if (HP <= 0) Die();
    }

    public ObscuredBool DealEnergyCost(ObscuredInt amount){
        if(Energy < amount) return false;
        Energy -= amount;
        if(Energy<=0) Energy=0;
        OnEnergyChanged?.Invoke((float)Energy /EnergyMax);
        OnDealEnergyCost?.Invoke();
        return true;
    }

    public ObscuredBool IsEnergyExhausted()
    {
        return Energy <= 0;
    }

    public void HealHP(ObscuredInt amount)
    {
        HP += amount;
        if (HP > HPMax) HP = HPMax;
        OnHPChanged?.Invoke((float)HP / HPMax);
        OnHPHealed?.Invoke();
    }

    public void HealEnergy(ObscuredInt amount)
    {
        Energy += amount;
        if (Energy > EnergyMax) Energy = EnergyMax;
        OnEnergyChanged?.Invoke((float)Energy / EnergyMax);
        OnEnergyHealed?.Invoke();
    }
    #endregion

    #region Deal Extra Status
    public void DealDefenceResistance(ObscuredFloat amount)
    {
        DefenceResistance += amount;
        OnDealDefenceResistance?.Invoke();
    }

    public ObscuredFloat DealCriticalRate()
    {
        if (BattleManager.Instance.CheckProbability(CriticalChance))
        {
            OnDealCriticalRate?.Invoke();
            return CriticalMultiplier;
        }
        return 1f;
    }

    public void DealEnergyRecovery(ObscuredInt amount)
    {
        EnergyRecovery += amount;
        OnDealEnergyRecovery?.Invoke();
    }

    public void DealAttributeMaster(ObscuredInt amount)
    {
        AttributeMaster += amount;
        OnAttributeChanged?.Invoke((float)amount / AttributeMaster);
        OnDealAttributeMaster?.Invoke();
    }

    #endregion

    #region Death
    public ObscuredBool IsDead() {
        return HP <= 0;
    }
    public void Die()
    {
        OnDead?.Invoke(chara.BaseProp.charaId);
        chara.CurrentState.SwitchState(chara.States.Dead());
        var checkResult = ConditionManager.Instance.CheckCondition();
        if (checkResult.IsFinished)
        {
            BattleManager.Instance.SwitchState(BattleInfo.StateType.END, isWin: checkResult.IsWin);
        }
    }
    #endregion

    #region Get Fun
    //ƒƒ‚@‘ºã@Rate‚ªint‚Å‹A‚Á‚Ä‚¢‚é‚Ì‚Å0‚©1‚É‚È‚Á‚Ä‚¢‚é‚Ì‚ðC³
    public ObscuredFloat GetHPRate()
    {
        return (float)HP / (float)HPMax;
    }

    public ObscuredFloat GetEnergyRate()
    {
        return Energy / EnergyMax;
    }

    public ObscuredFloat GetDefenceResistanceRate()
    {
        if (DefenceResistance < 0)
            return 1 - DefenceResistance / 2;
        else if (DefenceResistance <= 0.75)
            return 1 - DefenceResistance;
        else
            return 1 / (1 + 4 * DefenceResistance);
    }

    public ObscuredFloat GetDefenceRate()
    {
        return Defence * DefenceRate / 100f + 1;
    }

    public ObscuredFloat GetAttrMasterRate()
    {
        return 1 + (AttributeMaster / (1000 / (chara.BaseProp.level / 100)));
    }
    #endregion

    #region Set Fun
    public void SetFullHP()
    {
        HP = HPMax;
        OnHPChanged?.Invoke(HP / HPMax);
        OnHPHealed?.Invoke();
    }

    public void SetFullEnergy()
    {
        Energy = EnergyMax;
        OnEnergyChanged?.Invoke(Energy / EnergyMax);
        OnEnergyHealed?.Invoke();
    }

    public void SetHPMax(ObscuredInt healthMax, ObscuredBool fullHealth)
    {
        this.HPMax = healthMax;
        if (fullHealth) HP = healthMax;
        OnHPMaxChanged?.Invoke();
        OnHPChanged?.Invoke(HP / healthMax);
    }

    public void SetEnergyMax(ObscuredInt mpMax, ObscuredBool fullMP)
    {
        EnergyMax = mpMax;
        if (fullMP) Energy = mpMax;
        OnEnergyMaxChanged?.Invoke();
        OnEnergyChanged?.Invoke(Energy / mpMax);
    }

    public void SetHP(ObscuredInt hp)
    {
        if (hp > HPMax)
        {
            hp = HPMax;
        }
        if (hp < 0)
        {
            hp = 0;
        }
        HP = hp;
        OnHPChanged?.Invoke(hp / HPMax);

        if (hp <= 0)
        {
            Die();
        }
    }

    public void SetEnergy(ObscuredInt mp)
    {
        if (mp > EnergyMax)
        {
            mp = EnergyMax;
        }
        if (mp < 0)
        {
            mp = 0;
        }
        Energy = mp;
        OnHPChanged?.Invoke(mp / EnergyMax);
    }
    #endregion
}

