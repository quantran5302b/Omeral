using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellCtrl : MonoBehaviour
{
    //public WallMove OccupantWall = null;
    [SerializeField] private CellColor cellColor;
    public CellColor CellColor { get => cellColor; }
    //[SerializeField] private CellStatus cellStatus;
    //public CellStatus CellStatus { get => cellStatus; }

    [SerializeField] private Cellsts cellsts;
    public Cellsts Cellsts { get => cellsts; }

    private void Awake()
    {
        this.Load_CellColor();
        //this.LoadCellStatus();
        this.LoadCellSts();
    }
    private void Load_CellColor()
    {
        if (this.cellColor != null) return;
        this.cellColor  = GetComponentInChildren<CellColor>();
    }
    //private void LoadCellStatus()
    //{
    //    if (this.cellStatus != null) return;
    //    this.cellStatus = GetComponentInChildren<CellStatus>();
    //}
    private void LoadCellSts()
    {
        if (this.cellsts != null) return;
        this.cellsts = GetComponentInChildren<Cellsts>();
    }
}
