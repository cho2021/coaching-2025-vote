#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.AddressableAssets;
#endif
//UnityEditor専用
//→エディタ以外で動かせるようにする

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;
using TMPro;
using System.IO;
using Spine.Unity;
using UnityEngine.AddressableAssets;
using UnityEngine.Playables;
using System;
using DG.Tweening;
using CodeStage.AdvancedFPSCounter;

public class TimelineDebugMenu : MonoBehaviour
{
    //フォルダ内検索、　フォルダの中身構成想定
    /// <summary>
    /// 
    /// 
    /// 
    /// 
    /// 
    /// </summary>


    public TimelineManager TimelineManager;

    //public TimelineAsset timelineAsset;



    /// <summary>
    /// 
    /// 
    /// 
    /// 
    /// 
    /// </summary>


    public GameObject charaButtonListWindow;
    public GameObject actionButtonListWindow;


    /// <summary>
    /// キャラ置くボタン
    /// </summary>
    public Button CharaPutButton;
    /// <summary>
    /// アクション発動ボタン
    /// </summary>
    public Button ActionButton;
    /// <summary>
    /// 情報リセットボタン
    /// </summary>
    public Button ResetButton;
    /// <summary>
    /// UI消すボタン
    /// </summary>
    public Button DisplayButton;

    /// <summary>
    /// 置くキャラの一覧をとりあえず選択する用
    /// </summary>
    public TMP_Dropdown CharaDropDown;
    /// <summary>
    /// 置く場所を選択する用
    /// </summary>
    public TMP_Dropdown PositionDropDown;
    /// <summary>
    /// アクションする対象を選択する　相手はまだ考えてない
    /// </summary>
    public TMP_Dropdown TargetDropDown;

    /// <summary>
    /// アクション選択ボタン
    /// </summary>
    public TMP_Dropdown ActionDropDown;


    public GridManager gridSystem;


    //これをコピーして配置する　とりあえず
    public GameObject baseCharacterObj;

    public Transform root;


    public Button TimelineActionButton;



    private data CurrentTarget;

    /// <summary>
    /// マスタからとってくるようにする予定
    /// 行動に応じたTimelineを取得できるようにする予定
    /// 一旦対応フォルダ内のものを取れるように設計
    /// </summary>
    /// 
    public TMP_Dropdown TimelineDropDown;


    public Toggle LoopToggle;


    public List<GameObject> heros;
    public List<GameObject> enemys;

    //Spineのスキンを選択できるように　属性で違う見た目になったり
    public TMP_Dropdown SkinDropDown;
    public Button SetSkinButton;

    public Toggle baseTargetGridSelectObj;

    private List<Toggle> TargetGridSelectObjs = new List<Toggle>();

    public GameObject TargetGridSelectObjsView;

    public Button TargetGridSelectObjsViewButton;

    public Button DamageButton;


    public DamageUI damageUI;

    public GameObject UIRoot;


    public List<string> assetNameList = new List<string>();

    public List<SkeletonDataAsset> dataAssets = new List<SkeletonDataAsset>();
    public List<SpinePlayData> spinePlayDatas = new List<SpinePlayData>();


    public TextMeshProUGUI baseSpineBoneObj;
    private List<TextMeshProUGUI> SpineBoneObjs = new List<TextMeshProUGUI>();
    public GameObject SpineBoneObjsView;
    public Button SpineBoneViewButton;

    public Button CharaDeleteButton;


    public Button TLButton;
    public Button EFButton;


    public GameObject TLObjs;
    public GameObject EFObjs;

    public TMP_Dropdown EffectGroupDropDown;
    public TMP_Dropdown EffectDropDown;
    public Button EffectButton;



    public Button FPSButton;
    public Button FPSChangeButton;

    public TMP_InputField CharaSizeInput;
    private float charaSize = 1f;

    public Button TargetChangeButton;
    public TextMeshProUGUI TargetChangeText;
    private bool TargetChange = false;


    public Toggle useSpineData;



    MODE mode = MODE.TL;
    MODE Mode { get { return mode; } set { 
            
            mode = value;
            switch (mode)
            {
                case MODE.TL:
                    TLObjs.SetActive(true);
                    EFObjs.SetActive(false);
                    Wall.SetActive(false);
                    break;
                case MODE.EF:
                    EFObjs.SetActive(true);
                    TLObjs.SetActive(false);
                    Wall.SetActive(true);
                    break;
            }



        }
    }

