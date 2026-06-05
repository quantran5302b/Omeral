using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellCollider : MonoBehaviour
{

    [SerializeField] private CellCtrl cellCtrl;

    public void Start()
    {
        this.LoadCellCtrl();
    }
    private void LoadCellCtrl()
    {
        if (this.cellCtrl != null) return;
        this.cellCtrl = GetComponentInParent<CellCtrl>();
    }
}
