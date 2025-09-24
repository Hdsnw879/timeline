using System;
using TMPro;
using UnityEngine;

public class HexGrid : MonoBehaviour
{
    public int width = 6;
    public int height = 6;
    public Color defaultColor = Color.white;
    public Color touchedColor = Color.magenta;
    public HexCell cellPrefab;
    public TextMeshProUGUI cellLabelPrefab;
    private HexCell[] cells;
    private Canvas gridCanvas;
    private HexMesh hexMesh;
    void Awake()
    {
        hexMesh = GetComponentInChildren<HexMesh>();
        gridCanvas = GetComponentInChildren<Canvas>();
        cells = new HexCell[height * width];
        for (int z = 0, i = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                CreateCell(x, z, i++);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hexMesh.Triangulate(cells);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            HandleInput();
        }
    }

    void HandleInput()
    {
        Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(inputRay, out hit))
        {
            TouchCell(hit.point);
        }
    }

    void TouchCell(Vector3 position)
    {
        position = transform.InverseTransformPoint(position);
        HexCoordinates coordinates = HexCoordinates.FromPosition(position);
        int index = coordinates.X + coordinates.Z * width + coordinates.Z / 2;
        HexCell cell = cells[index];
        cell.color = touchedColor;
        hexMesh.Triangulate(cells);
    }

    void CreateCell(int x, int z, int i)
    {
        Vector3 position;
        position.x = (x + z * 0.5f - z / 2) * (HexMetrics.innerRadius * 2);
        position.y = 0;
        position.z = z * (HexMetrics.outerRadius * 1.5f);

        HexCell newCell = cells[i] = Instantiate<HexCell>(cellPrefab);
        newCell.transform.SetParent(transform, false);
        newCell.transform.localPosition = position;
        newCell.coordinates = HexCoordinates.FromOffsetCoordinates(x, z);
        newCell.color = defaultColor;
        SetNeighbor(newCell, x, z, i);
        TextMeshProUGUI newText = Instantiate<TextMeshProUGUI>(cellLabelPrefab);
        newText.rectTransform.SetParent(gridCanvas.transform, false);
        newText.rectTransform.anchoredPosition = new Vector2(position.x, position.z);
        newText.text = newCell.coordinates.ToStringOnSeparateLines();

    }

    void SetNeighbor(HexCell cell, int x, int z, int i)
    {
        if (x > 0)
        {
            cell.SetNeighbor(HexDirection.W, cells[i - 1]);
        }
        if (z > 0)
            {
                if ((z & 1) == 0)
                {
                    cell.SetNeighbor(HexDirection.SE, cells[i - width]);
                    if (x > 0)
                    {
                        cell.SetNeighbor(HexDirection.SW, cells[i - width - 1]);
                    }
                }
            }
            else
            {
                cell.SetNeighbor(HexDirection.SW, cells[i - width]);
                if (x < width - 1)
                {
                    cell.SetNeighbor(HexDirection.SE, cells[i - width + 1]);
                }
            }
    }
}
