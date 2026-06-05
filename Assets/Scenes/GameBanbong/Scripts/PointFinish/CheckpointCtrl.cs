using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointCtrl : MonoBehaviour
{
    [SerializeField] private Checkpoint checkpoint;
    public Checkpoint Checkpoint => checkpoint;
    [SerializeField] private ColorCtrl colorCtrl;

    public ColorCtrl ColorCtrl { get => colorCtrl; }
    

    [SerializeField] private RotateObject rotateObject;
    public RotateObject RotateObject { get => rotateObject;}

    private void Awake()
    {
        this.LoadCheckPoint();
        this.LoadColorCtrl();
        this.LoadRotatinPbject();
    }
    private void LoadCheckPoint()
    {
        if (this.checkpoint != null) return;
        this.checkpoint = GetComponentInChildren<Checkpoint>();
    }
    private void LoadColorCtrl()
    {
        if (colorCtrl != null) return;
        this.colorCtrl = GetComponentInChildren<ColorCtrl>();

    }
    private void LoadRotatinPbject()
    {
        if (this.rotateObject != null) return;
        this.rotateObject = GetComponentInChildren<RotateObject>();
    }

}
