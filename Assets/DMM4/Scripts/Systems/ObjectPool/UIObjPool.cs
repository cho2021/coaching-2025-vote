using System.Collections.Generic;
using UnityEngine;

public class UIObjPool : ObjPool
{
    public static UIObjPool Instance { get; private set; }

    private void Awake() {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;
        
        DontDestroyOnLoad(this.gameObject);
        InitializePool();
    }

    protected override void InitializePool()
    {
        prefabs_path = "UIPrefabs/";
        base.InitializePool();
    }

    public override GameObject SpawnFromPool(string tag, Transform rootTrans = null, bool activeStatus = true)
    {
        GameObject objToSpawn =  base.SpawnFromPool(tag, rootTrans, activeStatus);
        //位置やサイズ初期化
        Transform trans = objToSpawn.transform;
        RectTransform rect = (RectTransform)objToSpawn.transform;
        trans.localPosition = Vector3.zero;
        trans.localScale = Vector3.one;
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.offsetMin = new Vector2(0, 0);
        rect.offsetMax = new Vector2(0, 0);
        return objToSpawn;
    }
}
