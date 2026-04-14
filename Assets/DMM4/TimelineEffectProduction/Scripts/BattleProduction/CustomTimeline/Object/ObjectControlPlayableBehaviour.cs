using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using static TimelineManager;

/// <summary> クリップの振る舞い </summary>
[Serializable]
public class ObjectControlPlayableBehaviour : BasePlayableBehaviour
{


    //[Header("TimelineController Prefab")]
    //public TimelineController Prefab;

    [Header("生成オブジェクト")]
    public GameObject gameObject;

    [Header("対象数")]
    public TargetType targetType;

    //[Serializable]
    //public enum TargetType
    //{
    //    One,
    //    All
    //}
    [Header("対象Index")]
    public int TargetIndex;

 
    [Header("生成タイプ")]
    public GenerateType generateType;


    /// <summary>
    /// 生成時は生成先の親
    /// 移動時は移動する対象
    /// </summary>
    [Header("親オブジェクト対象")]
    [SerializeField]
    public ObjectPosition objectPosition;


    private List<GameObject> targetObjs;
    private GameObject baseObj;

    private List<Vector3> targetObjsResetPos;
    private Vector3 baseObjResetPos;

    private List<GameObject> InstantiatedObjs = new List<GameObject>();
    private List<GameObject> controlObjs = new List<GameObject>();
    private List<Vector3> InstantiatedObjsDefPos = new List<Vector3>();
    private List<Vector3> controlObjsDefPos = new List<Vector3>();
    private List<Vector3> InstantiatedObjsDefRot = new List<Vector3>();
    private List<Vector3> controlObjsDefRot = new List<Vector3>();

    private List<Vector3> controlObjsDefSize = new List<Vector3>();


    private List<int> InstantiatedObjsIndex = new List<int>();
    private List<int> controlObjsIndex = new List<int>();
    [SerializeField]
    public ControlParamater controlParamater = new ControlParamater();
    [SerializeField]
    public ControlType controlType;


    //[SerializeField]
    public List<GameObject> gridObjects;





    /// <summary>
    /// 移動系
    /// </summary>
    [Header("移動")]
    [SerializeField]
    public Vector3 move;

    /// <summary>
    /// 移動系
    /// </summary>
    [Header("回転")]
    [SerializeField]
    public Vector3 rotate;


    /// <summary>
    /// 移動系
    /// </summary>
    [Header("サイズX")]
    [Range(-1f,1f)]
    [SerializeField]
    public float sizeX = 1f;
    [Header("サイズY")]
    [Range(-1f, 1f)]
    [SerializeField]
    public float sizeY = 1f;

    [Serializable]
    public class ControlParamater
    {

        //開始位置補正
        [Header("開始位置補正")]
        [SerializeField]
        public Vector3 Position;
        [Header("開始回転補正")]
        [SerializeField]
        public Vector3 Rotation;

        [Header("終了位置補正")]
        [SerializeField]
        public Vector3 MovedPosition;
        [Header("終了回転補正")]
        [SerializeField]
        public Vector3 MovedRotation;

        [Header("MoveToDefaultPosition")]
        [SerializeField]
        public bool DefaultPositionFlag = false;


        [Header("GridFlag")]
        [SerializeField]
        public bool GridFlag = false;
        [Header("FixFlag")]
        [SerializeField]
        public bool FixFlag = false;
        [Header("GridPosition")]
        [SerializeField]
        public GridData GridPosition;
        private List<GameObject> targetGrids;
        public List<GameObject> TargetGrid { get { return targetGrids; } }
        public void SetGridObject(List<GameObject> targets)
        {
            targetGrids = targets;
        }



        public Vector3 GetPositionReverse(bool reverse)
        {
            return new Vector3(reverse ? -Position.x : Position.x, Position.y, Position.z);
        }
        public Vector3 GetMovedPositionReverse(bool reverse)
        {
            return new Vector3(reverse ? -MovedPosition.x : MovedPosition.x, MovedPosition.y, MovedPosition.z);
        }
        //たぶん回転も合わせて逆にしないとだけど一旦無視
    }



