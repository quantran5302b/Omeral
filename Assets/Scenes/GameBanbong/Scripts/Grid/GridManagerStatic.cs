using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManagerStatic : MonoBehaviour
{
    public List<CellCtrl> AllCells = new();

    //[SerializeField] private int width = 3;
    //[SerializeField] private int height = 4;

    //[SerializeField] private float spacing = 0.825f;
    //public GameObject prefabs;


    void Awake()
    {
        AllCells.AddRange(GetComponentsInChildren<CellCtrl>());
    }
    //private void Start()
    //{
    //    this.SpawnCell();
    //}

    //public void SpawnCell()
    //{
    //    for (int x = -width; x <= width; x++)
    //    {
    //        GameObject column = new GameObject($"Column {x}");

    //        column.transform.SetParent(transform);

    //        for (int y = -height; y <= height; y++)
    //        {
    //            Vector3 pos = new Vector3(
    //                x * spacing,
    //                y * spacing,
    //                0f);
    //            GameObject obj = Instantiate(
    //                prefabs,
    //                pos,
    //                Quaternion.identity,
    //                column.transform);

    //            obj.name = $"Cell ({x}, {y})";

    //            CellCtrl cell = obj.GetComponent<CellCtrl>();

    //            AllCells.Add(cell);
    //        }
    //    }
    //}
    public CellCtrl FindCurrentCell(Vector3 worldPos)
    {
        CellCtrl closest = null;
        float minDist = Mathf.Infinity;

        foreach (CellCtrl cell in AllCells)
        {
            if (!cell.gameObject.activeInHierarchy) continue;

            float dist = Vector2.Distance(worldPos, cell.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = cell;
            }
        }
        return closest;
    }


}
