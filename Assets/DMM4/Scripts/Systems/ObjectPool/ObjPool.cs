using System.Collections.Generic;
using UnityEngine;
using System;

public class ObjPool : MonoBehaviour
{
    [Serializable]
    public class Pool{
        public string tag;
        public GameObject prefab;
        public int size;
        public Pool(string _tag,GameObject _prefab, int _size){
            tag = _tag;
            prefab = _prefab;
            size = _size;
        }
    }
    public List<Pool> pools;
    protected string prefabs_path;
    protected Dictionary<string,Queue<GameObject>> poolDic;
    
    protected virtual void InitializePool(){
        //initilize dic
        poolDic = new Dictionary<string, Queue<GameObject>>();
        if(pools==null) pools = new List<Pool>();

        //read all prefabs
        var objResources = Resources.LoadAll<GameObject>(prefabs_path);
        //format pools within _objpool
        if(objResources != null && objResources.Length>0){
            for (int i = 0; i < objResources.Length; i++)
            {
                if(pools.Exists(x=>x.tag == objResources[i].name)) continue;
                var newPool = new Pool(objResources[i].name,objResources[i],1);
                pools.Add(newPool);
            }
        }
        //create queues and fill pool dic
        if(pools != null && pools.Count>0){
            foreach(Pool pool in pools){
                Queue<GameObject> objPool = new Queue<GameObject>();
                for (int i = 0; i < pool.size; i++)
                {
                    InitializeObj(pool.prefab,objPool);
                }
                poolDic.Add(pool.tag,objPool);
            }
        }
    }
    
    protected virtual void InitializeObj(GameObject uiObj,Queue<GameObject> _queue){
        var tmp = Instantiate(uiObj);
        tmp.name =uiObj.name;
        tmp.SetActive(false);
        tmp.transform.SetParent(transform);
        _queue.Enqueue(tmp);
    }

    /// <summary>
    /// poolからprefab取ります、足りない場合生成して渡す
    /// </summary>
    /// <param name="tag">取りたいUIprfab名前</param>
    /// <param name="rootTrans">このprefabの移動先</param>
    /// <param name="activeStatus">取って時点で表示か</param>
    /// <returns></returns>
    public virtual GameObject SpawnFromPool(string tag,Transform rootTrans = null,bool activeStatus = true){
        if(!poolDic.ContainsKey(tag)) return null;
        if(poolDic[tag].Count<=0) InitializeObj(pools.Find(x => x.tag == tag).prefab,poolDic[tag]);
        GameObject objToSpawn = poolDic[tag].Dequeue();
        if(rootTrans!=null) objToSpawn.transform.SetParent(rootTrans.transform);
        objToSpawn.SetActive(activeStatus);
        return objToSpawn;
    }

    /// <summary>
    /// prefab回収します
    /// </summary>
    /// <param name="obj"></param>
    public virtual void RecycleToPool(GameObject obj){
        if(!poolDic.ContainsKey(obj.name)) return;
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        poolDic[obj.name].Enqueue(obj);
    }
    public virtual bool TryRecycleToPool(GameObject obj)
    {
        return poolDic.ContainsKey(obj.name);
    }
}
