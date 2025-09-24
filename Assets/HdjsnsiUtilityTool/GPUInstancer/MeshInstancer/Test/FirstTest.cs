using UnityEngine;
using Hdjsnsi.GPUInstancer;
public class FirstTest : MonoBehaviour
{
    public GameObject[] prefab;
    public GameObject parent;
    public int xCount = 10;
    public int yCount = 20;
    public bool GPUTest;
    public GameObject prefabRemove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int totalCount = xCount * yCount;
        if (GPUTest)
        {
            // Set positions cho từng object theo form x=10, y=20
            int index = 0;
            for (int y = 0; y < yCount; y++)
            {
                for (int x = 0; x < xCount; x++)
                {
                    // GPU Instancing - Spawn tất cả objects cùng lúc
                    GameObject newObjects = GPUManager.Instantiate(prefab[Random.Range(0,prefab.Length)]);
                    newObjects.transform.SetParent(parent.transform);
                    newObjects.transform.localPosition = new Vector3(x * 2f, y * 2f, 0f);
                    index++;
                    
                }
            }
        }
        else
        {
            // Normal Instantiate - Spawn cùng số lượng để so sánh performance
            int index = 0;
            for (int y = 0; y < yCount; y++)
            {
                for (int x = 0; x < xCount; x++)
                {
                    Transform instance = Instantiate(prefab[Random.Range(0,prefab.Length)]).transform;
                    instance.SetParent(parent.transform);
                    instance.localPosition = new Vector3(x * 2f, y * 2f, 0f);
                    index++;
                }
            }
        }
    }
    // [ContextMenu("remove")]
    // public void DisablePrototype()
    // {
    //     GPUManager.RemovePrototype(prefabRemove);
    // }
    // Update is called once per frame
    void Update()
    {

    }

    // Method để spawn thêm objects runtime
    public void SpawnAdditionalObjects()
    {
        if (GPUTest)
        {
            // Spawn thêm 10 objects với GPU instancing
            GameObject[] newObjects = GPUManager.Instantiate(prefab[Random.Range(0,prefab.Length)], 10);
            for (int i = 0; i < newObjects.Length; i++)
            {
                newObjects[i].transform.SetParent(parent.transform);
                newObjects[i].transform.localPosition = new Vector3(
                    Random.Range(-10f, 10f), 
                    Random.Range(0f, 5f), 
                    Random.Range(-10f, 10f)
                );
            }
        }
        else
        {
            // Spawn thêm 10 objects bình thường
            for (int i = 0; i < 10; i++)
            {
                Transform instance = Instantiate(prefab[Random.Range(0,prefab.Length)]).transform;
                instance.SetParent(parent.transform);
                instance.localPosition = new Vector3(
                    Random.Range(-10f, 10f), 
                    Random.Range(0f, 5f), 
                    Random.Range(-10f, 10f)
                );
            }
        }
    }
}
