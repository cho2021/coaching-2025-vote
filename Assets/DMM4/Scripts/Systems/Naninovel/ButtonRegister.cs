using Naninovel;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonRegister : MonoBehaviour, IPointerClickHandler
{
    public StringParameter scripteName;
    public void OnPointerClick(PointerEventData eventData)
    {
        StartNani();
    }

    async UniTask StartNani()
    {
        if(scripteName is null || !scripteName.HasValue) return;
        await NaninovelManager.Instance.StartEngine();
        await NaninovelManager.Instance.StartADV(scripteName);
    }
}
