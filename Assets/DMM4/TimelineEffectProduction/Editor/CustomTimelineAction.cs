using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShortcutManagement;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEditor.Timeline;
using UnityEditor;
using UnityEngine.Timeline;
using System.Linq;

/// <summary>
/// MenuEntryはクリップの場所での右クリックした場合のみ動く
/// </summary>
[MenuEntry("test")]
public class CustomTimelineAction : TimelineAction
{
    public override ActionValidity Validate(ActionContext context)
    {
        return ActionValidity.Valid;
    }

    public override bool Execute(ActionContext context)
    {
        Debug.Log("Test Action");

        List<TrackAsset> a =  context.tracks.ToList();
        //メニューを種類ごとに分けて出すのあり
        for (int i = 0; i < a.Count; i++)
        {
            switch (a[i])
            {
                case CinemachineControlTrack t:
                    TimelineGenerator.CameraControlClipDefault1(ref t);
                    TimelineGenerator.CameraControlClipDefault2(ref t);
                    break;
                case UiControlTrack t:
                    break;
                case SpineControlTrack t:
                    TimelineGenerator.SpineControlClipDefaultIdle(ref t);
                    TimelineGenerator.SpineControlClipDefaultAttack(ref t);
                    break;
                case SpineBoneControlTrack t:
                    break;
                case SoundControlTrack t:
                    //TimelineGenerator.so(ref t);
                    break;
                case ReactionControlTrack t:
                    TimelineGenerator.ReactionControlClipDefault(ref t);
                    break;
                case ObjectControlTrack t:
                    TimelineGenerator.ObjectControlClipMoveDefault(ref t);
                    TimelineGenerator.ObjectControlClipReturnDefault(ref t);
                    break;
                case LoopControlTrack t:
                    break;
                default:
                    break;
            }
        }


        return true;
    }









}

public class SimpleTrackAction : TimelineAction
{
    public override ActionValidity Validate(ActionContext context)
    {
        return ActionValidity.Valid;
    }

    public override bool Execute(ActionContext context)
    {
        Debug.Log("Test Action");
        return true;
    }
    //[TimelineShortcut("SampleTimelineAction", KeyCode.F1, ShortcutModifiers.Shift | ShortcutModifiers.Alt)]
    public static void HandleShortCut()
    {
        Invoker.InvokeWithSelected<SimpleTrackAction>();
    }

}