    public float CharaSize { get => charaSize; set { 
            charaSize = value; 
            if(heros != null)
            {
                foreach(var obj in heros)
                {
                    obj.transform.localScale = new Vector3(charaSize, charaSize, 1f);
                }
            }
            if (enemys != null)
            {
                foreach (var obj in enemys)
                {
                    obj.transform.localScale = new Vector3(charaSize, charaSize, 1f);
                }
            }
        } 
    }

    enum MODE
    {
        TL = 0,
        EF
    }

    public class data
    {
        public string pos;
        public string name;
        public GameObject obj;

        public string baseName;
    }

    public List<data> datas = new List<data>();
    // Start is called before the first frame update


    [Header("ローカルに設定したAddressableAssetを利用する際は起動前にON")]
    public bool LocalAddressable;

    public Transform effectObjRoot;



    public TMP_InputField effectRotX;
    public TMP_InputField effectRotY;
    public TMP_InputField effectRotZ;
    public TMP_InputField effectKillTime;

    public GameObject Wall;

    public EffectList effectList = new EffectList();


    //よりそれっぽく
    public ReactioniType beforReactioniType;
    public ReactioniType reactioniType;
    public ReactioniType afterReactioniType;
    public ReactionTarget beforReactionTarget;
    public ReactionTarget reactionTarget;
    public ReactionTarget afterReactionTarget;
    public Button ReactioButton;
    public GameObject ReactioView;
    public TMP_Dropdown beforReactioniTypeSelect;
    public TMP_Dropdown reactioniTypeSelect;
    public TMP_Dropdown afterReactioniTypeSelect;
    public TMP_Dropdown beforReactionTargetSelect;
    public TMP_Dropdown reactionTargetSelect;
    public TMP_Dropdown afterReactionTargetSelect;


    public GameObject BuffEffect;
    public GameObject DebuffEffect;
    [Serializable]
    public enum ReactioniType
    {
        NONE,
        DAMAGE,
        HEAL,
        BUFF,
        DEBUFF
    }

    [Serializable]
    public enum ReactionTarget
    {
        ALL_ENEMY,
        ALL_HERO,
        MINE,
    }

    [Serializable]
    public class EffectList
    {
        public List<EffectData> effectDatas = new List<EffectData>();

    }
    [Serializable]
    public class EffectData
    {
        public string name = "";
        public List<string> list = new List<string>();
        public List<string> paths = new List<string>();
    }

    private void Awake()
    {
        Application.logMessageReceived += LoggedCb;  // ログ出力時のコールバックを登録
        _logText = DebugText.GetComponent<TMP_Text>();
    }

