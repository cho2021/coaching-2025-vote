using Cinemachine;
using Spine.Unity;
using Spine.Unity.Playables;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.AddressableAssets;

//各種挙動をタイムラインで行うためのマネージャークラス
public class TimelineManager : MonoBehaviour
{

    //static の変数に置き換えする
    public float GlobalTime = 1f;


    //一旦ダメージ表示を持っておく　デモ用
    public DamageUI damageUI;


    //スタンドアロン化のためアセットの管理システムを作成する



    //カットインなどのキャンバスで表示する系の表示元（場合によっては複数設定できるようにするかも）
    public Canvas uiCanvas;


    //もしかしたら親元で管理とかするかも　けすかも
    public PlayableDirector parentPlayableDirector;


    public Dictionary<string, PlayableAsset> loadedPlayableAssetDic = new Dictionary<string, PlayableAsset>();


    public Dictionary<string, List<PlayableAsset>> loadedPlayableAssetDicList = new Dictionary<string, List<PlayableAsset>>();


    [NonSerialized]
    public TimelineAllocation timelineAllocation;


  


    //カメラ操作に使うやつ
    public Cinemachine.CinemachineBrain cinemachineBrain;
    //public Cinemachine.CinemachineVirtualCamera virtualCamera;
    public Transform cameraParent;


    private Action StoppedCallBack = null;



    private bool Playing;



    /// <summary>
    /// マス位置を利用するための位置情報リスト 仮
    /// 設定をバトル系から持ってくるかなどは未定
    /// </summary>
    public List<GameObject> hGlids = new List<GameObject>();
    public List<GameObject> eGlids = new List<GameObject>();
    public GameObject centerGlid;

    [Serializable]
    public class GridData
    {
        [SerializeField]
        public int x;
        [SerializeField]
        public int y;
        [SerializeField]
        public Target target;
        [Serializable]
        public enum Target
        {
            Center,//中心
            Mine,//自陣
            Enemy,//敵

        }


        
    }
    /// <summary>
    /// リソースについて
    /// リソース名　-> 「"キャラのIDとか指定されているユニークな値\アセット名"」で設定
    /// リソース検索↑の値で検索してとってこれるはずなので、分けてローカルに保存
    /// ↑を使って各種演出等を行ったりする
    /// 
    /// </summary>


    [Header("テストプレイ用タイムラインアセット名")]
    public string assetname;
    [Header("テストプレイ用")]
    public bool testPlay = false;
    [Serializable]
    public class TimelineAllocation
    {
        //オブジェクトの位置などを合わせたりする用
        public GameObject baseObj;
        public List<GameObject> targetObjs = new List<GameObject>();

        //雑多に差し替え用
        public Dictionary<string, object> replacementDic = new Dictionary<string, object>();

        public SkeletonAnimation spineAnimation;


        //  仮
        public List<Action> Reactions = new List<Action>();

        public List<GameObject> Grids = new List<GameObject>();

        //反転設定　敵だったら反転させる　
        //タイムラインの設定は味方側視点
        public bool isEnemy = false;
    }


    //背景をスキル中差し替えみたいなことができるように
    [Header("背景親Transform 背景が演出に関わるようになったら使用")]
    public Transform backImageParent;

    private ResetTransform resetTransform; 
    //参照オブジェクトの位置情報などを終了時戻すようにする
    //タイムライン中で予期せぬ位置に行かないように
    public class ResetTransform
    {
        public Vector3 baseObjResetPosition;
        public Vector3 baseObjResetRotation;
        public Vector3 baseObjResetScale;
        public List<Vector3> targetObjsResetPosition = new List<Vector3>();
        public List<Vector3> targetObjsResetRotation = new List<Vector3>();
        public List<Vector3> targetObjsResetScale = new List<Vector3>();


        public bool baseObjResetFlipX;
        public bool baseObjResetFlipY;
        public List<bool> targetObjsObjResetFlipX = new List<bool>();
        public List<bool> targetObjsObjResetFlipY = new List<bool>();

