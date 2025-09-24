using System;
using System.Collections.Generic;
using System.Linq;
using Hdjsnsi.StateMachine.Sample.Character;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeClothes : MonoBehaviour
{
    public RuntimeAnimatorController[] runtimeAnimatorControllers;
    public WeaponSlot[] weaponSlots;
    public Gender gender;
    //ID: Face, Helmet, Eyebrows, Torso, UpperRight, UpperLeft, LowerRight, LowerLeft, HandRight, HandLeft, Hips, LegRight, LegLeft
    public ClothCategory[] m_category;
    public GameObject[] GenderObject;
    public GameObject InventoryUI;
    public Button OnOffHelmet;
    public Button OnChangeGender;
    public Button OnRandomCloth;
    public Button OnApplyCloth;
    public Camera playerCam;
    public Camera inventoryCam;
    private bool IsHelmetOn;
    private ClothCategory helmet;
    private CharacterLoadCloth loadCloth;
    public Animator animator;
    public TextMeshProUGUI weaponCount;
    void Awake()
    {
        loadCloth = FindAnyObjectByType<CharacterLoadCloth>();
        IsHelmetOn = true;
        SetupCategory();
        helmet = m_category.Where(x => x.name == "Helmet").FirstOrDefault();
        SetUpClothCategory();
        animator = GetComponent<Animator>();
        weaponSlots = GetComponentsInChildren<WeaponSlot>(true);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // CameraOnInventory(true);
        UpdateAllCounters();
        OnOffHelmet.onClick.AddListener(HelmetTrigger);
        OnChangeGender.onClick.AddListener(ChangeGender);
        OnRandomCloth.onClick.AddListener(RandomCloth);
        OnApplyCloth.onClick.AddListener(ApplyCurrentPart);
    }

    // Update is called once per frame
    void Update()
    {
        // FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        // Graphics.DrawMeshInstancedIndirect
    }
    public void ChangeGender()
    {
        TextMeshProUGUI text = OnChangeGender.transform.GetComponentInChildren<TextMeshProUGUI>();
        if (gender == Gender.Female)
        {
            text.text = "Change to Female";
            gender = Gender.Male;
            GenderObject[0].SetActive(false);
            GenderObject[1].SetActive(true);

        }
        else if (gender == Gender.Male)
        {
            text.text = "Change to Male";
            gender = Gender.Female;
            GenderObject[0].SetActive(true);
            GenderObject[1].SetActive(false);
        }
        SetupCategory();
        UpdateAllCounters();
    }
    public void HelmetTrigger()
    {
        TextMeshProUGUI text = OnOffHelmet.transform.GetComponentInChildren<TextMeshProUGUI>();
        GameObject[] helmetObject = helmet.GenderObject;
        if (IsHelmetOn)
        {
            text.text = "Turn on Helmet";
        }
        else
        {
            text.text = "Turn off Helmet";
        }
        IsHelmetOn = !IsHelmetOn;
        foreach (var helmet in helmetObject)
        {
            helmet.SetActive(IsHelmetOn);
        }

    }
    public void RandomCloth()
    {
        string[] groupNames = { "Upper", "Lower", "Hand", "Leg" };
        foreach (var group in groupNames)
        {
            ClothCategory[] groupParts = m_category
                .Where(x => x.name.StartsWith(group, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (groupParts.Length == 0) continue;
            // Random index dựa vào số child của part đầu tiên
            Transform parent = groupParts[0].GenderObject[(int)gender].transform;
            int maxPart = Maxpart(parent);
            int randomIndex = UnityEngine.Random.Range(0, maxPart + 1);
            foreach (var part in groupParts)
            {
                ActiveOnePart(part, randomIndex);
                UpdateCounter(part);
            }
        }
        // Các part còn lại (không có Left/Right)
        foreach (var cloth in m_category)
        {
            // Bỏ qua nếu cloth đã nằm trong group đặc biệt
            if (groupNames.Any(g => cloth.name.StartsWith(g, StringComparison.OrdinalIgnoreCase)))
                continue;
            //
            Transform parent = cloth.GenderObject[(int)gender].transform;
            int maxPart = Maxpart(parent);
            if (maxPart < 0) continue; // không có child
            //
            int randomIndex = UnityEngine.Random.Range(0, maxPart + 1);
            ActiveOnePart(cloth, randomIndex);
            UpdateCounter(cloth);
        }
    }

    void SetupCategory()
    {
        foreach (var instance in m_category)
        {
            ActiveOnePart(instance);
        }
    }
    public void ApplyFromPlayer()
    {
        foreach (var instance in m_category)
        {
            ActiveOnePart(instance, instance.currentIndex);
        }
    }
    void ActiveOnePart(ClothCategory parents, int Index = 0)
    {
        Transform parent = parents.GenderObject[(int)gender].transform;
        foreach (Transform instance in parent)
        {
            instance.gameObject.SetActive(false);
        }
        parent.GetChild(Index).gameObject.SetActive(true);
        parents.currentIndex = Index;
    }
    int CurrentPart(Transform parent)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i).gameObject.activeSelf)
            {
                return i;
            }
        }
        return -1;
    }
    int Maxpart(Transform parent)
    {
        return parent.childCount - 1;
    }
    // public void ChangeCloth(string PartName, int index)
    // {
    //     ClothCategory clothCategory = m_category.Where(x => x.name == PartName).FirstOrDefault();
    //     Transform parent = clothCategory.GenderObject[(int)gender].transform;
    //     //
    //     int currentPart = CurrentPart(parent);
    //     int maxPart = Maxpart(parent);
    //     //
    //     currentPart = Mathf.Clamp(currentPart + index, 0, maxPart);
    //     ActiveOnePart(clothCategory, currentPart);
    // }
    // public void ChangeDoubleCloth(string PartName, int index)
    // {
    //     ClothCategory[] clothCategory = m_category.Where(x => x.name.Contains(PartName)).ToArray();
    //     List<Transform> parents = new List<Transform>();
    //     //
    //     foreach (var category in clothCategory)
    //     {
    //         parents.Add(category.GenderObject[(int)gender].transform);
    //     }
    //     //
    //     int currentPart = CurrentPart(parents[0]);
    //     int maxPart = Maxpart(parents[0]);
    //     //
    //     currentPart = Mathf.Clamp(currentPart + index, 0, maxPart);
    //     foreach (var category in clothCategory)
    //     {
    //         ActiveOnePart(category, currentPart);
    //     }
    // }
    public void ChangeClothNext(string PartName)
    {
        ClothCategory clothCategory = m_category.Where(x => x.name == PartName).FirstOrDefault();
        Transform parent = clothCategory.GenderObject[(int)gender].transform;
        //
        int currentPart = CurrentPart(parent);
        int maxPart = Maxpart(parent);
        //
        currentPart = Mathf.Clamp(currentPart + 1, 0, maxPart);
        ActiveOnePart(clothCategory, currentPart);
        UpdateCounter(clothCategory);
    }
    public void ChangeDoubleClothNext(string PartName)
    {
        ClothCategory[] clothCategory = m_category.Where(x => x.name.StartsWith(PartName, StringComparison.OrdinalIgnoreCase)).ToArray();
        List<Transform> parents = new List<Transform>();
        //
        foreach (var category in clothCategory)
        {
            parents.Add(category.GenderObject[(int)gender].transform);
        }
        //
        int currentPart = CurrentPart(parents[0]);
        int maxPart = Maxpart(parents[0]);
        //
        currentPart = Mathf.Clamp(currentPart + 1, 0, maxPart);
        foreach (var category in clothCategory)
        {
            ActiveOnePart(category, currentPart);
        }
        UpdateCounter(clothCategory[0]);

    }
    public void ChangeClothPrev(string PartName)
    {
        ClothCategory clothCategory = m_category.Where(x => x.name == PartName).FirstOrDefault();
        Transform parent = clothCategory.GenderObject[(int)gender].transform;
        //
        int currentPart = CurrentPart(parent);
        int maxPart = Maxpart(parent);
        //
        currentPart = Mathf.Clamp(currentPart - 1, 0, maxPart);
        ActiveOnePart(clothCategory, currentPart);
        UpdateCounter(clothCategory);
    }
    public void ChangeDoubleClothPrev(string PartName)
    {
        ClothCategory[] clothCategory = m_category.Where(x => x.name.StartsWith(PartName)).ToArray();
        List<Transform> parents = new List<Transform>();
        //
        foreach (var category in clothCategory)
        {
            parents.Add(category.GenderObject[(int)gender].transform);
        }
        //
        int currentPart = CurrentPart(parents[0]);
        int maxPart = Maxpart(parents[0]);
        //
        currentPart = Mathf.Clamp(currentPart - 1, 0, maxPart);
        foreach (ClothCategory category in clothCategory)
        {
            ActiveOnePart(category, currentPart);
        }
        UpdateCounter(clothCategory[0]);
    }

    public void ChangeWeapon(int offset)
    {
        var activeSlot = weaponSlots.FirstOrDefault(t => t.gameObject.activeSelf);
        int currentWeapon = activeSlot != null ? activeSlot.transform.GetSiblingIndex() : 0;

        currentWeapon += offset;
        currentWeapon = Mathf.Clamp(currentWeapon, 0, weaponSlots.Length - 1);

        for (int i = 0; i < weaponSlots.Length; i++)
        {
            bool isActive = (i == currentWeapon);
            weaponSlots[i].gameObject.SetActive(isActive);

            if (isActive)
                animator.runtimeAnimatorController = runtimeAnimatorControllers[i];
        }

        weaponCount.text = $"{currentWeapon + 1}/{weaponSlots.Length}";
    }



    void UpdateCounter(ClothCategory category)
    {
        Transform parent = category.GenderObject[(int)gender].transform;
        int current = CurrentPart(parent);
        int max = Maxpart(parent) + 1; // vì Maxpart = childCount - 1

        if (category.counterText != null)
        {
            category.counterText.text = $"{current + 1}/{max}";
        }
    }
    void UpdateAllCounters()
    {
        foreach (var category in m_category)
        {
            if (category == null) continue; // bỏ qua nếu chưa set

            Transform parent = category.GenderObject[(int)gender]?.transform;
            if (parent == null) continue; // bỏ qua nếu chưa có GenderObject

            if (category.counterText != null)
            {
                int current = CurrentPart(parent);
                int max = Maxpart(parent) + 1; // vì Maxpart = childCount - 1
                category.counterText.text = $"{current + 1} / {max}";
            }
        }
    }
    void ApplyCurrentPart()
    {
        for (int i = 0; i < m_category.Length; i++)
        {
            loadCloth.m_cloths[i].currentIndex = m_category[i].currentIndex;
            ActiveOnePart(loadCloth.m_cloths[i], m_category[i].currentIndex);
        }
        if (gender == Gender.Female)
        {
            loadCloth.GenderObject[0].SetActive(true);
            loadCloth.GenderObject[1].SetActive(false);

        }
        else if (gender == Gender.Male)
        {
            loadCloth.GenderObject[0].SetActive(false);
            loadCloth.GenderObject[1].SetActive(true);
        }
        ApplyWeapon();
    }

    void ApplyWeapon()
    {
        loadCloth.animator.runtimeAnimatorController = animator.runtimeAnimatorController;
        Character character = loadCloth.GetComponent<Character>();
        int index = weaponSlots.Where(t => t.gameObject.activeSelf).FirstOrDefault().gameObject.transform.GetSiblingIndex();
        character.currentWeapon = index;
        for (int i = 0; i < loadCloth.weaponSlots.Length; i++)
        {
            if (i == index)
            {
                loadCloth.weaponSlots[i].gameObject.SetActive(true);
            }
            else
            {
                loadCloth.weaponSlots[i].gameObject.SetActive(false);
            }

        }
    }
    void CameraOnInventory(bool isOn)
    {
        InventoryUI.SetActive(isOn);
        inventoryCam.gameObject.SetActive(isOn);
        playerCam.gameObject.SetActive(!isOn);

    }

    void SetUpClothCategory()
    {
        Transform[] transforms = GetComponentsInChildren<Transform>(true);
        for (int x = 0; x < m_category.Length; x++)
        {
            for (int i = 0; i < m_category[x].GenderObject.Length; i++)
            {
                m_category[x].nameReference[i] = m_category[x].GenderObject[i].name;

                foreach (var tran in transforms)
                {
                    if (tran.gameObject.name == m_category[x].nameReference[i])
                    {
                        m_category[x].GenderObject[i] = tran.gameObject;
                        break;
                    }
                }
            }
        }
    }

    

}

public enum Gender
{
    Female,
    Male
}
[Serializable]
public class ClothCategory
{
    public string name;
    public string[] nameReference;
    public GameObject[] GenderObject;
    public int currentIndex;
    public TextMeshProUGUI counterText;
    
}