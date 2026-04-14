using UnityEngine;

[CreateAssetMenu(fileName ="ResourceList",menuName ="Base/Spine/ResourceList")]
public class ResourceList : ScriptableObject
{
    public GameObject[] spinePrefabList;
    public BaseBuffSO[] buffList;
}
