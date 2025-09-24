using System;
using UnityEngine;

public class WeaponSlot : MonoBehaviour
{
    Collider m_col; 
    
    public Action<GameObject> Hit;
    void Awake()
    {
        m_col = GetComponent<Collider>();
    
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        // Hit.Invoke();
    }
    void OnTriggerEnter(Collider other)
    {
        Hit?.Invoke(other.gameObject);
    }
    public void SetCollider(bool isOn)
    {
        m_col.enabled = isOn;
    }
}
