public class MoveSkill : SkillSetSO
{
    //private Vector3 movePos;
    //private CharacterManager existedChara;
    //public override void Apply()
    //{
    //    Before();
    //    Doing();
    //}

    //public override void Before()
    //{
    //    existedChara = null;
    //}

    //public override void Doing()
    //{
    //    //move
    //    movePos = GridManager.Instance.GetGrids(Excutor)[moveCoord.x,moveCoord.y].transform.position;
    //    var tmpCharaDic = GridManager.Instance.GetGirdCharaInfos(Excutor);
    //    //if already a chara stands on the goal
    //    if(tmpCharaDic.TryGetValue(moveCoord,out existedChara)){
    //        existedChara.transform.DOMove(Excutor.transform.position + Vector3.back,1f);
    //    }
    //    Excutor.transform.DOMove(movePos + Vector3.back,1f).OnComplete(()=>After());
        
    //}

    //public override void After()
    //{
    //    //update pos and inf dic
    //    UpdateHeroGridInfo();

    //    //update self prop pos
    //    if (existedChara != null)
    //    {
    //        existedChara.CharaProp.Coord = Excutor.CharaProp.Coord;
    //        existedChara.UpdateStartPos();
    //    }
            
    //    Excutor.CharaProp.Coord = moveCoord;
    //    Excutor.UpdateStartPos();
    //    base.After();
    //}

    //private void UpdateHeroGridInfo(){
    //     var tmpCharaDic = GridManager.Instance.GetGirdCharaInfos(Excutor);
    //    if(existedChara!=null){
    //        tmpCharaDic[moveCoord] = Excutor;
    //        tmpCharaDic[Excutor.CharaProp.Coord] = existedChara;
    //    }
    //    else{
    //        tmpCharaDic.Remove(Excutor.CharaProp.Coord);
    //        tmpCharaDic.Add(moveCoord,Excutor);
    //    }
    //}
}
