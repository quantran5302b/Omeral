using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointFinish : MonoBehaviour
{
    [SerializeField] private CellCtrl targetCell;
    [SerializeField] private RotationPointFinish edge = RotationPointFinish.Top50;
    private float cellSize = 0.75f;

    private void Update()
    {
        if (targetCell == null) return;

        float half = cellSize / 2f;
        //float offset = cellSize * 0.1f;
        Vector2 cellPos = targetCell.transform.position;
        Vector2 finalPos = cellPos;

        switch (edge)
        {
            case RotationPointFinish.Top50:
                finalPos += new Vector2(0, half);
                break;
            case RotationPointFinish.Bottom50:
                finalPos += new Vector2(0, -half);
                break;
            case RotationPointFinish.Left50:
                finalPos += new Vector2(-half, 0);
                break;
            case RotationPointFinish.Right50:
                finalPos += new Vector2(half, 0);
                break;
        }

        transform.parent.position = finalPos;
    }
}

