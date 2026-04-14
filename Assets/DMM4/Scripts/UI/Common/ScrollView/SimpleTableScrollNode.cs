using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class SimpleTableScrollNode : TableScrollNodeBase
{

    //見た目に必要なものを用意
    [SerializeField]
    Text name = null;

    /// <summary>
    /// 映る際に見た目反映
    /// </summary>
    public override void onShow(int itemIndex)
    {
        Type type = table[itemIndex].GetType();
        FieldInfo[] fields = type.GetFields();
        int cnt = 0;
        foreach (FieldInfo f in fields)
        {
            switch (f.Name) {
                case "name":
                    name.text = f.GetValue(table[itemIndex]).ToString();
                    break;
            }
        }
    }

}
