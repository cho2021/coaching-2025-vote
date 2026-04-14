using UnityEngine;
using System.Collections.Generic;
using System;
using static BattleInfo;

public class UICharaSelector : UIBase
{
    Camera mainCamera;
    [SerializeField]Transform selector;
    Dictionary<Vector2Int,CharacterManager> gridCellCharas;
    GameObject[,] gridCells;
    SkillSetSO selectedSkillSet;
    //Transform cacheTarget;
    public static Action<SkillSetSO> OnUserCommandEnd;
    List<CharacterManager> targetList;
    

    private void Start() {
        mainCamera = Camera.main;
        UICharaAction.OnSkillButtonClicked += SetAbilityInfo;
        targetList = new List<CharacterManager>();
    }

    private void Update() {
        if(BattleManager.Instance.CurrentState is not TurnBattleActionState) return;
        if(!Input.GetMouseButtonDown(0)) return;
        SetSelectorWithMouse();
    }

    //when click skill button
    private void SetAbilityInfo(int id) {
        GridManager.Instance.ShowAndResetAllGrids();
        //find ability with id
        selectedSkillSet = BattleManager.Instance.CharaOrderList[0].BaseProp.activeSkillSets.Find(item => item.id == id);
        //set grid infos for using
        gridCellCharas = GridManager.Instance.GetGirdCharaInfos(selectedSkillSet);
        gridCells = GridManager.Instance.GetGrids(selectedSkillSet);
        
        //if(selectedSkillSet.MainActionTargetType == TargetType.SELF){
        //    //chosenAbility.SetExcutor(BattleManager.Instance.ActiveCharaList[0]);
        //    selector.gameObject.SetActive(false);
        //    //ShowSkillInfo(chosenAbility.Excutor,chosenAbility,gridCells);
        //}
    }

    private void ShowSkillInfo(CharacterManager target,SkillSetSO ability,GameObject[,] gridCells){
        GridManager.Instance.ShowAndResetAllGrids();
        targetList.Clear();
        //cacheTarget = null;
        //show skill range with info
        //ability.GetInflictedCharas(target,gridCells);
        if(ability.MainSkillRange.Length!=0){
            for(int i=0;i<ability.MainSkillRange.Length;i++){
                var itemPos = AntiCheatOperation.OperationVector2IntAdd(target.BaseProp.Coord, ability.MainSkillRange[i]);
                if(GridManager.Instance.IsGridCellLegal(itemPos)){
                    if(gridCellCharas.ContainsKey(itemPos)) {
                        if(gridCellCharas[itemPos].Status.IsDead()) continue;
                        targetList.Add(gridCellCharas[itemPos]);
                    }
                    GridManager.Instance.SetMarkGrid(gridCells[itemPos.x,itemPos.y]);
                }
            }
        }
        //show enenmy if it is
        if(target.BaseProp.charaType == CharaType.ENEMY){
            BattleManager.Instance.OnSelectEnemy?.Invoke(target.BaseProp.charaId);
        }
        //selectedSkillSet.SetMainTarget(target);
        selectedSkillSet.SetTargetList(targetList);
    }

    void SetSelectorWithMouse(){

        if (selectedSkillSet == null) { return; }
        RaycastWithChara();
        
        //if(Input.GetMouseButtonDown(0) && chosenAbility!=null){
        //    switch (chosenAbility.abilityRangeType)
        //    {
        //        case AbilityRangeType.GRID:
        //            RaycastWithGrid();
        //            break;
        //        case AbilityRangeType.CHARA:
        //            break;
        //    }
        //}
    }

    public void TriggerBattleStateChange(){
        //chosenAbility.SetExcutor(BattleManager.Instance.ActiveCharaList[0]);
        //chosenAbility.SetInflictedCharas(inflictedCharaList);

        selector.gameObject.SetActive(false);
        GridManager.Instance.HideAllGrids();
        //cacheTarget = null;
        CameraManager.Instance.SwitchToCommandVM(false);
        OnUserCommandEnd?.Invoke(selectedSkillSet);
    }

    void RaycastWithChara(){
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray,out RaycastHit raycastHit,150f,1 << LayerMask.NameToLayer(((TargetType)selectedSkillSet.MainActionTargetType).ToString()))){
            //if(cacheTarget!= null && raycastHit.collider.transform == cacheTarget) return;
            var charaStateMachine = raycastHit.collider.GetComponent<CharacterManager>();
            //if enemy died do nothing
            if(charaStateMachine.Status.IsDead()) return;
            if(!UIBattleManager.Instance.charaAction.toggleGroup.AnyTogglesOn()) return; 
            //cacheTarget = raycastHit.collider.transform;
            transform.position = mainCamera.WorldToScreenPoint(raycastHit.collider.transform.position);
            selector.gameObject.SetActive(true);
            ShowSkillInfo(charaStateMachine,selectedSkillSet,gridCells);
        }
    }

    //void RaycastWithGrid(){    
    //    //raycast with gird
    //    Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
    //    if(Physics.Raycast(ray,out RaycastHit raycastHit,150f,1 << LayerMask.NameToLayer(chosenAbility.abilityRangeType.ToString()))){
    //        //check if can move
    //        var clickGrid = raycastHit.collider.GetComponent<GridCell>();
    //        //if cal with grid then hide ok button
    //        selector.gameObject.SetActive(false);
    //        if(GridManager.Instance.CheckColor(clickGrid.GetComponent<SpriteRenderer>().color, BattleInfo.MarkGridColor)){
    //            //tell ability where to move
    //            chosenAbility.goalXY = clickGrid.GetPosition();
    //            //no OK button so need to trigger it with method
    //            TriggerBattleStateChange();
    //        }
    //    }
    //}

    public void HideSelector(){
        selector.gameObject.SetActive(false);
    }
}
