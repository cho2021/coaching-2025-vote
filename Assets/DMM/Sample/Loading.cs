using UnityEngine;


namespace DMM.Unity.Sample
{
    /// <summary>
    /// サンプルシーンのローディングインジケータ用
    /// </summary>
    public class Loading : MonoBehaviour
    {
        void Update()
        {
            transform.Rotate(new Vector3(0f, 0f, -10f));
        }
    }
}