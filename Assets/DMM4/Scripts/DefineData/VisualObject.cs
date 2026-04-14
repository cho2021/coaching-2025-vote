using UnityEngine;

public class VisualObject
{
    public GameObject obj;
    public bool autoDestory = true;
    public float duration = 1.5f;

    public void Spawn(Vector3 pos) { Spawn(pos, Quaternion.identity); }
    public void Spawn(Vector3 pos, Quaternion rot) {
        if (obj == null) return;
        if (!autoDestory)
        {
            GameObject.Instantiate(obj, pos, rot);
            return;
        }
        else
        {
            GameObject go = GameObject.Instantiate(obj, pos, rot);
            GameObject.Destroy(go, duration);
        }
    }

    public VisualObject Clone()
    {
        VisualObject vo = new VisualObject();
        vo.obj = obj;
        vo.autoDestory = autoDestory;
        vo.duration = duration;
        return vo;
    }
}
