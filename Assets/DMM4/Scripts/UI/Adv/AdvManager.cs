using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdvManager : MonoBehaviour
{

    public void ButtonSceneMain()
    {
        ScreenCanvasManager.Instance.ChangeScene(ScreenCanvasManager.SCENE_NAME_MAIN);
    }

}