    [NonSerialized]
    public PlayableDirector director;


    private int roopIndex = 0;


    //trueで敵側
    public bool isEnemy = false;
    //[Serializable]
    //public enum ControlType
    //{
    //    Generate,
    //    Move
    //}
    //public enum ObjectPosition
    //{
    //    Mine,
    //    Target,
    //    Grid,//マス指定　大体中心に行かせたい用
    //    Other,//他の物を指定できる想定 未定
    //    Free

    //}
    //public enum GenerateType
    //{
    //    Solo,
    //    Multi,

    //}
    public override void OnGraphStart(Playable playable)
    {
    }

    public void PlayObjects()
    {
        int count = 1;

        controlObjs = new List<GameObject>();
        InstantiatedObjs = new List<GameObject>();
        controlObjsIndex = new List<int>();
        InstantiatedObjsIndex = new List<int>();


        InstantiatedObjsDefPos = new List<Vector3>();
        controlObjsDefPos = new List<Vector3>();
        InstantiatedObjsDefRot = new List<Vector3>();
        controlObjsDefRot = new List<Vector3>();

        controlObjsDefSize = new List<Vector3>();


        if (generateType == ObjectControlPlayableBehaviour.GenerateType.Solo)
        {
            count = 1;
        }
        else
        {


            switch (objectPosition)
            {
                case ObjectPosition.Mine:
                    //未定
                    count = 1;
                    break;
                case ObjectPosition.Target:
                    count = targetObjs.Count;
                    break;
                case ObjectPosition.MineToTarget:
                    count = 1;
                    break;
                case ObjectPosition.Grid:
                    count = gridObjects.Count;
                    break;
                case ObjectPosition.Other:
                    break;
                case ObjectPosition.Free:
                    break;
            }
        }

        switch (controlType)
        {
            case ControlType.Generate:


                //List<TimelineController> timelineControllers = new List<TimelineController>();
                for (int i = 0; i < count; i++)
                {

                    GameObject Parent = null;

                    int targetIndex = generateType == GenerateType.Solo ? TargetIndex+roopIndex : i;
                    switch (objectPosition)
                    {
                        case ObjectPosition.Mine:
                            Parent = baseObj;
                            break;
                        case ObjectPosition.Target:
                            if (targetIndex >= targetObjs.Count)
                                continue;

                            Parent = targetObjs[targetIndex];
                            break;
                        case ObjectPosition.MineToTarget:
                            Parent = baseObj;
                            break;
                        case ObjectPosition.Grid:
                            if (targetIndex >= gridObjects.Count)
                                continue;
                            Parent = gridObjects[targetIndex];

                            //Parent = gridDatas[targetIndex];
                            break;
                        case ObjectPosition.Other:
                            break;
                        case ObjectPosition.Free:
                            break;
                    }
                    if (gameObject != null)
                    {
                        var obj = GameObject.Instantiate(gameObject, baseObj.transform.parent /*Parent.transform*/);

                        InstantiatedObjs.Add(obj);
                        InstantiatedObjsIndex.Add(targetIndex);
                        //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

                        //var exposeName = objectControlClip.sourceGameObject.exposedName;
                        //ParentPlayableDirector.SetReferenceValue(exposeName, gameObject);
                    }
                    //else if (Prefab != null)
                    //{


                    //    var targetController = GameObject.Instantiate(Prefab, Parent.transform);

                    //    InstantiatedObjs.Add(targetController.gameObject);

                    //    //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

                    //    //var exposeName = objectControlClip.sourceGameObject.exposedName;
                    //    //ParentPlayableDirector.SetReferenceValue(exposeName, targetController);
                    //}


                }
                break;
            case ControlType.Move:

                for (int i = 0; i < count; i++)
                {
                    int targetIndex = generateType == GenerateType.Solo ? TargetIndex : i;
                    switch (objectPosition)
                    {
                        case ObjectPosition.Mine:
                            controlObjs.Add(baseObj);
                            break;
                        case ObjectPosition.Target:
                            if (targetIndex >= targetObjs.Count)
                                continue;

                            controlObjs.Add(targetObjs[targetIndex]);
                            break;
                        case ObjectPosition.MineToTarget:
                            controlObjs.Add(baseObj);
                            break;
                        case ObjectPosition.Grid:
                            if (targetIndex >= gridObjects.Count)
                                continue;


                            //Parent = gridDatas[targetIndex];
                            break;
                        case ObjectPosition.Other:
                            break;
                        case ObjectPosition.Free:
                            break;
                    }
                }
                break;


        }

        controlObjs.ForEach(_ =>
        {
            controlObjsDefPos.Add(_.transform.localPosition);
            controlObjsDefRot.Add(_.transform.localEulerAngles);
            controlObjsDefSize.Add(_.transform.localScale);
        });
        InstantiatedObjs.ForEach(_ =>
        {
            //InstantiatedObjsDefPos.Add(_.transform.localPosition);
            //InstantiatedObjsDefRot.Add(_.transform.localEulerAngles);
            controlObjsDefPos.Add(_.transform.localPosition);
            controlObjsDefRot.Add(_.transform.localEulerAngles);
            controlObjsDefSize.Add(_.transform.localScale);
        });
    }


