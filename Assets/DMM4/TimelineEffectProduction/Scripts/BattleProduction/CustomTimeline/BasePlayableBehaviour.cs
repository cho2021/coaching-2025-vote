using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using static TimelineManager;











/// <summary>
/// 基本、ベースクラスは共通で使えるenum、クラスを用意しておいて、
/// 派生クラスで利用するだけ
/// </summary>





/// <summary> クリップの振る舞い </summary>
[Serializable]
public class BasePlayableBehaviour : PlayableBehaviour
{


    //[Header("TimelineController Prefab")]
    //public TimelineController Prefab;

    //[Header("生成オブジェクト")]
    //public GameObject gameObject;




    //[Header("対象数")]
    //public TargetType targetType;


    //これは複数で使える
    [Serializable]
    public enum TargetType
    {
        One,
        All
    }
    //[Header("対象Index")]
    //public int TargetIndex;

 
    //[Header("生成タイプ")]
    //public GenerateType generateType;


    /// <summary>
    /// 生成時は生成先の親
    /// 移動時は移動する対象
    /// </summary>
    //[Header("親オブジェクト対象")]
    //[SerializeField]
    //public ObjectPosition objectPosition;


    //private List<GameObject> targetObjs;
    //private GameObject baseObj;

    //private List<Vector3> targetObjsResetPos;
    //private Vector3 baseObjResetPos;

    //private List<GameObject> InstantiatedObjs = new List<GameObject>();
    //private List<GameObject> controlObjs = new List<GameObject>();
    //private List<Vector3> InstantiatedObjsDefPos = new List<Vector3>();
    //private List<Vector3> controlObjsDefPos = new List<Vector3>();
    //private List<Vector3> InstantiatedObjsDefRot = new List<Vector3>();
    //private List<Vector3> controlObjsDefRot = new List<Vector3>();
    //[SerializeField]
    //public ControlParamater controlParamater = new ControlParamater();
    //[SerializeField]
    //public ControlType controlType;


    //[SerializeField]
    //public List<GridData> gridDatas;
   
    //[Serializable]
    //public class ControlParamater
    //{
    //    [Header("Position")]
    //    [SerializeField]
    //    public Vector3 Position;
    //    [Header("Rotation")]
    //    [SerializeField]
    //    public Vector3 Rotation;

    //    [Header("MovedPosition")]
    //    [SerializeField]
    //    public Vector3 MovedPosition;
    //    [Header("MovedRotation")]
    //    [SerializeField]
    //    public Vector3 MovedRotation;

    //    [Header("MoveToDefaultPosition")]
    //    [SerializeField]
    //    public bool DefaultPositionFlag = false;

    //    [Header("GridFlag")]
    //    [SerializeField]
    //    public bool GridFlag = false;
    //    [Header("GridPosition")]
    //    [SerializeField]
    //    public GridData GridPosition;
    //    private GameObject targetGrid;
    //    public GameObject TargetGrid { get { return targetGrid; } }
    //    public void SetGridObject(GameObject target)
    //    {
    //        targetGrid = target;
    //    }
    //}



    //[NonSerialized]
    //public PlayableDirector director;


    //private int roopIndex = 0;
    [Serializable]
    public enum ControlType
    {
        Generate,
        Move
    }
    public enum ObjectPosition
    {
        Mine,
        Target,
        MineToTarget,
        Grid,//マス指定　大体中心に行かせたい用
        Other,//他の物を指定できる想定 未定
        Free

    }
    public enum GenerateType
    {
        Solo,
        Multi,

    }

