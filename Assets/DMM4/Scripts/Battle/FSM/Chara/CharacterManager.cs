using UnityEngine;
using Spine.Unity;
using static BattleInfo;
using CodeStage.AntiCheat.ObscuredTypes;

public class CharacterManager : MonoBehaviour
{
    public CharacterBaseState CurrentState      {get; set;}
    public BaseCharaSO BaseProp                {get; set;}
    public SkeletonAnimation SkeletonAnimation  {get; set;}
    public ChatacterStateFactory States         {get; set;}
    public Vector3 StartPos                     {get; set;}
    public bool IsStateEnd                      {get; set;}
    public bool Selectable                      {get; set;}
    public bool IsActiveCharacter               {get; set;}
    public CharaStatus Status           {get; set;}
    
    public BuffManager BuffManager { get; private set; }
    public SkillManager SkillManager { get; private set; }


    void Awake(){
        States = new ChatacterStateFactory(this);
    }

    // Start is called before the first frame update
    void Start()
    {
        SkeletonAnimation = GetComponent<SkeletonAnimation>();
        BuffManager = GetComponent<BuffManager>();
        SkillManager = GetComponent<SkillManager>();
        SkillManager.Init();
        StartPos = transform.position;
        CurrentState = States.Idle();
        CurrentState.EnterState();
    }

    // Update is called once per frame
    void Update()
    {
        CurrentState.UpdateState();
    }

    public void ReceiveDamage(ObscuredInt amount){
        //var cutDamageBuff = buffableEntity.LocateBuff(BuffType.CutDamage) as CutDamageBuff;
        //if(cutDamageBuff!= null && !cutDamageBuff.isFinished && BattleManager.Instance.CheckProbability(cutDamageBuff.cutDamageExcuteRate)){
        //    amount = amount - amount * cutDamageBuff.cutDamageFactorRate;
        //}
        Status.DealHPDamage(amount);
    }

    //update start position
    public void UpdateStartPos()
    {
        StartPos = transform.position;
    }
}