    public void ProcessFrameObjects(float progress)
    {


          controlObjs.Select((value, index) => new { index, value })
        .ToList().ForEach(_ =>
        {
            Move(_.index, _.value, progress);
        });
        InstantiatedObjs.Select((value, index) => new { index, value })
       .ToList().ForEach(_ =>
       {
            Move(_.index, _.value, progress);
           //_.value.transform.localPosition = setPos + InstantiatedObjsDefPos[_.index];
           //_.value.transform.localEulerAngles = setRot + InstantiatedObjsDefRot[_.index];
       });
    }


    private void Move(int index, GameObject value, float progress)
    {
        Vector3 setPos = controlParamater.GetPositionReverse(isEnemy) + move;//Vector3.Lerp(controlParamater.Position, move/*controlParamater.MovedPosition*/, progress);
        Vector3 setRot = controlParamater.Rotation + rotate;//Vector3.Lerp(controlParamater.Rotation, rotate/*controlParamater.MovedRotation*/, progress);

        //複数化するかは不明……
        if (controlParamater.GridFlag && controlParamater.TargetGrid.Count > 0)
        {

            //グリッドの位置を対象のオブジェクトのローカル位置に変換

            var p = Vector3.zero;
            if (value.transform.parent != null)
            {
                p = value.transform.parent.InverseTransformVector(controlParamater.TargetGrid[0].transform.position);
            }
            else
            {
                p = controlParamater.TargetGrid[0].transform.position;
            }
            var startpos = controlParamater.FixFlag ? p : controlObjsDefPos[index];
            setPos = Vector3.Lerp(startpos + controlParamater.GetPositionReverse(isEnemy), p + controlParamater.GetMovedPositionReverse(isEnemy), progress);

            value.transform.position = setPos;
            value.transform.localEulerAngles = setRot/* + controlObjsDefRot[index]*/;

        }
        else
        {
            if (controlParamater.DefaultPositionFlag)
            {
                Vector3 toPos = controlParamater.GetPositionReverse(isEnemy) + controlObjsDefPos[index];
                Vector3 target = Vector3.zero;
                if (objectPosition == ObjectPosition.Mine)
                {
                    target = baseObjResetPos;
                }
                else if (objectPosition == ObjectPosition.Target)
                {
                    target = targetObjsResetPos[index];
                }
                else if (objectPosition == ObjectPosition.MineToTarget)
                {
                    //戻るとき用だから使わない
                    target = baseObjResetPos;
                    toPos += targetObjsResetPos[index];
                }
                setPos = Vector3.Lerp(toPos, target, progress);
            }
            else
            {
                Vector3 toPos = controlParamater.GetMovedPositionReverse(isEnemy);
                Vector3 target = Vector3.zero;
                if (objectPosition == ObjectPosition.Mine)
                {
                    target = controlObjsDefPos[index] + controlParamater.GetPositionReverse(isEnemy);
                    target = baseObjResetPos;
                }
                else if (objectPosition == ObjectPosition.Target)
                {
                    //現在位置に変更
                    target = targetObjs[InstantiatedObjsIndex[index]/*TargetIndex*/].transform.localPosition;
                    toPos += targetObjs[InstantiatedObjsIndex[index]/*TargetIndex*/].transform.localPosition; //ループ対応する？
                    setPos = Vector3.Lerp(target, toPos, progress);
                }
                else if (objectPosition == ObjectPosition.MineToTarget)
                {
                    target = controlObjsDefPos[index] + controlParamater.GetPositionReverse(isEnemy);
                    //現在位置に変更するかどうか
                    toPos += targetObjsResetPos[InstantiatedObjsIndex[index]/*TargetIndex*/]; //ループ対応する？
                    setPos = Vector3.Lerp(target, toPos, progress);
                }
            }
            value.transform.localPosition = setPos/* + controlObjsDefPos[index]*/;
            value.transform.localEulerAngles = setRot + controlObjsDefRot[index];
        }
        value.transform.localPosition += move;
        value.transform.localEulerAngles += rotate;
        value.transform.localScale = new Vector3(controlObjsDefSize[index].x * sizeX, controlObjsDefSize[index].y * sizeY, controlObjsDefSize[index].z);

    }



