using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallStraightTrail : MonoBehaviour
{
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private BallCtrl ballCtrl;
    //[SerializeField] private BallDestroy ballDestroy;

    private void Awake()
    {
        this.LoadStraightTrail();
        this.LoadBallCtrl();
        SetColorStraightTrail();
    }
    private void Update()
    {
        SetColorStraightTrail();
    }

    private void LoadStraightTrail()
    {
        if(this.trailRenderer != null)return;
        this.trailRenderer = GetComponent<TrailRenderer>();
    }
    private void LoadBallCtrl()
    {
        if(this.ballCtrl != null)return;
        this.ballCtrl = GetComponentInParent<BallCtrl>();
    }
    //private void LoadBallDestroy()
    //{
    //    if(this.ballDestroy != null)return;
    //    this.ballDestroy = GetComponent<BallDestroy>();
    //}
    private void SetColorStraightTrail()
    {
         ColorType color =  ballCtrl.ColorCtrl.GetWallColor();
        if(color == ColorType.Yellow)
        {
            trailRenderer.startColor = Color.yellow;
            //Debug.Log("yelow");
        }
        if (color == ColorType.Red)
        {
            //Debug.Log("red");
            trailRenderer.startColor = Color.red;
        }
    }
}
