using System.Collections.Generic;
using UnityEngine;

public class BuffManager: MonoBehaviour
{
    CharacterManager _chara;
    [SerializeField]
    private List<BaseBuffSO> _buffs = new List<BaseBuffSO>();

    void Awake(){
        _chara = GetComponent<CharacterManager>();
    }

    public void TurnCountBuff(){
        if(_buffs!=null && _buffs.Count>0){
            foreach (var buff in _buffs)
            {
                if (buff.isFinished) continue;
                buff.Tick();
            }
        }
    }

    public void InitBuff(BaseBuffSO buff){
        if (_buffs.Exists(x => x.buffId == buff.buffId))
        {
            _buffs.Find(x => x.buffId == buff.buffId).Activate(_chara);
            //_buffs[buff.buffId].Activate(_chara);
        }
        else
        {
            _buffs.Add(buff);
            buff.Activate(_chara);
        }
    }

    public BaseBuffSO LocateBuff(int _buffId){
        if(_buffs!=null && _buffs.Count>0){
            return _buffs.Find(x=>x.buffId == _buffId);
        }
        return null;
    }

    public BaseBuffSO LocateBuff(BattleInfo.BuffType _buffType){
        if(_buffs!=null && _buffs.Count>0){
            return _buffs.Find(x=>x.buffType == _buffType);
        }
        return null;
    }
}
