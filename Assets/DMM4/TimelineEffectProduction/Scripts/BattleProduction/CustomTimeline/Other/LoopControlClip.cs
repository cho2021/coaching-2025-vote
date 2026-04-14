using System.Collections;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class LoopControlClip : BaseClip
{
    public LoopControlPlayableBehaviour template = new LoopControlPlayableBehaviour(); // パラメータ


    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<LoopControlPlayableBehaviour>.Create(graph, template);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(LoopControlClip))]
public class LoopControlClipEditor : Editor
{
    private bool _isOpen = true;

    public override void OnInspectorGUI()
    {
        //cast target
        var loopControlClip = target as LoopControlClip;


        //元のInspector部分を表示
        //base.OnInspectorGUI();


        //折りたたみUIを表示、現在開いているかを取得
        bool isOpen = EditorGUILayout.Foldout(_isOpen, ToUpper(nameof(loopControlClip.template)));

        _isOpen = isOpen;

        var template = loopControlClip.template;
        //開いている時はGUI追加
        if (isOpen)
        {
            using (new EditorGUILayout.VerticalScope())
            {
                EditorGUILayout.LabelField("ループタイプ", EditorStyles.boldLabel);
                loopControlClip.template.loopType = (LoopControlPlayableBehaviour.LoopType)EditorGUILayout.EnumPopup(
                            ToUpper(nameof(loopControlClip.template.loopType)),
                    loopControlClip.template.loopType);
                EditorGUILayout.Space();
                switch (loopControlClip.template.loopType)
                {
                    case LoopControlPlayableBehaviour.LoopType.Set:
                        using (new EditorGUILayout.VerticalScope())
                        {
                            EditorGUILayout.LabelField("ループ数", EditorStyles.boldLabel);
                            template.loopNum = EditorGUILayout.IntField(
                                ToUpper(nameof(template.loopNum)),
                                template.loopNum);
                        }
                        break;
                }
            }
        }
       
        if (EditorGUI.EndChangeCheck()) //End Array inspector dropped down
            serializedObject.ApplyModifiedProperties();
    }

    public static string ToUpper(string str, int no = 0)
    {
        if (no > str.Length)
        {
            return str;
        }

        var _array = str.ToCharArray();
        var up = char.ToUpper(_array[no]);
        _array[no] = up;
        return new string(_array);
    }

}//end inspectorclass
#endif