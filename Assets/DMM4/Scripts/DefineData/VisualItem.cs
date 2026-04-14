using UnityEngine;

public class VisualItem
{
    public int ID = -1;
    public string name;
    public Sprite icon;

    public VisualItem(int id = -1, string n = "", Sprite ic = null)
    {
        ID = id; name = n; icon = ic;
    }
}