    public enum ObjenctTargetType
    {
        Mine,
        Target,
        Other,
        Free

    }
    public override void OnGraphStart(Playable playable)
    {
    }

//    public void PlayObjects()
//    {
//        int count = 1;

//        controlObjs = new List<GameObject>();
//        InstantiatedObjs = new List<GameObject>();


//        InstantiatedObjsDefPos = new List<Vector3>();
//        controlObjsDefPos = new List<Vector3>();
//        InstantiatedObjsDefRot = new List<Vector3>();
//        controlObjsDefRot = new List<Vector3>();

        


//        if (generateType == BasePlayableBehaviour.GenerateType.Solo)
//        {
//            count = 1;
//        }
//        else
//        {


//            switch (objectPosition)
//            {
//                case BasePlayableBehaviour.ObjectPosition.Mine:
//                    //未定
//                    count = 1;
//                    break;
//                case BasePlayableBehaviour.ObjectPosition.Target:
//                    count = targetObjs.Count;
//                    break;
//                case BasePlayableBehaviour.ObjectPosition.Grid:
//                    count = gridDatas.Count;
//                    break;
//                case BasePlayableBehaviour.ObjectPosition.Other:
//                    break;
//                case BasePlayableBehaviour.ObjectPosition.Free:
//                    break;
//            }
//        }

//        switch (controlType)
//        {
//            case ControlType.Generate:


//                List<TimelineController> timelineControllers = new List<TimelineController>();
//                for (int i = 0; i < count; i++)
//                {

//                    GameObject Parent = null;

//                    int targetIndex = generateType == GenerateType.Solo ? TargetIndex+roopIndex : i;
//                    switch (objectPosition)
//                    {
//                        case ObjectPosition.Mine:
//                            Parent = baseObj;
//                            break;
//                        case ObjectPosition.Target:
//                            if (targetIndex >= targetObjs.Count)
//                                continue;

//                            Parent = targetObjs[targetIndex];
//                            break;
//                        case ObjectPosition.Grid:
//                            if (targetIndex >= gridDatas.Count)
//                                continue;


//                            //Parent = gridDatas[targetIndex];
//                            break;
//                        case ObjectPosition.Other:
//                            break;
//                        case ObjectPosition.Free:
//                            break;
//                    }
//                    if (gameObject != null)
//                    {
//                        var obj = GameObject.Instantiate(gameObject, Parent.transform);

//                        InstantiatedObjs.Add(obj);
//                        //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

//                        //var exposeName = objectControlClip.sourceGameObject.exposedName;
//                        //ParentPlayableDirector.SetReferenceValue(exposeName, gameObject);
//                    }
//                    //else if (Prefab != null)
//                    //{


//                    //    var targetController = GameObject.Instantiate(Prefab, Parent.transform);

//                    //    InstantiatedObjs.Add(targetController.gameObject);

//                    //    //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

//                    //    //var exposeName = objectControlClip.sourceGameObject.exposedName;
//                    //    //ParentPlayableDirector.SetReferenceValue(exposeName, targetController);
//                    //}
//                }
//                break;
//            case ControlType.Move:

//                for (int i = 0; i < count; i++)
//                {
//                    int targetIndex = generateType == GenerateType.Solo ? TargetIndex : i;
//                    switch (objectPosition)
//                    {
//                        case ObjectPosition.Mine:
//                            controlObjs.Add(baseObj);
//                            break;
//                        case ObjectPosition.Target:
//                            if (targetIndex >= targetObjs.Count)
//                                continue;

//                            controlObjs.Add(targetObjs[targetIndex]);
//                            break;
//                        case ObjectPosition.Grid:
//                            if (targetIndex >= gridDatas.Count)
//                                continue;


//                            //Parent = gridDatas[targetIndex];
//                            break;
//                        case ObjectPosition.Other:
//                            break;
//                        case ObjectPosition.Free:
//                            break;
//                    }
//                }
//                break;


//        }

//        controlObjs.ForEach(_ =>
//        {
//            controlObjsDefPos.Add(_.transform.localPosition);
//            controlObjsDefRot.Add(_.transform.localEulerAngles);
//        });
//        InstantiatedObjs.ForEach(_ =>
//        {
//            InstantiatedObjsDefPos.Add(_.transform.localPosition);
//            InstantiatedObjsDefRot.Add(_.transform.localEulerAngles);
//        });
//    }


//    public void ProcessFrameObjects(float progress)
//    {

       
//        Vector3 setPos = Vector3.Lerp(controlParamater.Position, controlParamater.MovedPosition, progress);
//        Vector3 setRot = Vector3.Lerp(controlParamater.Rotation, controlParamater.MovedRotation, progress);
//        controlObjs.Select((value, index) => new { index, value })
//        .ToList().ForEach(_ =>
//        {
//            if (controlParamater.GridFlag)
//            {

//                //グリッドの位置を対象のオブジェクトのローカル位置に変換

//                var p = Vector3.zero;
//                if (_.value.transform.parent != null)
//                {
//                    p = _.value.transform.parent.InverseTransformVector(controlParamater.TargetGrid.transform.position);
//                }
//                else
//                {
//                    p = controlParamater.TargetGrid.transform.position;
//                }
//                setPos = Vector3.Lerp(controlObjsDefPos[_.index]+controlParamater.Position, p, progress);

//                _.value.transform.position = setPos;
//                _.value.transform.localEulerAngles = setRot + controlObjsDefRot[_.index];

//            }
//            else
//            {
//                if (controlParamater.DefaultPositionFlag)
//                {
//                    Vector3 target = Vector3.zero ;
//                    if(objectPosition == ObjectPosition.Mine)
//                    {
//                        target = baseObjResetPos;
//                    }
//                    else if(objectPosition == ObjectPosition.Target)
//                    {
//                        target = targetObjsResetPos[_.index];
//                    }
//                    setPos = Vector3.Lerp(controlParamater.Position, target, progress);
//                }
//                _.value.transform.localPosition = setPos + controlObjsDefPos[_.index];
//                _.value.transform.localEulerAngles = setRot + controlObjsDefRot[_.index];
//            }
           
//        });
//        InstantiatedObjs.Select((value, index) => new { index, value })
//       .ToList().ForEach(_ =>
//       {
//           _.value.transform.localPosition = setPos + InstantiatedObjsDefPos[_.index];
//           _.value.transform.localEulerAngles = setRot + InstantiatedObjsDefRot[_.index];
//       });
//    }
//    public void SetObjs(GameObject _baseObj, List<GameObject> _targetObjs)
//    {
//        baseObj = _baseObj;
//        targetObjs = _targetObjs;

//        baseObjResetPos = baseObj.transform.localPosition;
//        targetObjsResetPos = new List<Vector3>();
//        foreach(var obj in _targetObjs)
//        { 
//            targetObjsResetPos.Add(obj.transform.localPosition);            
//        }

//    }

//    public void DeleteObjs()
//    {
//#if UNITY_EDITOR
//        //プレイ中でなければ処理を行わない
//        if (!EditorApplication.isPlaying)
//        {
//            return;
//        }
//#endif
//        foreach (var obj in InstantiatedObjs)
//            GameObject.Destroy(obj);
//    }

//    public override void OnPlayableDestroy(Playable playable)
//    {
//        DeleteObjs();
//        base.OnPlayableDestroy(playable);
//    }

//    public override void OnBehaviourPause(Playable playable, FrameData info)
//    {
//        //if (waitTimeline.trigger == true)
//        //{
//        //    waitTimeline.trigger = false;
//        //    return;
//        //}
//#if UNITY_EDITOR
//        //プレイ中でなければ処理を行わない
//        if (!EditorApplication.isPlaying)
//        {
//            return;
//        }
//#endif
//        //何故か最初のフレームに呼ばれる（info.FrameIDは０ではない） <-まじこれ
//        if (playable.GetTime() != 0)
//        {

//            //ループ判定
//            if (targetType == TargetType.All)
//            {
//                roopIndex++;

//                if (roopIndex >= targetObjs.Count)
//                {
//                    roopIndex = 0;
//                }
//            }
//        }
//    }
}