    public void SetObjs(GameObject _baseObj, List<GameObject> _targetObjs)
    {
        baseObj = _baseObj;
        targetObjs = _targetObjs;

        baseObjResetPos = baseObj.transform.localPosition;
        targetObjsResetPos = new List<Vector3>();
        foreach(var obj in _targetObjs)
        { 
            targetObjsResetPos.Add(obj.transform.localPosition);            
        }

    }

    public void DeleteObjs()
    {
#if UNITY_EDITOR
        //プレイ中でなければ処理を行わない
        if (!EditorApplication.isPlaying)
        {
            return;
        }
#endif
        foreach (var obj in InstantiatedObjs)
        {
            GameObject.Destroy(obj);
        }
        InstantiatedObjs.Clear();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        DeleteObjs();
        base.OnPlayableDestroy(playable);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        //if (waitTimeline.trigger == true)
        //{
        //    waitTimeline.trigger = false;
        //    return;
        //}
#if UNITY_EDITOR
        //プレイ中でなければ処理を行わない
        if (!EditorApplication.isPlaying)
        {
            return;
        }
#endif
        //何故か最初のフレームに呼ばれる（info.FrameIDは０ではない） <-まじこれ
        if (playable.GetTime() != 0)
        {

            //ループ判定
            if (targetType == TargetType.All)
            {
                roopIndex++;

                if (roopIndex >= targetObjs.Count)
                {
                    roopIndex = 0;
                }
            }
        }
    }



}

//値制限用　需要次第で別スクリプトに移動

/// <summary>
/// Vector2/3を(min.max)に制限する <-<summary>を入れるとマウスオーバーで説明が出ます
/// </summary>
public class ClampVectorAttribute : PropertyAttribute
{
    public float min;
    public float max;
    public ClampVectorAttribute(float min, float max)
    {
        this.min = min;
        this.max = max;
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(ClampVectorAttribute))]
public class ClampVectorDrawer : PropertyDrawer
{
    // Necessary since some properties tend to collapse smaller than their content
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, label, true);
    }

    // Draw a disabled property field
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        ClampVectorAttribute attr = (ClampVectorAttribute)attribute;
        switch (property.type)
        {
            case "Vector2":
                property.vector2Value = new Vector2(
                    Mathf.Clamp(property.vector2Value.x, attr.min, attr.max),
                    Mathf.Clamp(property.vector2Value.y, attr.min, attr.max)
                );
                break;
            case "Vector3":
                property.vector3Value = new Vector3(
                    Mathf.Clamp(property.vector3Value.x, attr.min, attr.max),
                    Mathf.Clamp(property.vector3Value.y, attr.min, attr.max),
                    Mathf.Clamp(property.vector3Value.z, attr.min, attr.max)
                );
                break;
        }
        EditorGUI.PropertyField(position, property, label, true);
    }
}
#endif