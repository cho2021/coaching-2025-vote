using UnityEngine;

public class GridCell : MonoBehaviour
{
    [SerializeField]
    private int posX;
    [SerializeField]
    private int posY;
    
    //save reference on this cell
     public CharacterManager CharacterStateMachine{get; private set;}
     public bool IsOccupied{get; set;}

    public Vector2Int GetPosition(){
        return new Vector2Int(posX,posY);
    }

    public void SetCharacter(CharacterManager character){
        CharacterStateMachine = character;
        IsOccupied = true;
    }

    public void RemoveCharacter(){
        CharacterStateMachine = null;
        IsOccupied = false;
    }
}
