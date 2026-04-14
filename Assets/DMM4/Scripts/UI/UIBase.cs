using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIBase : MonoBehaviour
{
    public GameObject root;
    public bool hideOnAwake;
    public UnityEvent eventShow;
    public UnityEvent eventHide;
    private bool isAwaken;

    protected virtual void Awake(){
        if (isAwaken) return;
        isAwaken = true;
        ValidateRoot();
        if(hideOnAwake){
            Hide();
        }
        else{
            Show();
        }
    }

    public void ValidateRoot(){
        if(root == null) root = gameObject;
    }

    public virtual void Show(){
        isAwaken = true;
        ValidateRoot();
        root.SetActive(true);
        eventShow.Invoke();
    }

    public virtual void Hide(){
        isAwaken = true;
        ValidateRoot();
        root.SetActive(false);
        eventHide.Invoke();
    }
    public virtual void HideToPool()
    {
        Hide();
        UIObjPool.Instance.RecycleToPool(gameObject);
    }

    public virtual void SetVisible(bool isVisible){
        if(isVisible&&!IsVisible()) Show();
        if(!isVisible&&IsVisible()) Hide();
    }

    public virtual bool IsVisible(){
        ValidateRoot();
        return root.activeSelf;
    }
    
    public void SetEnableGraphics(bool isEnable){
        var graphics = GetComponentsInChildren<Graphic>();
        foreach(var graphic in graphics){
            graphic.enabled = isEnable;
        }
    }

    public void SetGraphicsAlpha(float alpha){
        var graphics = GetComponentsInChildren<Graphic>();
        foreach (var garphic in graphics)
        {
            var _color = new Color(garphic.color.r,garphic.color.g,garphic.color.b,alpha);
            garphic.color = _color;
        }
    }

    public void DestoryAllChild(Transform rootTransform){
        foreach(Transform child in rootTransform){
            GameObject.Destroy(child.gameObject);
        }
    }

    public void Initialize(){

    }
}
