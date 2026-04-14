using System.Collections.Generic;
using UnityEngine;

public class EffectObjPool : ObjPool
{
    public static EffectObjPool Instance { get; private set; }
    [SerializeField]
    private List<string> preloadEffect;
    private void Awake() 
    { 
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;
    }

    public void InitializePool(List<CharacterManager> allCharaList){
        prefabs_path = "EffectPrefab/";
        preloadEffect = new List<string>();
        // var _objPool = Resources.LoadAll<GameObject>(prefabs_path);
        // if(_objPool!=null && _objPool.Length>0)
        //     objPool = new List<GameObject>(_objPool);

        //find all effect may use from all characters
        for (int charaCount = 0; charaCount < allCharaList.Count; charaCount++)
        {
            for (int abilityCount = 0; abilityCount < allCharaList[charaCount].BaseProp.activeSkillSets.Count ; abilityCount++)
            {
                //if(allCharaList[charaCount].CharaProp.abilities[abilityCount].excutorEffect!=null)
                //    Preload(allCharaList[charaCount].CharaProp.abilities[abilityCount].excutorEffect);
                //if(allCharaList[charaCount].CharaProp.abilities[abilityCount].inflictedCharaEffect!=null)
                //    Preload(allCharaList[charaCount].CharaProp.abilities[abilityCount].inflictedCharaEffect);
            }
        }
    }

    public void LoadEffect(Transform rootTrans,GameObject effectObj){
        var tmp = transform.Find(effectObj.name);
        if(tmp.gameObject.activeSelf) tmp.gameObject.SetActive(false);
        tmp.transform.position = rootTrans.transform.position;
        tmp.gameObject.SetActive(true);
    }

    private void Preload(GameObject checkObj){
        if(!preloadEffect.Exists(x=> x==checkObj.name)){
            var tmp = Instantiate(checkObj);
            tmp.name = checkObj.name;
            tmp.SetActive(false);
            tmp.transform.parent = transform;
            preloadEffect.Add(checkObj.name);
        }
    }
}
