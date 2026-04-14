using System.Collections;
using UnityEngine;
using Cinemachine;
using System;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }
    //camera refrences
    public CinemachineBrain vmBrain;
    [SerializeField]private CinemachineVirtualCamera normalVM;
    [SerializeField]private CinemachineVirtualCamera commandVM;
    [SerializeField]private CinemachineVirtualCamera aimVM;
    public Action<bool> OnUserCommandStart;
    private int currentVMPriority;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;
    }

    void Start(){
        currentVMPriority = normalVM.Priority;
    }

    public void SwitchToCommandVM(bool isCommand){
        StartCoroutine(VMBlendCoroutine(isCommand));
    }

    IEnumerator VMBlendCoroutine(bool isCommand)
    {
        if(isCommand) SetCurrentVMToCommand();
        else SetCurrentVMToNormal();
        yield return null; yield return null;
        while (vmBrain.IsBlending) { yield return null;}
        OnUserCommandStart?.Invoke(isCommand);
    }

    public void SetCurrentVMToNormal(){
        normalVM.Priority += currentVMPriority;
        currentVMPriority = normalVM.Priority;
        
    }

    public void SetCurrentVMToCommand(){
        commandVM.Priority += currentVMPriority;
        currentVMPriority = commandVM.Priority;
    }
    
    public void SetCurrentVMToAim(Transform target){
        aimVM.LookAt = target;
        aimVM.Priority += currentVMPriority;
        currentVMPriority = aimVM.Priority;
    }
}
