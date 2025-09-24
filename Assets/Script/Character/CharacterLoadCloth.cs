using System;
using System.Linq;
using UnityEngine;

public class CharacterLoadCloth : MonoBehaviour
{
    public ClothCategory[] m_cloths;
    public GameObject[] Helmet;
    public GameObject[] GenderObject;
    public ChangeClothes changeClothes;
    public WeaponSlot[] weaponSlots;
    public RuntimeAnimatorController[] animatorControllers;
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        SetUpClothCategory();
        changeClothes = FindAnyObjectByType<ChangeClothes>(FindObjectsInactive.Include);
        CurrentIndex();
        weaponSlots = GetComponentsInChildren<WeaponSlot>(true);
    }


    public void ChangeClothUI()
    {
        CurrentIndex();
        for (int i = 0; i < changeClothes.m_category.Length; i++)
        {
            changeClothes.m_category[i].currentIndex = m_cloths[i].currentIndex;
        }
        changeClothes.ApplyFromPlayer();
        changeClothes.animator.runtimeAnimatorController = this.animator.runtimeAnimatorController;
        SetWeapon();
        changeClothes.ChangeWeapon(0);

    }
    void SetUpClothCategory()
    {
        Transform[] transforms = GetComponentsInChildren<Transform>(true);
        for (int x = 0; x < m_cloths.Length; x++)
        {
            for (int i = 0; i < m_cloths[x].GenderObject.Length; i++)
            {
                m_cloths[x].nameReference[i] = m_cloths[x].GenderObject[i].name;

                foreach (var tran in transforms)
                {
                    if (tran.gameObject.name == m_cloths[x].nameReference[i])
                    {
                        m_cloths[x].GenderObject[i] = tran.gameObject;
                        break;
                    }
                }
            }
        }
    }

    void CurrentIndex()
    {
        for (int i = 0; i < m_cloths.Length; i++)
        {
            foreach (Transform child in m_cloths[i].GenderObject[0].transform)
            {
                if (child.gameObject.activeSelf)
                {

                    m_cloths[i].currentIndex = child.GetSiblingIndex();
                }

            }
        }
    }

    void SetWeapon()
    {
        int index = weaponSlots.Where(t => t.gameObject.activeSelf).FirstOrDefault().gameObject.transform.GetSiblingIndex();
        for (int i = 0; i < changeClothes.weaponSlots.Length; i++)
        {
            if (i == index)
            {
                changeClothes.weaponSlots[i].gameObject.SetActive(true);
                changeClothes.animator.runtimeAnimatorController = changeClothes.runtimeAnimatorControllers[index];
            }
            else
            {
                changeClothes.weaponSlots[i].gameObject.SetActive(false);
            }
            
        }
    }
}
