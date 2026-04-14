using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

namespace DMM.Unity
{
/// <summary>
/// [Obsolete]旧APIのタッチに関するスクリプト
/// </summary>
[Obsolete]
public class TouchScript : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    /// <summary>
    /// タッチ開始位置
    /// </summary>
    private Vector3 touchStartPoint;
    /// <summary>
    /// タッチ終了位置
    /// </summary>
    private Vector3 touchEndPoint;
    /// <summary>
    /// フリック判定中フラグ
    /// </summary>
    private bool isFlick = false;
    /// <summary>
    /// メニュー表示中フラグ
    /// </summary>
    private bool isShowMenu = false;
    /// <summary>
    /// フリック判定時間
    /// </summary>
    private float flickTime = 0.3f;
    /// <summary>
    /// フリック判定開始位置
    /// </summary>
    private FlickPosition flickPosition = FlickPosition.Left;

    void Update()
    {

        // タッチ開始
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (!isFlickEnable())
            {
                return;
            }

            touchStartPoint = new Vector3(Input.mousePosition.x,
                                          Input.mousePosition.y,
                                          Input.mousePosition.z);
            //特定領域かメニューが出てる時フリックを許容する
            if (isFlickField() || isShowMenu)
            {
                isFlick = true;
                Invoke("FlickOff", flickTime);
            }
        }

        if (Input.GetKey(KeyCode.Mouse0))
        {
            // 押し続けている間の処理 ※ドラッグを使うならここに記述
        }

        // タッチ終了
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            //フリック判定時間内に指が離れた場合
            if (isFlick)
            {
                if (animator == null)
                {
                    // Containerオブジェクトを取得して、そこからAnimatorコンポーネントを取得する。
                    GameObject container = GameObject.Find("Container");
                    animator = container.GetComponent<Animator>();
                }

                touchEndPoint = new Vector3(Input.mousePosition.x,
                                              Input.mousePosition.y,
                                              Input.mousePosition.z);
                float directionX = touchEndPoint.x - touchStartPoint.x;
                float directionY = touchEndPoint.y - touchStartPoint.y;
                if (Mathf.Abs(directionY) < Mathf.Abs(directionX))
                {
                    if (flickPosition == FlickPosition.Left)
                    {
                        if (0 < directionX)
                        {
                            isShowMenu = true;
                            animator.SetBool("isCenter", true);
                        }
                        if (0 > directionX)
                        {
                            isShowMenu = false;
                            animator.SetBool("isCenter", false);
                        }
                    }
                    else if (flickPosition == FlickPosition.Right)
                    {
                        if (0 < directionX)
                        {
                            isShowMenu = false;
                            animator.SetBool("isCenter", false);
                        }
                        if (0 > directionX)
                        {
                            isShowMenu = true;
                            animator.SetBool("isCenter", true);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// フリック判定終了処理
    /// </summary>
    private void FlickOff()
    {
        isFlick = false;
    }

    /// <summary>
    /// フリック受付範囲判定
    /// </summary>
    /// <returns><c>true</c>, if flick field was ised, <c>false</c> otherwise.</returns>
    private bool isFlickField()
    {

        // フリック受付範囲を指定
        float flickRange = 40;

        if (flickPosition == FlickPosition.Left)
        {
            // Left ver.
            if (touchStartPoint.x <= flickRange)
            {
                return true;
            }
        }
        else
        {
            // Right ver.
            if (touchStartPoint.x >= (Screen.width - flickRange))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// フリック有効無効判定
    /// </summary>
    /// <returns><c>true</c>フリック有効<c>false</c>フリック無効</returns>
    private bool isFlickEnable()
    {
        // MenuIconがある(有効)かどうかの判定
        if ((GameObject.Find("MenuButton") == null))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// メニュー配置位置を設定
    /// </summary>
    /// <param name="pos">メニュー配置位置(FlickPosition.LEFT or FlickPosition.RIGHT)</param>
    public void setFlickPosition(FlickPosition pos)
    {
        this.flickPosition = pos;
    }
}

/// <summary>
/// ナビゲーションドロワー配置位置(フリック開始可能位置)
/// </summary>
public enum FlickPosition
{
    /// <summary>
    /// 左側
    /// </summary>
    Left = 1,
    /// <summary>
    /// 右側
    /// </summary>
    Right = 2
}
}
