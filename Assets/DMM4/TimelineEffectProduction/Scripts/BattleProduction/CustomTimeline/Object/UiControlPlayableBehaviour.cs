using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class UiControlPlayableBehaviour : BasePlayableBehaviour
{
    [Header("再生ID")]
    public int PlayId;

    [Header("TimelineController Prefab")]
    public TimelineController Prefab;


    [Header("Cutin(prefab)")]
    public Cutin cutin;


    [Header("CutinData")]
    [SerializeField]
    public CutinData cutinData;
    [Serializable]
    public class CutinData
    {
        [Header("キャラ画像")]
        public Sprite CharaImage;
        [Header("キャラ画像位置")]
        public Vector2 CharaPos;
        [Header("背景が違ったりとかしたり　未定")]
        public Sprite Back;
        [Header("スキル名が出たり　未定")]
        public Sprite SkillName;
    }
    public enum UiType
    {
        Default,
        Cutin
    }


    public UiType uiType;

    private GameObject controlObj;
    public override void OnGraphStart(Playable playable)
    {
        Debug.Log("PlayID" + PlayId);
        Debug.Log("Prefab" + Prefab);
    }

    public void PlayObjects(Transform uiParaent)
    {
        switch (uiType)
        {
            case UiType.Default:
                break;
            case UiType.Cutin:
                var obj = GameObject.Instantiate<Cutin>(cutin, uiParaent);

                obj.chara.sprite = cutinData.CharaImage;
                obj.chara.transform.localPosition = cutinData.CharaPos;

                controlObj = obj.gameObject;
                break;
        }

    }
    public void EndObjects()
    {
        if (controlObj! != null)
        {
            GameObject.Destroy(controlObj);
        }
    }

}