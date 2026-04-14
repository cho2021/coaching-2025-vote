using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuWindowManager : CanvasManagerBase
{
    private const string object_name = "MenuWindow";
    private static GameObject _p = null;

    public static GameObject Instant()
    {
        _p = InstatntFront(object_name);
        return _p;
    }
    public static void show()
    {
        Instant().GetComponent<MenuWindowContent>().show();
    }

    public static void hide()
    {
        UIObjPool.Instance.RecycleToPool(_p);
    }

}
