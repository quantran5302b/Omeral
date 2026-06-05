using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCtrl : MonoBehaviour
{
    [SerializeField] private ColorCtrl colorCtrl;

    public ColorCtrl ColorCtrl { get => colorCtrl;}
 

    [SerializeField] private CannonAnimation cannonAnimation;

    public CannonAnimation CannonAnimation { get => cannonAnimation; }

    private void Awake()
    {
        this.LoadColorCtrl();
        this.LoadAnimation();
    }
    private void LoadColorCtrl()
    {
        if (colorCtrl != null) return;
        this.colorCtrl = GetComponentInChildren<ColorCtrl>();

    }
    private void LoadAnimation()
    {
        if(this.cannonAnimation != null) return;
        this.cannonAnimation = GetComponentInChildren<CannonAnimation>();
    }
       
}