        public ResetTransform(TimelineAllocation timelineAllocation)
        {
            baseObjResetPosition = timelineAllocation.baseObj.transform.localPosition;
            baseObjResetRotation = timelineAllocation.baseObj.transform.localEulerAngles;
            baseObjResetScale = timelineAllocation.baseObj.transform.localScale;
            var baseSpineController = timelineAllocation.baseObj.GetComponent<SpineController>();
            if (baseSpineController != null)
            {
                baseObjResetFlipX = baseSpineController.FlipX;
                baseObjResetFlipY = baseSpineController.FlipY;
            }
            foreach ( var obj in timelineAllocation.targetObjs)
            {
                targetObjsResetPosition.Add(obj.transform.localPosition);
                targetObjsResetRotation.Add(obj.transform.localEulerAngles);
                targetObjsResetScale.Add(obj.transform.localScale);

                var targetSpineController = obj.GetComponent<SpineController>();
                if (targetSpineController != null)
                {
                    targetObjsObjResetFlipX.Add(targetSpineController.flipX);
                    targetObjsObjResetFlipY.Add(targetSpineController.flipY);
                }
            }


        }
    }


    //public SkeletonAnimation testAnim;
    // Start is called before the first frame update
    void Start()
    {

        //テスト中
        LoadTimeline(assetname);

        //foreach (var o in timelineAllocation.targetObjs)
        //{
        //    timelineAllocation.Reactions.Add(() =>
        //   o.GetComponent< SkeletonAnimation >() .AnimationState.SetAnimation(0, "DAMAGE", false)
        //    );
        //}

        parentPlayableDirector.stopped += OnDirectorStopped;



        //テスト中　
        //GridSystem.Instance.GetGrids()

    }
    public void OnDestroy()
    {
        if (parentPlayableDirector)
            parentPlayableDirector.stopped -= OnDirectorStopped;
    }
    // Update is called once per frame
    void Update()
    {
        if(testPlay)
        {
            testPlay = false;
            OnPlayTimeline(assetname, timelineAllocation);

        }


        if(Playing)
        {
            if (!(parentPlayableDirector.time > parentPlayableDirector.duration))
            {
                parentPlayableDirector.time += Time.deltaTime * GlobalTime;
                parentPlayableDirector.Evaluate();
            }else 
            {
                parentPlayableDirector.Stop();
                parentPlayableDirector.time = 0f;
                Playing = false;
            }

        }

    }

    //終了検知はしないと
    //ローカル仮作成
    public void LoadCharaTimelines(List<string> assetNames)
    {
        var a = Addressables.LoadAssetsAsync<PlayableAsset>(assetNames, (_)=> { 
        if(_ != null)
            {

                //loadedPlayableAssetDic.Add(assetName, _);
            }
        });
        a.Completed += (_) => {
            if (_.Result != null)
            {
                for(int i = 0; i < _.Result.Count;i++)
                {
                    loadedPlayableAssetDic.Add(assetNames[i], _.Result[i]);
                }
                //loadedPlayableAssetDic.Add(assetName, _.Result);
            }
        };
        //foreach (var name in assetNames)
        //{
        //    LoadTimeline(name);
        //}
    }

    public void LoadTimeline(string assetName)
    {
        //アセットのロード方法に合わせて改修
        // var asset = Resources.Load<PlayableAsset>(assetName);

        //loadedPlayableAssetDic.Add(assetName, asset);


        //とりあえずローカルでAddressable取得
        var a = Addressables.LoadAssetAsync<PlayableAsset>(assetName);
        a.Completed += (_) => { 
        if(_.Result != null)
            {
                loadedPlayableAssetDic.Add(assetName, _.Result);
            }
        };

        //OnPlayTimeline(assetName, timelineAllocation);
    }



    //発火系イベント
    public void OnPlayTimeline(string name, TimelineAllocation timelineAllocation, Action stoppedCallback = null)
    {

        resetTransform = new ResetTransform(timelineAllocation);

        StoppedCallBack = stoppedCallback;

        
        parentPlayableDirector.playableAsset = loadedPlayableAssetDic[name];


        // アニメーションクリップの設定
        TimelineAsset timelineAsset = (TimelineAsset)parentPlayableDirector.playableAsset;


        SetPlayData(timelineAsset);



        //parentPlayableDirector.Play();
        //最初の位置に
        parentPlayableDirector.time = 0f;
        Playing = true;
    }

