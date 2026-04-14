using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using static BattleInfo;
using static DG.Tweening.DOTweenAnimation;

public class BattleManager : MonoBehaviour
{
    #region Singleton and State Definition
    public static BattleManager Instance { get; private set; }
    
    //state and factory
    public TurnBattleBaseState CurrentState { get; set; }
    public TurnBattleStateFactory Factory { get; private set; }
    #endregion

    #region Chara List
    public List<CharacterManager> HeroList { get; private set; }
    public List<CharacterManager> EnemyList { get; private set; }
    public List<CharacterManager> AllCharaList { get; private set; }
    public List<CharacterManager> AliveHeroList { get; private set; }
    public List<CharacterManager> AliveEnemyList { get; private set; }
    public List<CharacterManager> CharaOrderList { get; private set; }
    #endregion

    #region BattleInfo
    public int CurrentWave  { get;  set; }
    public int TotalWave    { get;  set; }
    public int CurrentTurn  { get;  set; }
    public int TotalTurn    { get;  set; }
    public bool IsProgressPause { get; set; }
    public AIEntity.AutoBattleType HeroAutoBattleMode { get; set; }
    [SerializeField] Transform skillPos;
    public Transform SkillPos{get =>skillPos;}
    [SerializeField] GameObject resultScreen;
    public GameObject ResultScreen{get{return resultScreen;}}
    public List<SkillSetSO> subturnSkillSets;
    #endregion

    #region Events
    public Action OnTurnStart;
    public Action<int> OnSelectEnemy;
    public Action<int> OnSubTurnEnd;
    #endregion

    #region Template
    [SerializeField ]List<BaseCharaSO> charas;
    #endregion


    //メモ　村上　タイムラインマネージャーアクセス用
    public TimelineManager timelineManager;
    //メモ　村上　デモ用　スキル画像配置
    public List<Sprite> skillSprites;

    void Awake(){
        //init self
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;

        HeroAutoBattleMode = AIEntity.AutoBattleType.NONE;
        
        //initialize wave and turn for debug
        CurrentWave = 1;
        CurrentTurn = 0;
        TotalTurn = 10;
        TotalWave = 3;
    }

    // Start is called before the first frame update
    void Start()
    {
        InitList();
        
        //init
        InitChara();
        InitPassiveSkillSet();
        EffectObjPool.Instance.InitializePool(AllCharaList);
        
        SwitchState(StateType.START);
        UICharaQueue.OnSubTurnStart += ()=>{SwitchState(StateType.ACTION);};
        UICharaSelector.OnUserCommandEnd += (SkillSetSO selectedSkillSet)=>{SwitchState(StateType.PERFORM,selectedSkillSet);};
    }

    // Update is called once per frame
    void Update()
    {
        CurrentState.UpdateState();
    }
    
    #region Initialize
    void InitList(){
        HeroList = new List<CharacterManager>();
        AliveHeroList = new List<CharacterManager>();
        EnemyList = new List<CharacterManager>();
        AliveEnemyList = new List<CharacterManager>();
        AllCharaList = new List<CharacterManager>();
        CharaOrderList = new List<CharacterManager>();
        subturnSkillSets = new List<SkillSetSO>();
        //charas = new List<BaseCharaSO>();
    }

    //キャラ初期化　メモ 村上
    void InitChara(){
        for(int i=0;i<charas.Count;i++){
            GameObject charaObj = Instantiate(charas[i].model);
            CharacterManager _charaStateMachine =  charaObj.GetComponent<CharacterManager>();
            charaObj.layer = LayerMask.NameToLayer(charas[i].charaType.ToString());
            _charaStateMachine.BaseProp = charas[i];
            _charaStateMachine.Status = new CharaStatus(_charaStateMachine);
            switch(_charaStateMachine.BaseProp.charaType){
                case CharaType.HERO:
                    GridManager.Instance.SetCharacter(charaObj,true,_charaStateMachine.BaseProp.Coord);
                    HeroList.Add(_charaStateMachine);
                    break;
                case CharaType.ENEMY:
                    GridManager.Instance.SetCharacter(charaObj,false,_charaStateMachine.BaseProp.Coord);
                    EnemyList.Add(_charaStateMachine);
                    break;
            }
            AllCharaList.Add(_charaStateMachine);
        }
        SortActiveCharaBySpeed();
        AliveHeroList = HeroList;
        AliveEnemyList = EnemyList;
    }

    void InitPassiveSkillSet()
    {
        if (CharaOrderList == null || CharaOrderList.Count <= 0) return;
        for (int i = 0; i < CharaOrderList.Count; i++)
        {
            var passiveSkillSets = CharaOrderList[i].BaseProp.passiveSkillSets;
            
            if (passiveSkillSets == null || passiveSkillSets.Count <= 0) continue;
            foreach (var skillSet in passiveSkillSets)
            {
                skillSet.Init(CharaOrderList[i]);
                CharaOrderList[i].StartCoroutine(skillSet.Execute());
            }
        }
    }
    #endregion

    public List<CharacterManager> GetTargetList(BaseSkillSO _skill)
    {
        switch (_skill.targetType)
        {
            case (int)BattleInfo.TargetType.HERO:
                return AliveHeroList;
            case (int)BattleInfo.TargetType.ENEMY:
                return AliveEnemyList;
            case (int)BattleInfo.TargetType.SELF:
                return new List<CharacterManager> { _skill.Excutor };
            default:
                return null;
        }
    }

    public void SortActiveCharaBySpeed(){
        CharaOrderList = AllCharaList.Where(item => !item.Status.IsDead()).OrderByDescending(item => item.Status.Speed).ToList();
    }

    public bool CheckProbability(float chance){
        return UnityEngine.Random.value <= chance;
    }

    #region Switch State
    //switch battle state to new state
    public void SwitchState(StateType newState, SkillSetSO selectedSkillSet = null, bool isWin = false){

        if(Factory == null) {
            Factory = new TurnBattleStateFactory(this);
            CurrentState = Factory.Start();
            CurrentState.EnterState();
            return;
        }

        switch(newState){
            case StateType.INIT:
                CurrentState.SwitchState(Factory.Init());
                break;
            case StateType.START:
                CurrentState.SwitchState(Factory.Start());
                break;
            case StateType.ACTION:
                CurrentState.SwitchState(Factory.Action());
                break;
            case StateType.PERFORM:
                CurrentState.SwitchState(Factory.Perform(selectedSkillSet));
                break;
            case StateType.END:
                CurrentState.SwitchState(Factory.End(isWin));
                break;
            case StateType.CHECK:
                CurrentState.SwitchState(Factory.Check());
                break;
            case StateType.WAIT:
                CurrentState.SwitchState(Factory.Wait());
                break;
        }
    }
    #endregion
}
