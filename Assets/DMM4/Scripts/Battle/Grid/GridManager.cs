using UnityEngine;
using System.Collections.Generic;
using static BattleInfo;
using CodeStage.AntiCheat.ObscuredTypes;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }
    public GameObject enemyGridRoot;
    public GameObject heroGridRoot;
    public GameObject charaContainer;
    //grids infos
    private GameObject[,] enemyGrids;
    private Dictionary<Vector2Int,CharacterManager> enemyGridsInfo;
    private GameObject[,] heroGrids;
    private Dictionary<Vector2Int,CharacterManager> heroGridsInfo;
    private List<GameObject> allGrids;
    private Color32 cacheColor;
    private int height;
    private int width;

    // Start is called before the first frame update
    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;

        height = BattleInfo.gridHeight;
        width = BattleInfo.gridWidth;
        heroGrids = new GameObject[width,height];
        enemyGrids = new GameObject[width,height];
        heroGridsInfo = new Dictionary<Vector2Int,CharacterManager>();
        enemyGridsInfo = new Dictionary<Vector2Int,CharacterManager>();
        allGrids = new List<GameObject>();

        InitializeGrids(heroGridRoot,ref heroGrids);
        InitializeGrids(enemyGridRoot,ref enemyGrids);
        
    }

    void InitializeGrids(GameObject rootGameobj,ref GameObject[,] gameGrid){
        for(int y = 0; y < height; y++){
             for(int x = 0; x < width; x++){
                 gameGrid[x,y] = rootGameobj.transform.Find(x.ToString()+y.ToString()).gameObject;
                 allGrids.Add(gameGrid[x,y]);
             }
        }
    }

    public void SetCharacter(GameObject chara, bool isHero,Vector2Int position){
        if(position.x <= width && position.y <= height){
            if(isHero){
                chara.transform.position = heroGrids[position.x,position.y].transform.position + new Vector3(0,0,-1f);
                //メモ　村上　キャラの向き対応は別でする予定　いったん消す　デモ対応
                //chara.transform.eulerAngles =  new Vector3(
                //    chara.transform.eulerAngles.x,
                //    chara.transform.eulerAngles.y + 180,
                //    chara.transform.eulerAngles.z);
                heroGridsInfo.Add(position,chara.GetComponent<CharacterManager>());
                heroGrids[position.x,position.y].GetComponent<GridCell>().IsOccupied = true;
            }
            else{
                chara.transform.position = enemyGrids[position.x,position.y].transform.position + new Vector3(0,0,-1f);
                chara.transform.eulerAngles =  new Vector3(
                    chara.transform.eulerAngles.x,
                    chara.transform.eulerAngles.y,
                    chara.transform.eulerAngles.z);
                enemyGridsInfo.Add(position,chara.GetComponent<CharacterManager>());
                enemyGrids[position.x,position.y].GetComponent<GridCell>().IsOccupied = true;
            }
            chara.transform.parent = charaContainer.transform;
        }
    }

    public bool IsGridCellLegal(Vector2Int pos){
        if((pos.x>=0 && pos.x<= BattleInfo.gridWidth-1)&&(pos.y>=0 && pos.y<= BattleInfo.gridWidth-1)) return true;
        return false;
    }

    public void SetMarkGrid(GameObject grid){
        grid.GetComponent<SpriteRenderer>().color = BattleInfo.MarkGridColor;
    }

    public void HideAllGrids(){
        for(int i=0;i<allGrids.Count;i++){
            if(allGrids[i].activeSelf) allGrids[i].SetActive(false);
        }
    }

    public void ShowAndResetAllGrids(){
        for(int i=0;i<allGrids.Count;i++){
            if(!allGrids[i].activeSelf) allGrids[i].SetActive(true);
            var tmp_color = allGrids[i].GetComponent<SpriteRenderer>().color;
            if(!CheckColor(tmp_color, BattleInfo.DefaultGridColor)) 
                allGrids[i].GetComponent<SpriteRenderer>().color = BattleInfo.DefaultGridColor;
        }
    }

    public bool CheckColor(Color me, Color other)
    {
        return me.r == other.r && me.g == other.g && me.b == other.b && me.a == other.a;
    }

    public Dictionary<Vector2Int,CharacterManager> GetGirdCharaInfos(CharacterManager _chara){
        switch (_chara.BaseProp.charaType)
        {
            case CharaType.HERO:
                return heroGridsInfo;
            case CharaType.ENEMY:
                return enemyGridsInfo;
            default:
                return null;
        }
    }

    public Dictionary<Vector2Int,CharacterManager> GetGirdCharaInfos(SkillSetSO _ability){
        switch (_ability.MainActionTargetType)
        {
            case (int)TargetType.HERO:
                return heroGridsInfo;
            case (int)TargetType.ENEMY:
                return enemyGridsInfo;
            default:
                return heroGridsInfo;
        }
    }

    public GameObject[,] GetGrids(CharacterManager _chara){
        switch (_chara.BaseProp.charaType)
        {
            case CharaType.HERO:
                return heroGrids;
            case CharaType.ENEMY:
                return enemyGrids;
            default:
                return null;
        }
    }

    public GameObject[,] GetGrids(SkillSetSO _ability){
        switch (_ability.MainActionTargetType)
        {
            case (int)TargetType.HERO:
                 return heroGrids;
            case (int)TargetType.ENEMY:
                return enemyGrids;
            default:
                return heroGrids;
        }
    }

    public CharacterManager GetCharaByTargetCoord(CharacterManager _chara, Vector2Int pos){
        var tmp = GetGirdCharaInfos(_chara);
        if(tmp.ContainsKey(pos)) return tmp[pos];
        return null;
    }

    public Dictionary<Vector2Int,CharacterManager> GetEnemyInfo(CharacterManager _chara){
        switch (_chara.BaseProp.charaType)
        {
            case CharaType.HERO:
                return enemyGridsInfo;
            case CharaType.ENEMY:
                return heroGridsInfo;
            default:
                return null;
        }
    }



    //create grids(deprecated)
    // private void CreatGrid(GameObject rootGameobj, ref GameObject[,] gameGrid, Vector3 offSet){
    //     if(girdCellPrefab == null){
    //         Debug.LogError("No cell assigned");
    //         return;
    //     }
    //     gameGrid = new GameObject[width,height];
    //     for(int y = 0; y < height; y++){
    //         for(int x = 0; x < width; x++){
    //             gameGrid[x,y] = Instantiate(girdCellPrefab, new Vector3(x * gridSpaceSize, 0, y * gridSpaceSize) + offSet,Quaternion.identity);
    //             var itemGrid = gameGrid[x,y].GetComponent<GridCell>();
    //             itemGrid.SetPosition(x,y);
    //             if(!cacheColor.Equals(gameGrid)) cacheColor = itemGrid.platform.GetComponent<Renderer>().material.color;
    //             gameGrid[x,y].transform.parent = rootGameobj.transform;
    //             gameGrid[x,y].gameObject.name = (x).ToString() + (y).ToString();
    //             allGrids.Add(gameGrid[x,y]);
    //         }
    //     }
    // }

    // return grid coord by type int
    public ObscuredVector2Int GetGridCoordByPos(int pos)
    {
        switch (pos)
        {
            case 1:
                return new ObscuredVector2Int(0, 0);
            case 2:
                return new ObscuredVector2Int(1, 0);
            case 3:
                return new ObscuredVector2Int(1, -1);
            case 4:
                return new ObscuredVector2Int(0, -1);
            case 5:
                return new ObscuredVector2Int(-1, -1);
            case 6:
                return new ObscuredVector2Int(-1, 0);
            case 7:
                return new ObscuredVector2Int(-1, 1);
            case 8:
                return new ObscuredVector2Int(0, 1);
            case 9:
                return new ObscuredVector2Int(1, 1);
            case 10:
                return new ObscuredVector2Int(2, 1);
            case 11:
                return new ObscuredVector2Int(2, 0);
            case 12:
                return new ObscuredVector2Int(2, -1);
            case 13:
                return new ObscuredVector2Int(2, -2);
            case 14:
                return new ObscuredVector2Int(1, -2);
            case 15:
                return new ObscuredVector2Int(0, -2);
            case 16:
                return new ObscuredVector2Int(-1, -2);
            case 17:
                return new ObscuredVector2Int(-2, -2);
            case 18:
                return new ObscuredVector2Int(-2, -1);
            case 19:
                return new ObscuredVector2Int(-2, 0);
            case 20:
                return new ObscuredVector2Int(-2, 1);
            case 21:
                return new ObscuredVector2Int(-2, 2);
            case 22:
                return new ObscuredVector2Int(-1, 2);
            case 23:
                return new ObscuredVector2Int(0, 2);
            case 24:
                return new ObscuredVector2Int(1, 2);
            case 25:
                return new ObscuredVector2Int(2, 2);
            default:
                return new ObscuredVector2Int(99, 99);
        }
    }

    public ObscuredInt GetTauntByPos(ObscuredShort pos)
    {
        switch (pos)
        {
            case 25:
            case 10:
            case 11:
            case 12:
            case 13:
                return 5;
            case 24:
            case 9:
            case 2:
            case 3:
            case 14:
                return 4;
            case 23:
            case 8:
            case 1:
            case 4:
            case 15:
                return 3;
            case 22:
            case 7:
            case 6:
            case 5:
            case 16:
                return 2;
            case 21:
            case 20:
            case 19:
            case 18:
            case 17:
                return 1;
            default:
                return 0;
        }
    }

    public ObscuredShort GetTauntByCoord(ObscuredVector2Int coord)
    {
        switch (coord.x)
        {
            case 2:
                return 5;
            case 1:
                return 4;
            case 0:
                return 3;
            case -1:
                return 2;
            case -2:
                return 1;
            default:
                return 0;
        }
    }
}
