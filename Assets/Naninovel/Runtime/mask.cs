using System;
using UnityEngine;

namespace Naninovel
{
    /// <summary>
    /// Tutorial Mask.
    /// pos:x,y
    /// anchor:
    ///     TopLeft,TopCenter,TopRight,
    ///     MiddleLeft,MiddleCenter,MiddleRight,
    ///     BottomLeft,BottonCenter,BottomRight,BottomStretch,
    ///     VertStretchLeft,VertStretchRight,VertStretchCenter,
    ///     HorStretchTop,HorStretchMiddle,HorStretchBottom,
    ///     StretchAll
    /// preset:int
    /// </summary>
    [CommandAlias("mask")]
    public class mask : Command
    {
        [ParameterAlias("pos")]
        public DecimalListParameter Position;

        [ParameterAlias("size")]
        public DecimalListParameter Size;

        [ParameterAlias("anchor")]
        public StringListParameter Anchor;

        [ParameterAlias("preset")]
        public IntegerListParameter Preset;

        public override UniTask ExecuteAsync(AsyncToken asyncToken = default)
        {
            //PositionもPresetも無い場合は消す
            if (!Assigned(Position) && !Assigned(Preset))
            {
                Debug.Log($"mask remove");
                TutorialMask.TutorialMask.Instance.Hide();
                return UniTask.CompletedTask;
            }


            //Preset表示
            if (Assigned(Preset))
            {
                Debug.Log($"mask Preset:{Preset}");
                TutorialMask.TutorialMask.Instance.Show(int.Parse(Preset.ToString()));
                return UniTask.CompletedTask;
            }


            //座標指定
            if (Assigned(Position))
            {
#if UNITY_EDITOR
                Debug.Log($"mask Position:{Position[0]},{Position[1]}");
                Debug.Log($"mask Size:{Size[0]},{Size[1]}");
                Debug.Log($"mask Anchor:{Anchor}");
#endif


                float pos_x = float.Parse(Position[0].ToString());
                float pos_y = float.Parse(Position[1].ToString());
                float size_x = float.Parse(Size[0].ToString());
                float size_y = float.Parse(Size[1].ToString());

                TutorialMask.AnchorPresets _TutorialAcvhor;
                string _anchor = "MiddleCenter";
                if (Assigned(Anchor))
                {
                    _anchor = Anchor.ToString();
                }
                if (Enum.TryParse(_anchor, out TutorialMask.AnchorPresets result))
                {
                    _TutorialAcvhor = result;
                }
                else
                {
                    _TutorialAcvhor = TutorialMask.AnchorPresets.MiddleCenter;
                }

                TutorialMask.TutorialMask.Instance.Show(_TutorialAcvhor, pos_x, pos_y, size_x, size_y);

            }




            return UniTask.CompletedTask;
        }
    }
}