    //ロードしているかは関係無いやつ
    public void OnPlayTimeline(TimelineAsset timelineAsset, TimelineAllocation _timelineAllocation, Action stoppedCallback = null)
    {
        resetTransform = new ResetTransform(_timelineAllocation);

        StoppedCallBack = stoppedCallback;

        timelineAllocation = _timelineAllocation;

        parentPlayableDirector.playableAsset = timelineAsset;
        SetPlayData(timelineAsset);

        parentPlayableDirector.time = 0f;
        Playing = true;
    }


    public void SetPlayData(TimelineAsset timelineAsset)
    {
        foreach (var track in timelineAsset.GetOutputTracks())
        {
            
            if (track is UiControlTrack)
            {
                foreach (var playableAssetOutput in timelineAsset.outputs)
                {
                    if (playableAssetOutput.streamName == track.name)
                    {
                        parentPlayableDirector.SetGenericBinding(playableAssetOutput.sourceObject, uiCanvas.transform);
                    }
                }
                foreach (var clip in track.GetClips())
                {
                    //var uiControlClip = clip.asset as UiControlClip;
                    //var targetController = GameObject.Instantiate(uiControlClip.template.Prefab, uiCanvas.transform);

                    //var uiControlClip4 = clip.asset as clip;




                    //var exposeName = uiControlClip.sourceGameObject.exposedName;
                    //parentPlayableDirector.SetReferenceValue(exposeName, targetController.playableDirector.gameObject);

                }
            }
            else if (track is ObjectControlTrack)
            {
                if (timelineAllocation != null)
                {
                    var oct = track as ObjectControlTrack;

                    foreach (var clip in track.GetClips())
                    {
                        var objectControlClip = clip.asset as ObjectControlClip;
                        //int count = 1;
                        //if (objectControlClip.template.generateType == ObjectControlPlayableBehaivour.GenerateType.Solo)
                        //{
                        //    count = 1;
                        //}
                        //else {


                        //switch (objectControlClip.template.objectPosition)
                        //{
                        //    case ObjectControlPlayableBehaivour.ObjectPosition.Mine:
                        //        //未定
                        //    count = 1;
                        //        break;
                        //    case ObjectControlPlayableBehaivour.ObjectPosition.Target:
                        //        count = timelineAllocation.targetObjs.Count;
                        //        break;
                        //    case ObjectControlPlayableBehaivour.ObjectPosition.Other:
                        //        break;
                        //    case ObjectControlPlayableBehaivour.ObjectPosition.Free:
                        //        break;
                        //}
                        objectControlClip.template.SetObjs(timelineAllocation.baseObj, timelineAllocation.targetObjs);
                        objectControlClip.template.director = parentPlayableDirector;


                        //とりあえず
                        objectControlClip.template.gridObjects = timelineAllocation.Grids;


                        objectControlClip.template.isEnemy = timelineAllocation.isEnemy;

                        //↓は主に移動とかで強制的にその位置に移動したいときに使うようにするか？
                        if (objectControlClip.template.controlParamater.GridFlag)
                        {
                            //グリッドの取得　配列とかは後で考える、とりあえず中心取りたい村上
                            switch (objectControlClip.template.controlParamater.GridPosition.target)
                            {
                                case GridData.Target.Center:
                                    objectControlClip.template.controlParamater.SetGridObject(new List<GameObject>() { centerGlid });
                                    break;
                                case GridData.Target.Mine:
                                    GameObject targetMineCell = null;
                                    if( objectControlClip.template.isEnemy)
                                    {
                                        foreach (var go in eGlids)
                                        {
                                            //とりあえず取れる前提
                                            var gc = go.GetComponent<GridCell>();
                                            if (gc.GetPosition().x == objectControlClip.template.controlParamater.GridPosition.x &&
                                                gc.GetPosition().y == objectControlClip.template.controlParamater.GridPosition.y)
                                            {
                                                targetMineCell = go;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        foreach (var go in hGlids)
                                        {
                                            //とりあえず取れる前提
                                            var gc = go.GetComponent<GridCell>();
                                            if(gc.GetPosition().x == objectControlClip.template.controlParamater.GridPosition.x &&
                                                gc.GetPosition().y == objectControlClip.template.controlParamater.GridPosition.y)
                                            {
                                                targetMineCell = go;
                                                break;
                                            }
                                        }
                                    }
                                    if (targetMineCell != null)
                                    {
                                        objectControlClip.template.controlParamater.SetGridObject(new List<GameObject>() { targetMineCell });
                                    } break;
                                case GridData.Target.Enemy:
                                    GameObject targetEnemyCell = null;
                                    if (objectControlClip.template.isEnemy)
                                    {
                                        foreach (var go in eGlids)
                                        {
                                            //とりあえず取れる前提
                                            var gc = go.GetComponent<GridCell>();
                                            if (gc.GetPosition().x == objectControlClip.template.controlParamater.GridPosition.x &&
                                                gc.GetPosition().y == objectControlClip.template.controlParamater.GridPosition.y)
                                            {
                                                targetEnemyCell = go;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        foreach (var go in hGlids)
                                        {
                                            //とりあえず取れる前提
                                            var gc = go.GetComponent<GridCell>();
                                            if (gc.GetPosition().x == objectControlClip.template.controlParamater.GridPosition.x &&
                                                gc.GetPosition().y == objectControlClip.template.controlParamater.GridPosition.y)
                                            {
                                                targetEnemyCell = go;
                                                break;
                                            }
                                        }
                                    }
                                    if (targetEnemyCell != null)
                                    {
                                        objectControlClip.template.controlParamater.SetGridObject(new List<GameObject>() { targetEnemyCell });
                                    }
                                    break;
                            }
                        }
                        //}

                        //List<TimelineController> timelineControllers = new List<TimelineController>();
                        //for (int i = 0; i < count; i++)
                        //{

                        //    GameObject Parent = null;

                        //    switch (objectControlClip.template.objectPosition)
                        //    {
                        //        case ObjectControlPlayableBehaivour.ObjectPosition.Mine:
                        //            Parent = timelineAllocation.baseObj;
                        //            break;
                        //        case ObjectControlPlayableBehaivour.ObjectPosition.Target:
                        //            Parent = timelineAllocation.targetObjs[i];
                        //            break;
                        //        case ObjectControlPlayableBehaivour.ObjectPosition.Other:
                        //            break;
                        //        case ObjectControlPlayableBehaivour.ObjectPosition.Free:
                        //            break;
                        //    }
                        //    if (objectControlClip.template.gameObject != null)
                        //    {
                        //        var gameObject = GameObject.Instantiate(objectControlClip.template.gameObject, Parent.transform);


                        //        //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

                        //        var exposeName = objectControlClip.sourceGameObject.exposedName;
                        //        ParentPlayableDirector.SetReferenceValue(exposeName, gameObject);
                        //    }
                        //    else if (objectControlClip.template.Prefab != null)
                        //    {


                        //        var targetController = GameObject.Instantiate(objectControlClip.template.Prefab, Parent.transform);


                        //        //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;

                        //        var exposeName = objectControlClip.sourceGameObject.exposedName;
                        //        ParentPlayableDirector.SetReferenceValue(exposeName, targetController);
                        //    }
                        //}
                    }

                }
            }
            else if (track is SpineAnimationStateTrack)
            {
                foreach (var playableAssetOutput in timelineAsset.outputs)
                {
                    if (playableAssetOutput.streamName == track.name)
                    {
                        parentPlayableDirector.SetGenericBinding(playableAssetOutput.sourceObject, timelineAllocation.spineAnimation);
                    }
                }

                foreach (var clip in track.GetClips())
                {

                    if (timelineAllocation != null)
                    {

                    }
                    var spineAnimationStateClip = clip.asset as SpineAnimationStateClip;




                    //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;





                }
            }
            else if (track is ReactionControlTrack)
            {
                foreach (var clip in track.GetClips())
                {

                    if (timelineAllocation != null)
                    {
                        var reactionControlClip = clip.asset as ReactionControlClip;
                        reactionControlClip.template.SetReactions(timelineAllocation.Reactions);
                        //var exposeName = reactionControlClip.sourceGameObject.exposedName;
                        //ParentPlayableDirector.SetReferenceValue(exposeName, reactionControlClip);
                    }


                    //uiControlClip.sourceGameObject.defaultValue = targetController.playableDirector;





                }
            }
            else if (track is CinemachineTrack)
            {

                foreach (var playableAssetOutput in timelineAsset.outputs)
                {
                    if (playableAssetOutput.streamName == track.name)
                    {
                        parentPlayableDirector.SetGenericBinding(playableAssetOutput.sourceObject, cinemachineBrain);
                    }
                }
                //foreach (var clip in track.GetClips())
                //{
                //    var cinemachineClip = clip.asset as CinemachineShot;

                //    var exposeName = cinemachineClip.VirtualCamera.exposedName;
                //    ParentPlayableDirector.SetReferenceValue(exposeName, virtualCamera);
                //}
            }
            else if (track is CinemachineControlTrack)
            {

                foreach (var playableAssetOutput in timelineAsset.outputs)
                {
                    if (playableAssetOutput.streamName == track.name)
                    {
                        parentPlayableDirector.SetGenericBinding(playableAssetOutput.sourceObject, cinemachineBrain);
                    }
                }

                List<int> addedIndexs = new List<int>();
                foreach (var clip in track.GetClips())
                {
                    var cinemachineClip = clip.asset as CinemachineControlClip;

                    //var exposeName = cinemachineClip.VirtualCamera.exposedName;
                    //ParentPlayableDirector.SetReferenceValue(exposeName, virtualCamera);
                    cinemachineClip.template.SetObjs(timelineAllocation.baseObj, timelineAllocation.targetObjs);


                    var index = cinemachineClip.template.CameraIndex;
                    if (addedIndexs.Contains(index))
                        continue;
                    addedIndexs.Add(index);
                    var camratype = cinemachineClip.template.cameraType;

                    var obj = new GameObject(clip.displayName,
                     typeof(CinemachineVirtualCamera));
                    obj.transform.parent = cameraParent;
                    obj.transform.localPosition = Vector3.zero;

                    SetCinemachineControlTrackData(obj.GetComponent<CinemachineVirtualCamera>(), cinemachineClip.template);


                    obj.SetActive(false);
                }
            }
            else if (track is SpineControlTrack)
            {
                //foreach (var playableAssetOutput in timelineAsset.outputs)
                //{
                //    if (playableAssetOutput.streamName == track.name)
                //    {
                //        parentPlayableDirector.SetGenericBinding(playableAssetOutput.sourceObject, cinemachineBrain);
                //    }
                //}

                foreach (var clip in track.GetClips())
                {
                    var spineClip = clip.asset as SpineControlClip;

                    //var exposeName = cinemachineClip.VirtualCamera.exposedName;
                    //ParentPlayableDirector.SetReferenceValue(exposeName, virtualCamera);


                    switch (spineClip.template.targetType)
                    {
                        case SpineControlPlayableBehaviour.TargetType.Mine:
                            spineClip.template.targetController = timelineAllocation.baseObj.GetComponent<SpineController>();
                            break;
                        case SpineControlPlayableBehaviour.TargetType.Target:
                            break;
                        case SpineControlPlayableBehaviour.TargetType.Other:
                            break;
                        case SpineControlPlayableBehaviour.TargetType.Free:
                            break;
                    }
                }
            }
            else if (track is SpineBoneControlTrack)
            {
                //foreach (var playableAssetOutput in timelineAsset.outputs)
                //{
                //    if (playableAssetOutput.streamName == track.name)
                //    {
                //        parentPlayableDirector.SetGenericBinding(playableAssetOutput.sourceObject, cinemachineBrain);
                //    }
                //}

                foreach (var clip in track.GetClips())
                {
                    var spineClip = clip.asset as SpineBoneControlClip;

                    //var exposeName = cinemachineClip.VirtualCamera.exposedName;
                    //ParentPlayableDirector.SetReferenceValue(exposeName, virtualCamera);
                    spineClip.template.moveTargetObjs.Clear();
                    spineClip.template.moveTargetObjs = new List<GameObject>();
                    switch (spineClip.template.targetType)
                    {
                        case BasePlayableBehaviour.ObjenctTargetType.Mine:
                            spineClip.template.targetController = timelineAllocation.baseObj.GetComponent<SpineController>();
                            break;
                        case BasePlayableBehaviour.ObjenctTargetType.Target:
                            break;
                        case BasePlayableBehaviour.ObjenctTargetType.Other:
                            break;
                        case BasePlayableBehaviour.ObjenctTargetType.Free:
                            break;
                    }
                    if (spineClip.template.targetController != null)
                    {
                        var su = spineClip.template.targetController.gameObject.GetComponent<SkeletonUtility>();

                        if (su == null)
                        {
                            su = spineClip.template.targetController.gameObject.AddComponent<SkeletonUtility>();
                            //引数は仮
                            su.SpawnHierarchy(SkeletonUtilityBone.Mode.Override, false, false, false);
                        }
                        var b = su.GetBoneRoot();
                        spineClip.template.targetBone = b.Find(spineClip.template.controlBoneName);
                        //if (c != null)
                        //{
                        //    c.GetComponent<SkeletonUtilityBone>().position = true;
                        //    c.transform.localPosition += new Vector3(-3f, 0f, 0f);

                        //}
                    }
                    switch (spineClip.template.moveTargetType)
                    {
                        case SpineBoneControlPlayableBehaviour.MoveTargetType.Fix:
                            break;
                        case SpineBoneControlPlayableBehaviour.MoveTargetType.Mine:
                            spineClip.template.moveTargetObjs.Add(timelineAllocation.baseObj);
                            break;
                        case SpineBoneControlPlayableBehaviour.MoveTargetType.ToTarget:
                            spineClip.template.moveTargetObjs.AddRange(timelineAllocation.targetObjs);
                            break;
                        case SpineBoneControlPlayableBehaviour.MoveTargetType.Target:
                            spineClip.template.moveTargetObjs.AddRange(timelineAllocation.targetObjs);
                            break;
                        case SpineBoneControlPlayableBehaviour.MoveTargetType.Other:
                            break;
                        case SpineBoneControlPlayableBehaviour.MoveTargetType.Free:
                            break;
                    }



                }
            }
            else if (track is LoopControlTrack)
            {

                if (timelineAllocation != null)
                {
                    var oct = track as LoopControlTrack;

                    foreach (var clip in track.GetClips())
                    {
                        var loopControlClip = clip.asset as LoopControlClip;

                        loopControlClip.template.SetTargetObjs(timelineAllocation.targetObjs);
                        loopControlClip.template.director = parentPlayableDirector;

                    }

                }
            }
            else if (track is SoundControlTrack)
            {

                if (timelineAllocation != null)
                {
                    var sct = track as SoundControlTrack;

                    foreach (var clip in track.GetClips())
                    {
                        var soundControlClip = clip.asset as SoundControlClip;

                        soundControlClip.template.audioSource = GetComponent<AudioSource>();
                        //soundControlClip.template.director = parentPlayableDirector;

                    }

                }
            }
            else if (track is TestTrack)
            {
                if (timelineAllocation != null)
                {
                    var oct = track as TestTrack;
                    foreach (var clip in track.GetClips())
                    {
                        var testClip = clip.asset as TestClip;

                        testClip.template.SetObjs(timelineAllocation.baseObj, timelineAllocation.targetObjs);
                    }
                }
            }
            else
            {

            }



            //if (!(track is SpineAnimationStateTrack))
            //    continue;
            //foreach (var clip in track.GetClips())
            //{
            //    var spineClip = clip.asset as SpineAnimationStateClip;
            //    var clipName = spineClip.template.animationReference.Animation.Name;
            //    var animationClip = Resources.Load<AnimationReferenceAsset>("ReferenceAssets/" + clipName);
            //    spineClip.template.animationReference = animationClip;
            //}
        }
    }




    public void SetCinemachineControlTrackData(CinemachineVirtualCamera target, CinemachineControlPlayableBehaviour template)
    {
        target.transform.localPosition = template.Position; 
        target.transform.localEulerAngles = template.Rotation;

        switch (template.cameraType)
        {
            case CinemachineControlPlayableBehaviour.CameraType.Fixed:
                //target.
                break;
            case CinemachineControlPlayableBehaviour.CameraType.Aim:
                break;
            case CinemachineControlPlayableBehaviour.CameraType.Forcus:
                break;
        }

        target.m_LookAt = template.cinemachineVirtualCameraProperty.m_LookAt;
        target.m_Follow = template.cinemachineVirtualCameraProperty.m_Follow;
        target.m_Lens = template.cinemachineVirtualCameraProperty.m_Lens;
        target.m_Transitions = template.cinemachineVirtualCameraProperty.m_Transitions;
        target.Follow = template.cinemachineVirtualCameraProperty.Follow;
        target.LookAt = template.cinemachineVirtualCameraProperty.LookAt; 
        target.Priority = template.cinemachineVirtualCameraProperty.m_Priority; 
        //target.State = template.cinemachineVirtualCameraPropaty.State; 

        template.cinemachineVirtualCamera = target;


        switch (template.cinemachineVirtualCameraProperty.body)
        {
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.DoNothing:
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.Cinemachine3rdPersonFollow:
                //これは使いたい　
                target.AddCinemachineComponent<Cinemachine3rdPersonFollow>();


                
                var c3pf = target.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
                
                var p = template.cinemachineVirtualCameraProperty.cinemachine3rdPersonFollow;
                c3pf.Damping = p.Damping;
                c3pf.DampingFromCollision = p.DampingFromCollision;
                c3pf.CameraRadius = p.CameraRadius;
                c3pf.IgnoreTag = p.IgnoreTag;
                c3pf.CameraCollisionFilter = p.CameraCollisionFilter;
                c3pf.DampingIntoCollision = p.DampingIntoCollision;
                c3pf.CameraSide = p.CameraSide;
                c3pf.VerticalArmLength = p.VerticalArmLength;
                c3pf.ShoulderOffset = p.ShoulderOffset;
                c3pf.CameraDistance = p.CameraDistance; 

                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineFramingTransposer:
                target.AddCinemachineComponent<CinemachineFramingTransposer>();


                var cft = target.GetCinemachineComponent<CinemachineFramingTransposer>();

                var c = template.cinemachineVirtualCameraProperty.cinemachineFramingTransposer;
                cft.m_TrackedObjectOffset = c.m_TrackedObjectOffset;
                cft.m_MaximumOrthoSize = c.m_MaximumOrthoSize;
                cft.m_MinimumOrthoSize = c.m_MinimumOrthoSize;
                cft.m_MaximumFOV = c.m_MaximumFOV;
                cft.m_MinimumFOV = c.m_MinimumFOV;
                cft.m_MaximumDistance = c.m_MaximumDistance;
                cft.m_MinimumDistance = c.m_MinimumDistance;
                cft.m_MaxDollyOut = c.m_MaxDollyOut;
                cft.m_MaxDollyIn = c.m_MaxDollyIn;
                cft.m_AdjustmentMode = c.m_AdjustmentMode;
                cft.m_GroupFramingMode = c.m_GroupFramingMode;
                cft.m_GroupFramingMode = c.m_GroupFramingMode;
                cft.m_CenterOnActivate = c.m_CenterOnActivate;
                cft.m_BiasY = c.m_BiasY;
                cft.m_BiasX = c.m_BiasX;
                cft.m_SoftZoneHeight = c.m_SoftZoneHeight;
                cft.m_GroupFramingSize = c.m_GroupFramingSize;
                cft.m_UnlimitedSoftZone = c.m_UnlimitedSoftZone;
                cft.m_SoftZoneWidth = c.m_SoftZoneWidth;
                cft.m_LookaheadSmoothing = c.m_LookaheadSmoothing;
                cft.m_LookaheadIgnoreY = c.m_LookaheadIgnoreY;
                cft.m_XDamping = c.m_XDamping;
                cft.m_YDamping = c.m_YDamping;
                cft.m_ZDamping = c.m_ZDamping;
                cft.m_TargetMovementOnly = c.m_TargetMovementOnly;
                cft.m_LookaheadTime = c.m_LookaheadTime;
                cft.m_ScreenY = c.m_ScreenY;
                cft.m_CameraDistance = c.m_CameraDistance;
                cft.m_DeadZoneWidth = c.m_DeadZoneWidth;
                cft.m_DeadZoneHeight = c.m_DeadZoneHeight;
                cft.m_DeadZoneDepth = c.m_DeadZoneDepth;
                cft.m_ScreenX = c.m_ScreenX;
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineHardLockToTarget:
                target.AddCinemachineComponent<CinemachineHardLockToTarget>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineOrbitalTransposer:
                target.AddCinemachineComponent<CinemachineOrbitalTransposer>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineTrackedDolly:
                target.AddCinemachineComponent<CinemachineTrackedDolly>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.BodyType.CinemachineTransposer:
                target.AddCinemachineComponent<CinemachineTransposer>();
                break;
        }


        switch (template.cinemachineVirtualCameraProperty.aim)
        {
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.AimType.DoNothing:
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.AimType.CinemachineComposer:
                target.AddCinemachineComponent<CinemachineComposer>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.AimType.CinemachineGroupComposer:
                target.AddCinemachineComponent<CinemachineGroupComposer>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.AimType.CinemachineHardLookAt:
                target.AddCinemachineComponent<CinemachineHardLookAt>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.AimType.CinemachinePOV:
                target.AddCinemachineComponent<CinemachinePOV>();
                break;
            case CinemachineControlPlayableBehaviour.CinemachineVirtualCameraProperty.AimType.CinemachineSameAsFollowTarget:
                target.AddCinemachineComponent<CinemachineSameAsFollowTarget>();
                break;
        }




    }


    void OnDirectorStopped(PlayableDirector obj)
    {
        OnStop();
    }
    void OnStop()
    {
        if(timelineAllocation == null)
        {
            return;
        }
        if (timelineAllocation.baseObj != null)
        {
            timelineAllocation.baseObj.transform.localPosition = resetTransform.baseObjResetPosition;
            timelineAllocation.baseObj.transform.localEulerAngles = resetTransform.baseObjResetRotation;
            timelineAllocation.baseObj.transform.localScale = resetTransform.baseObjResetScale;

            //フリップの値が違うかもしれないので戻す　対象全部 
            var baseSpineController = timelineAllocation.baseObj.GetComponent<SpineController>();
            if (baseSpineController != null)
            {
                baseSpineController.FlipX = resetTransform.baseObjResetFlipX;
                baseSpineController.FlipY = resetTransform.baseObjResetFlipY;
            }
        }
        if (timelineAllocation.targetObjs != null)
        {
            for (int i = 0; i < timelineAllocation.targetObjs.Count; i++)
            {
                if (timelineAllocation.targetObjs[i] != null)
                {
                    timelineAllocation.targetObjs[i].transform.localPosition = resetTransform.targetObjsResetPosition[i];
                    timelineAllocation.targetObjs[i].transform.localEulerAngles = resetTransform.targetObjsResetRotation[i];
                    timelineAllocation.targetObjs[i].transform.localScale = resetTransform.targetObjsResetScale[i];

                    //フリップの値が違うかもしれないので戻す　対象全部 
                    var targetSpineController = timelineAllocation.targetObjs[i].GetComponent<SpineController>();
                    if (targetSpineController != null)
                    {
                        targetSpineController.FlipX = resetTransform.targetObjsObjResetFlipX[i];
                        targetSpineController.FlipY = resetTransform.targetObjsObjResetFlipY[i];
                    }
                }
            }
        }

        


        StoppedCallBack?.Invoke();
    }




    //グリッド（固定位置）利用メソッド
    //public GameObject GetGridObject(GridData gridData)
    //{

    //}
}