    //ログ表示用
    public GameObject DebugText;
    public GameObject DebugWindow;
    public int logcnt = 0;
    public Button logButton;
    private TMP_Text _logText;
    public void LoggedCb(string logstr, string stacktrace, LogType type)
    {
        if (logcnt > 200)
        {
            int index = _logText.text.IndexOf("\n");
            _logText.text = _logText.text.Substring(index + 1);
        }
        else
        {
            logcnt++;
        }
        if (DebugText != null)
        {
            DebugText.GetComponent<TMP_Text>().text += logstr;
            DebugText.GetComponent<TMP_Text>().text += "\n";
        }// 常にTextの最下部（最新）を表示するように強制スクロール
        if (DebugWindow != null)
        {
            DebugWindow.GetComponent<ScrollRect>().verticalNormalizedPosition = 0;
        }
    }
    void Start()
    {
#if !UNITY_EDITOR
LocalAddressable = true;
#endif
        CharaPutButton.onClick.AddListener(CharaPut);
        ActionButton.onClick.AddListener(Action);
        ResetButton.onClick.AddListener(Reset);
        DisplayButton.onClick.AddListener(UIDisplay);

        //キャラ一覧を出す
        //後で一覧を取得するようにする（） とりあえずディレクトリで
        //AssetDatabase.l
        List<string> list = new List<string>()
        {
            //"001",
            //"002"
        };
        if (LocalAddressable)
        {
            var a = Addressables.LoadAssetsAsync<SkeletonDataAsset>("SkeletonDataAsset", (_) => {
                if (_ != null)
                {

                }
            });
            a.Completed += (_) => {
                if (_.Result != null)
                {
                    List<string> names = new List<string>();

                    for (int i = 0; i < _.Result.Count; i++)
                    {
                        dataAssets.Add(_.Result[i]);
                        names.Add(_.Result[i].name);
                    }
                    names.Sort();
                    //loadedPlayableAssetDic.Add(assetName, _.Result);
                    CharaDropDown.AddOptions(names);

                }
            };

            var b = Addressables.LoadAssetsAsync<SpinePlayData>("SpinePlayData", (_) => {
                if (_ != null)
                {

                }
            });
            b.Completed += (_) => {
                if (_.Result != null)
                {

                    for (int i = 0; i < _.Result.Count; i++)
                    {
                        spinePlayDatas.Add(_.Result[i]);
                    }
                }
            };
        }
        else
        {
            string[] dirs = Directory.GetDirectories("Assets/DMM4/SpineData");
            foreach (string s in dirs)
            {
                var a = s.Replace("Assets/DMM4/SpineData\\", "");
                list.Add(a);
            }
            CharaDropDown.AddOptions(list);
        }

        //アクション一覧を出す
        //一旦仮で出す

        list = new List<string>() {
        "ATTACK",
        "IDLE"
        };
        ActionDropDown.AddOptions(list);

        list = new List<string>() {
        "自陣0",
        "自陣1",
        "自陣2",
        "自陣3",
        "自陣4",
        "自陣5",
        "自陣6",
        "自陣7",
        "自陣8",
        "敵陣0",
        "敵陣1",
        "敵陣2",
        "敵陣3",
        "敵陣4",
        "敵陣5",
        "敵陣6",
        "敵陣7",
        "敵陣8",
        };
        PositionDropDown.AddOptions(list);

        TargetDropDown.onValueChanged.AddListener(ActionListUpdate);
        TargetDropDown.onValueChanged.AddListener(TimelineListUpdate);
        TargetDropDown.onValueChanged.AddListener(SkinListUpdate);

        TimelineActionButton.onClick.AddListener(TimelineAction);
        SetSkinButton.onClick.AddListener(SetSkin);




        for(int i = 0; i < list.Count; i++)
        {
            var obj = GameObject.Instantiate(baseTargetGridSelectObj, baseTargetGridSelectObj.transform.parent);
            obj.name = list[i];
            obj.gameObject.SetActive(true);
            obj.transform.GetComponentInChildren<TextMeshProUGUI>().text = list[i];
            TargetGridSelectObjs.Add(
                obj
           );


        }

        TargetGridSelectObjsViewButton.onClick.AddListener(()=>TargetGridSelectObjsView.SetActive(!TargetGridSelectObjsView.activeSelf));
        
        
        SpineBoneViewButton.onClick.AddListener(() =>

        {
            SpineBoneObjsView.SetActive(!SpineBoneObjsView.activeSelf);
            for(int i = 0; i < SpineBoneObjs.Count; i++)
            {
                Destroy(SpineBoneObjs[i].gameObject);
            }
            SpineBoneObjs.Clear();
            if (CurrentTarget!=null && CurrentTarget.obj != null)
            {
                var su = CurrentTarget.obj.GetComponent<SkeletonUtility>();

                if (su == null)
                {
                    su = CurrentTarget.obj.AddComponent<SkeletonUtility>();
                    //引数は仮
                    su.SpawnHierarchy(SkeletonUtilityBone.Mode.Override, false, false, false);
                }

                foreach(var bone in su.boneComponents)
                {
                    var obj = GameObject.Instantiate(baseSpineBoneObj, baseSpineBoneObj.transform.parent);
                    obj.text = bone.boneName;
                    obj.gameObject.SetActive(true);
                    SpineBoneObjs.Add( obj );
                }
            }
        }
        );

        DamageButton.onClick.AddListener(Damage);




        CharaDeleteButton.onClick.AddListener(DeleteOne);


        TLButton.onClick.AddListener(() => {
            Mode = MODE.TL;
        });
        EFButton.onClick.AddListener(() => {
            Mode = MODE.EF;
        });


        EffectDropDown.onValueChanged.AddListener((_)=> { 
        
        });
        EffectGroupDropDown.onValueChanged.AddListener((_) => {
            EffectDropDown.ClearOptions();
            var t = effectList.effectDatas.Find(__ => __.name == EffectGroupDropDown.options[_].text);
            EffectDropDown.AddOptions(t.list);
        });
        List<string> effectNames = new List<string>();
        foreach(var data in effectList.effectDatas)
        {
            effectNames.Add(data.name);
        }

        EffectGroupDropDown.AddOptions(

            effectNames

            );
        if(effectNames.Count > 0)
        {
            var t = effectList.effectDatas.Find(_ => _.name == effectNames[0]);
            EffectDropDown.AddOptions(t.list);
        }

        EffectButton.onClick.AddListener(() =>
        {
            var group = EffectGroupDropDown.options[EffectGroupDropDown.value].text;
            var name = EffectDropDown.options[EffectDropDown.value].text;
            var data = effectList.effectDatas.Find(_ => _.name == group);
            var target = "";
            for (int i = 0; i < data.list.Count; i++)
            {   if(data.list[i] == name)
                {
                    if(data.paths.Count > i)
                    {
                        target = data.paths[i];
                        break;
                    }
                }
            }
            var handle = Addressables.LoadAssetAsync<GameObject>(target);
            
            handle.Completed += (_) => {
                if (_.Result != null)
                {
                    var Obj = GameObject.Instantiate(_.Result, effectObjRoot);

                    float x = effectRotX.text != "" ? int.Parse(effectRotX.text) : 0;
                    float y = effectRotY.text != "" ? int.Parse(effectRotY.text) : 0;
                    float z = effectRotZ.text != "" ? int.Parse(effectRotZ.text) : 0;

                    Obj.transform.localEulerAngles = new Vector3(x,y,z);
                    //EffectButton.interactable = false;

                    DOVirtual.DelayedCall(effectKillTime.text != "" ? int.Parse(effectKillTime.text) : 5f, () =>
                    {
                        if(Obj != null)
                        {
                            GameObject.Destroy(Obj);
                            Obj = null;
                        }
                        //EffectButton.interactable = true;
                    }).Play();
                }
            };
        });

        var conter  = AFPSCounter.AddToScene(false);
        AFPSCounter.Instance.CountersSpacing = 1;
        conter.OperationMode = OperationMode.Disabled;



        FPSButton.onClick.AddListener(() => { 
            if(conter.OperationMode == OperationMode.Disabled)
            {
                conter.OperationMode = OperationMode.Normal;

            }
            else
            {
                conter.OperationMode = OperationMode.Disabled;
            }
        });
        FPSChangeButton.onClick.AddListener(() => {
            if (Application.targetFrameRate == 30)
            {
                Application.targetFrameRate = 60; //60FPSに設定

            }
            else
            {
                Application.targetFrameRate = 30; //60FPSに設定
            }
        });


        logButton.onClick.AddListener(() => {
            DebugWindow.SetActive(!DebugWindow.activeSelf);
            if(DebugWindow.activeSelf)
            {
                DebugWindow.GetComponent<ScrollRect>().verticalNormalizedPosition = 0;
            }
        });

        CharaSizeInput.onValueChanged.AddListener((_) => {
            if(_!= null && _ != "")
                CharaSize = float.Parse(_);
        });



        TargetChangeButton.onClick.AddListener(() => {
            TargetChange = !TargetChange;
            TargetChangeText.text = TargetChange ? "自陣" : "敵陣";

        });
        ReactioButton.onClick.AddListener(() => { ReactioView.SetActive(!ReactioView.activeSelf); });
        var reactiontypenames = new List<string>(Enum.GetNames(typeof(ReactioniType)));
        var reactiontypetargets = new List<string>(Enum.GetNames(typeof(ReactionTarget)));
        beforReactioniTypeSelect.AddOptions(reactiontypenames);
        reactioniTypeSelect.AddOptions(reactiontypenames);
        afterReactioniTypeSelect.AddOptions(reactiontypenames);
        beforReactionTargetSelect.AddOptions(reactiontypetargets);
        reactionTargetSelect.AddOptions(reactiontypetargets);
        afterReactionTargetSelect.AddOptions(reactiontypetargets);
        beforReactioniTypeSelect.onValueChanged.AddListener((v) => { beforReactioniType = (ReactioniType)Enum.Parse(typeof(ReactioniType),reactiontypenames[v]); });
        reactioniTypeSelect.onValueChanged.AddListener((v) => { reactioniType = (ReactioniType)Enum.Parse(typeof(ReactioniType),reactiontypenames[v]); });
        afterReactioniTypeSelect.onValueChanged.AddListener((v) => { afterReactioniType = (ReactioniType)Enum.Parse(typeof(ReactioniType),reactiontypenames[v]); });
        beforReactionTargetSelect.onValueChanged.AddListener((v) => { beforReactionTarget = (ReactionTarget)Enum.Parse(typeof(ReactionTarget), reactiontypetargets[v]); });
        reactionTargetSelect.onValueChanged.AddListener((v) => { reactionTarget = (ReactionTarget)Enum.Parse(typeof(ReactionTarget), reactiontypetargets[v]); });
        afterReactionTargetSelect.onValueChanged.AddListener((v) => { afterReactionTarget = (ReactionTarget)Enum.Parse(typeof(ReactionTarget), reactiontypetargets[v]); });


    }

