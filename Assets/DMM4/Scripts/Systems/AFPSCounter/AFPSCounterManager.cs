using UnityEngine;
using CodeStage.AdvancedFPSCounter;

public class AFPSCounterManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AFPSCounter.AddToScene(false);
        AFPSCounter.Instance.CountersSpacing = 1;
    }
}
