using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TapEffectController : MonoBehaviour
{
    [SerializeField] ParticleSystem tapEffect;              // タップエフェクト
    [SerializeField] Camera _camera;                        // カメラの座標

    private void Start()
    {
        if (tapEffect != null)
        {
            tapEffect.transform.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }
        if (Input.GetMouseButtonDown(0) && tapEffect != null)
        {
            // マウスのワールド座標までパーティクルを移動し、パーティクルエフェクトを1つ生成する
            var pos = _camera.ScreenToWorldPoint(Input.mousePosition + _camera.transform.forward * 10);
            //Vector3 new_pos = new Vector3(pos.x, pos.y, tapEffect.transform.position.z);
            pos.z = 500f;
            tapEffect.transform.position = pos;
            tapEffect.Emit(20);

            //DebugTool.Log("TapEffectController " + pos);
        }
    }
}