    public void DeleteOne()
    {
        if (CurrentTarget != null && CurrentTarget.obj != null)
        {
            TargetDropDown.options.Remove(TargetDropDown.options[TargetDropDown.value]);
            ActionDropDown.ClearOptions();
            SkinDropDown.ClearOptions();

            if (CurrentTarget.pos.Contains("自陣"))
            {
                heros.RemoveAll(_ => _ == CurrentTarget.obj);
            }else
            {
                enemys.RemoveAll(_ => _ == CurrentTarget.obj);
            }
            datas.RemoveAll(_ => _.name == CurrentTarget.name);
            Destroy(CurrentTarget.obj);

            TargetDropDown.value = 0;

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CharaPut()
    {
        var obj = Instantiate(baseCharacterObj, root);


        obj.SetActive(true);
        var sp = obj.GetComponent<SpineController>();

        var posTex = PositionDropDown.options[PositionDropDown.value].text;
        //サイズ調整用
        obj.transform.localScale = new Vector3(charaSize, charaSize, 1f);

        bool enemy = false;
        if(posTex.Contains("自陣"))
        {
            var pos = gridSystem.heroGridRoot.transform.GetChild(int.Parse(posTex.Remove(0, 2)));

            obj.transform.position = pos.transform.position;
            enemy = false;
        }
        else
        {
            var pos = gridSystem.enemyGridRoot.transform.GetChild(int.Parse(posTex.Remove(0, 2)));

            obj.transform.position = pos.transform.position;
            enemy = true;
        }
        if(enemy)
        {

            enemys.Add(obj);
        }
        else
        {
            heros.Add(obj);

        }
        if (datas.Exists(_=> {
            return _.pos == posTex;
        }))
        {
            Remove(posTex, enemy);
        }

        var charaTex = CharaDropDown.options[CharaDropDown.value].text;
        //エディタ外可能にするところ
        if (LocalAddressable)
        {
           if(dataAssets !=null)
            {
                var asset = dataAssets.Find(_ => _.name == charaTex);
                if (asset != null)
                {
                    var sa = obj.GetComponent<SkeletonAnimation>();
                    sa.skeletonDataAsset = asset;
                    sa.ClearState();
                    sa.Initialize(true);
                }
            }
           if(spinePlayDatas != null)
            {
                var asset = spinePlayDatas.Find(_ => _.name == charaTex+"_PlayData");
                if (asset != null)
                {
                    obj.GetComponent<SpineController>().PlayerData = asset;
                }
            }

        }
        else
        {
#if UNITY_EDITOR

            var a = (SkeletonDataAsset)AssetDatabase.LoadAssetAtPath("Assets/DMM4/SpineData/" + charaTex + "/" + charaTex + ".asset", typeof(SkeletonDataAsset));
            if (a != null)
            {
                var sa = obj.GetComponent<SkeletonAnimation>();
                sa.skeletonDataAsset = a;
                sa.ClearState();
                sa.Initialize(true);
            }
#endif
        }
        sp.FlipX = enemy;


        string name = charaTex;
        int nextCount = 0;
        datas.ForEach(_ => {
            if(_.name.Contains(name))
            {
                var count = int.Parse(_.name.Replace(name, ""));

                if(count > nextCount)
                {
                    nextCount = count;
                }
            }
            


        });
        charaTex = charaTex + (nextCount+1).ToString();
        obj.name = charaTex;
        datas.Add(new data() { 
         name = charaTex,
         baseName = name,
         pos = posTex,
         obj = obj
        });

        TargetDropDown.AddOptions(new List<string>(){ charaTex });
        ActionListUpdate(TargetDropDown.value);
        TimelineListUpdate(TargetDropDown.value);
        SkinListUpdate(TargetDropDown.value);


    }


    public void Remove(string pos, bool enemy)
    {
        var target = datas.Find(_ => _.pos == pos);
        if (enemy)
        {

            enemys.Remove(target.obj);
        }
        else
        {
            heros.Remove(target.obj);

        }
        var t = TargetDropDown.options.Find(_=> _.text == target.name);
        TargetDropDown.options.Remove(t);
        Destroy(target.obj);
        datas.Remove(target);
    }


    public void ActionListUpdate(int index)
    {
        if (TargetDropDown.options.Count > 0)
        {
            var a = TargetDropDown.options[index].text;

            var t = datas.Find(_ => _.name == a);
            var asset = t.obj.GetComponent<SkeletonAnimation>().skeletonDataAsset;
            var state = asset.GetAnimationStateData();
            var animations = state.SkeletonData.Animations;
            List<string> astr = new List<string>();
            foreach(var anim in animations)
            {
                astr.Add(anim.Name);
            }
            ActionDropDown.ClearOptions();
            ActionDropDown.AddOptions(astr);




            //関数名あってないけどいまのやつ保存
            CurrentTarget = t;

        }
    }

    public void TimelineListUpdate(int index)
    {
        Debug.Log("タイムラインのリストアップデート");
        TimelineDropDown.ClearOptions();
        if (TargetDropDown.options.Count > 0)
        {
            var a = TargetDropDown.options[index].text;
            var t = datas.Find(_ => _.name == a);
            List<string> list = new List<string>();
            if (LocalAddressable)
            {
                if(TimelineManager.loadedPlayableAssetDicList != null && TimelineManager.loadedPlayableAssetDicList.ContainsKey(t.baseName))
                {
                    foreach(var data in TimelineManager.loadedPlayableAssetDicList[t.baseName])
                    {
                        list.Add(data.name);
                    }
                    TimelineDropDown.AddOptions(list);
                }
                else
                {
                    var handle = Addressables.LoadAssetsAsync<PlayableAsset>(t.baseName, (_) => {
                        if (_ != null)
                        {

                        }
                    });
                    handle.Completed += (_) => {
                        if (_.Result != null)
                        {

                            Debug.Log("タイムラインロード カウント"+ _.Result.Count);
                            List<string> names = new List<string>();

                            TimelineManager.loadedPlayableAssetDicList.Add(t.baseName, new List<PlayableAsset>());
                            for (int i = 0; i < _.Result.Count; i++)
                            {
                                if (!TimelineManager.loadedPlayableAssetDicList[t.baseName].Contains(_.Result[i]))
                                {
                                    TimelineManager.loadedPlayableAssetDicList[t.baseName].Add(_.Result[i]);
                                    names.Add(_.Result[i].name);
                                }
                            }
                            //loadedPlayableAssetDic.Add(assetName, _.Result);
                            TimelineDropDown.AddOptions(names);

                        }
                    };
                 
                }
            }
            else
            {
                if (!Directory.Exists("Assets/DMM4/TimelineEffectProduction/TimelineDatas/" + t.baseName))
                {
                    return;
                }
                string[] files = Directory.GetFiles("Assets/DMM4/TimelineEffectProduction/TimelineDatas/" + t.baseName, "*.playable");

                foreach (string s in files)
                {
                    var ft = s.Replace("Assets/DMM4/TimelineEffectProduction/TimelineDatas/" + t.baseName + "\\", "");
                    list.Add(ft);
                }
                TimelineDropDown.AddOptions(list);
            }


        }

     
    }
    public void SkinListUpdate(int index)
    {
        if (TargetDropDown.options.Count > 0)
        {
            var a = TargetDropDown.options[index].text;
            var t = datas.Find(_ => _.name == a);
            var asset = t.obj.GetComponent<SkeletonAnimation>().skeletonDataAsset;
            var state = asset.GetAnimationStateData();
            var skins = state.SkeletonData.Skins;
            List<string> astr = new List<string>();
            foreach (var skin in skins)
            {
                astr.Add(skin.Name);
            }
            SkinDropDown.ClearOptions();
            SkinDropDown.AddOptions(astr);
        }


    }

    
    public void SetSkin()
    {
        if(TargetDropDown.options.Count == 0)
        {
            return;
        }
        var a = TargetDropDown.options[TargetDropDown.value].text;
        var b = SkinDropDown.options[SkinDropDown.value].text;
        var t = datas.Find(_ => _.name == a);
        t.obj.GetComponent<SkeletonAnimation>().skeleton.SetSkin(b);
        t.obj.GetComponent<SkeletonAnimation>().skeleton.SetSlotsToSetupPose();
    }
    public void Action()
    {





        if (TargetDropDown.options.Count > 0)
        {
            var targetname = TargetDropDown.options[TargetDropDown.value].text;
            var actionname = ActionDropDown.options[ActionDropDown.value].text;

            var t = datas.Find(_ => _.name == targetname);

           var anim = t.obj.GetComponent<SpineController>();
            if(useSpineData.isOn)
            {
                anim.PlayAnimationUseData(SpineController.mainTrackIndex, actionname, LoopToggle.isOn);
            }
            else
            {
                anim.PlayAnimation(SpineController.mainTrackIndex, actionname, LoopToggle.isOn);
            }
        }
    }

    public void TimelineAction()
    {


        //対象キャラ取得　変更時に保存でいいかも
        if (CurrentTarget == null)
        {
            return;
        }

        TimelineManager.TimelineAllocation timelineAllocation = new TimelineManager.TimelineAllocation();
        timelineAllocation.baseObj = CurrentTarget.obj;
        //対象Timeline取得
        TimelineAsset timelineAsset = null;
        if (TimelineDropDown.options.Count > 0)
        {
            var a = TimelineDropDown.options[TimelineDropDown.value].text;

            //エディタ外可能にするところ
            if (LocalAddressable)
            {
                if (TimelineManager.loadedPlayableAssetDicList != null && TimelineManager.loadedPlayableAssetDicList.ContainsKey(CurrentTarget.baseName))
                {
                    timelineAsset = (TimelineAsset)TimelineManager.loadedPlayableAssetDicList[CurrentTarget.baseName].Find((_) => _.name == a);
                }
            }
            else
            {
#if UNITY_EDITOR
                timelineAsset = (TimelineAsset)AssetDatabase.LoadAssetAtPath("Assets/DMM4/TimelineEffectProduction/TimelineDatas/" + CurrentTarget.baseName + "/" + a, typeof(TimelineAsset));
#endif
            }
        }
        if(timelineAsset == null)
        {
            return;
        }

        //敵判定

        //自分を除く設定などを追加する必要がある
        if (CurrentTarget.pos.Contains("自陣"))
        {
            //情報設定←これが大変　UIどうしよう
            //とりあえず敵全員投下
            timelineAllocation.targetObjs = TargetChange ? heros : enemys;
            timelineAllocation.isEnemy = false;

        }
        else
        {
            //情報設定←これが大変　UIどうしよう
            //とりあえず敵全員投下
            timelineAllocation.targetObjs = TargetChange ? enemys : heros;
            timelineAllocation.isEnemy = true;
        }
        List<GameObject> objs = new List<GameObject>();
        foreach (var obj in TargetGridSelectObjs)
        {
            if (obj.GetComponent<Toggle>().isOn)
            {
                var name = obj.name;
                if (name.Contains("自陣"))
                {
                    var pos = gridSystem.heroGridRoot.transform.GetChild(int.Parse(name.Remove(0, 2)));
                    objs.Add(pos.gameObject);
                }
                else
                {
                    var pos = gridSystem.enemyGridRoot.transform.GetChild(int.Parse(name.Remove(0, 2)));
                    objs.Add(pos.gameObject);
                }
            }
        }

        timelineAllocation.Grids = objs;


        timelineAllocation.Reactions = new List<System.Action>();

        //対象とリアクションは別
        //foreach (var obj in timelineAllocation.targetObjs)
        //{
        //    timelineAllocation.Reactions.Add(()=>DebugDamageReaction(obj));
        //}
        
        
        //タイムライン上で動作させたいやつ
        timelineAllocation.Reactions = GetReaction( reactioniType, reactionTarget, timelineAllocation.baseObj, timelineAllocation.isEnemy);

        foreach (var act in GetReaction(beforReactioniType, beforReactionTarget, timelineAllocation.baseObj, timelineAllocation.isEnemy))
        {
            act?.Invoke();
        }


        TimelineActionButton.interactable = false;
        TimelineManager.OnPlayTimeline(timelineAsset, timelineAllocation, ()=> {
            TimelineActionButton.interactable = true;
            foreach (var act in GetReaction(afterReactioniType, afterReactionTarget, timelineAllocation.baseObj, timelineAllocation.isEnemy))
            {
                act?.Invoke();
            }

        });

    }

    public List<Action> GetReaction(ReactioniType reactioniType, ReactionTarget reactionTarget, GameObject mine, bool isEnemy)
    {

        List<GameObject> targets = new List<GameObject>();
        List<Action> actions = new List<Action>();
        switch (reactionTarget)
        {
            case ReactionTarget.ALL_ENEMY:
                targets = isEnemy ? heros : enemys;
                break;
            case ReactionTarget.ALL_HERO:
                targets = isEnemy ? enemys : heros;
                break;
            case ReactionTarget.MINE:
                targets.Add(mine);
                break;
        }
        foreach (var target in targets)
        {
            switch (reactioniType)
            {
                case ReactioniType.NONE:
                    break;
                case ReactioniType.DAMAGE:
                    actions.Add(() => { DebugDamageReaction(target); });
                    break;
                case ReactioniType.HEAL:
                    actions.Add(() => { DebugHealReaction(target); });
                    break;
                case ReactioniType.BUFF:
                    actions.Add(() => { DebugBuffReaction(target); });
                    break;
                case ReactioniType.DEBUFF:
                    actions.Add(() => { DebugDebuffReaction(target); });
                    break;
            }
        }

        return actions;
    }

    //ダメージがあるスキルの場合使用
    public void DebugDamageReaction(GameObject target)
    {
        var obj = Instantiate(damageUI);
        obj.gameObject.SetActive(true);
        obj.Play(target, 1234);
    }
    public void DebugHealReaction(GameObject target)
    {
        var obj = Instantiate(damageUI);
        obj.gameObject.SetActive(true);
        obj.Play(target, 1234);
    }
    public void DebugBuffReaction(GameObject target)
    {
        //var obj = Instantiate(damageUI);
        //obj.gameObject.SetActive(true);
        //obj.Play(target, 1234);
        //とりあえずバフ感のあるエフェクトを出す
        var obj = Instantiate(BuffEffect, target.transform);
    }
    public void DebugDebuffReaction(GameObject target)
    {
        //var obj = Instantiate(damageUI);
        //obj.gameObject.SetActive(true);
        //obj.Play(target, 1234);
        //とりあえずデバフ感のあるエフェクトを出す
        
        var obj = Instantiate(DebuffEffect, target.transform);
    }
    public void AfterReaction(GameObject target)
    {
        var obj = Instantiate(damageUI);
        obj.gameObject.SetActive(true);
        obj.Play(target, 1234);
    }
    public void BeforeReaction(GameObject target)
    {
        var obj = Instantiate(damageUI);
        obj.gameObject.SetActive(true);
        obj.Play(target, 1234);
    }
    public void Reset()
    {
        for(int i = 0; i < enemys.Count; i++)
        {
            Destroy(enemys[i]);
        }
        enemys.Clear();
        for (int i = 0; i < heros.Count; i++)
        {
            Destroy(heros[i]);
        }
        heros.Clear();

        datas.Clear();
        TargetDropDown.ClearOptions();
    }

    public void UIDisplay()
    {
        UIRoot.SetActive(!UIRoot.activeSelf);
    }

    //ボタンからのはとりあえず相手全部に
    public void Damage()
    {
        if(enemys.Count == 0)
        {
            return;
        }
        foreach(var e in enemys)
        {
            var obj = Instantiate(damageUI);
            obj.gameObject.SetActive(true);
            obj.Play(e, 1234);
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(TimelineDebugMenu))]//拡張するクラスを指定
public class TimelineDebugMenuEditor : Editor
{
    DefaultAsset searchFolder = null;
    public override void OnInspectorGUI()
    {
        var timelineDebugMenu = target as TimelineDebugMenu;
        base.OnInspectorGUI();
        // 検索するフォルダ.
        this.searchFolder = (DefaultAsset)EditorGUILayout.ObjectField("検索フォルダ", this.searchFolder, typeof(DefaultAsset), true);
        if (this.searchFolder != null)
        {
            string path = AssetDatabase.GetAssetOrScenePath(this.searchFolder);
            string[] folderList = path.Split('/');
            var folderName = folderList[folderList.Length - 1];
            if (folderName.Contains("."))
            {
                this.searchFolder = null;
                return;
            }
            string[] files = Directory.GetFiles(path, "*.prefab");
            List<string> fileNames = new List<string>();
            List<string> pathNames = new List<string>();
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var folderguid = AssetDatabase.AssetPathToGUID(path);
            var sub = settings.FindAssetEntry(folderguid);
            foreach (string s in files)
            {
                var ft = s.Replace(path + "\\", "");
                fileNames.Add(ft);

                var guid = AssetDatabase.AssetPathToGUID(s);

                var entry = settings.FindAssetEntry(guid);
                if(entry == null)
                {
                    entry = sub.SubAssets.Find(_ => _.guid == guid);
                }
                pathNames.Add(entry.address);
            }
            timelineDebugMenu.effectList.effectDatas.Add(new TimelineDebugMenu.EffectData()
            {
                name = folderName,
                list = fileNames,
                paths = pathNames
            });
            this.searchFolder = null;

            if (EditorGUI.EndChangeCheck())
                serializedObject.ApplyModifiedProperties();
        }
    }
    
}
#endif