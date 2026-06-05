using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceOnCellEdge : MonoBehaviour
{
    [SerializeField] private CellCtrl targetCell; 
    [SerializeField] private RotationSpawn edge = RotationSpawn.TopLeft40;
    private float cellSize = 0.75f;

    private GameObject parentObject;


    void Start()
    {
        parentObject = transform.parent.gameObject;
    }   
    private void Update()
    {
        parentObject = transform.parent.gameObject;
        if (targetCell == null) return;

        float half = cellSize / 2f;     
        float offset = cellSize * 0.1f;  
        Vector2 cellPos = targetCell.transform.position;
        Vector2 finalPos = cellPos;

        float angle = 0f;

        switch (edge)
        {
            case RotationSpawn.TopLeft40:
                finalPos += new Vector2(-offset, half);
                angle = -135f;
                break;
            case RotationSpawn.TopRight40:
                finalPos += new Vector2(+offset, half);
                angle = -45f;
                break;
            case RotationSpawn.BottomLeft40:
                finalPos += new Vector2(-offset, -half);
                angle = 135f;
                break;
            case RotationSpawn.BottomRight40:
                finalPos += new Vector2(+offset, -half);
                angle = 45f;
                break;
            case RotationSpawn.LeftTop40:
                finalPos += new Vector2(-half, +offset);
                angle = 45f;
                break;
            case RotationSpawn.LeftBottom40:
                finalPos += new Vector2(-half, -offset);
                angle = -45f;
                break;
            case RotationSpawn.RightTop40:
                finalPos += new Vector2(+half, +offset);
                angle = 135f;
                break;
            case RotationSpawn.RightBottom40:
                finalPos += new Vector2(+half, -offset);
                angle = -135f;
                break;
        }

        parentObject.transform.position = finalPos;
        parentObject.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}

