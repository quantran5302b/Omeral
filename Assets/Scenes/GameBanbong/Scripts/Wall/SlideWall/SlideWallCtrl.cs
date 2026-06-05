using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlideWallCtrl : MonoBehaviour
{
    [SerializeField] private SlideWallMovement wallMovement;

    public SlideWallMovement WallMovement { get => wallMovement; }

    private void Start()
    {
        this.LoadSlideMovement();
    }
    private void LoadSlideMovement()
    {
        if (this.wallMovement != null) return;
        this.wallMovement = GetComponentInChildren<SlideWallMovement>();
    }
}
