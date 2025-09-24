using System;
using System.Collections;
using Hdjsnsi.GPUInstancer;
using UnityEngine;

public class GPUPrefab : MonoBehaviour
{
    // Event này gọi trên toàn cõi Prototype VD: 10 protottype khi trigger event sẽ call 10 lần dù có đúng Instance hay ko
    // public static event Action<Transform,int,bool> OnRendering; 

    private GameObject prototypePrefab;
    private bool SafeTime;
    public void SetPrefabPrototype(GameObject prefab)
    {
        prototypePrefab = prefab;
    }
    void Start()
    {
        SafeTime = false;
        StartCoroutine(WaitForInstantiate(.5f));
    }
    IEnumerator WaitForInstantiate(float time)
    {
        yield return new WaitForSeconds(time);
        SafeTime = true;
    }
    void OnEnable()
    {
        if (SafeTime)
            GPUManager.OnRenderingEvent(prototypePrefab, this.transform, true);
            // OnRendering?.Invoke(this.transform,PrefabHashCode,true);
    }

    void OnDisable()
    {
        if (SafeTime)
            GPUManager.OnRenderingEvent(prototypePrefab, this.transform, false);
            // OnRendering?.Invoke(this.transform,PrefabHashCode,false);
    }
}
