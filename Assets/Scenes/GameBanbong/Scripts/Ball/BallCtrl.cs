using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallCtrl : MonoBehaviour
{
    [SerializeField] private BallMovement ballMovement;
    [SerializeField] private ColorCtrl colorCtrl;
    [SerializeField] private BallDestroy ballDestroy;
    public BallMovement BallMovement { get => ballMovement;}
    public ColorCtrl ColorCtrl { get => colorCtrl; }
    public BallDestroy BallDestroy { get => ballDestroy; }

    void Awake()
    {
        this.LoadBallMovement();

        this.LoadSetBall();
        this.LoadBallDestroy();
    }
    private void LoadBallMovement()
    {
        if (this.ballMovement != null) return;
        this.ballMovement = GetComponentInChildren<BallMovement>();
    }

    private void LoadSetBall()
    {
        if(this.colorCtrl != null) return;
        this.colorCtrl = GetComponentInChildren<ColorCtrl>();
    }
    private void LoadBallDestroy()
    {
        if (this.ballDestroy != null) return;
        this.ballDestroy = GetComponentInChildren<BallDestroy>();
    }
}
