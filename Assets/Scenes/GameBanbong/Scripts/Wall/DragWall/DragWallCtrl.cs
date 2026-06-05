using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragWallCtrl : MonoBehaviour
{
    [SerializeField] private DragWallMove dragWallMove;
    [SerializeField] private SpriteRenderer spriteRenderer;
    //[SerializeField] private WallColor wallColor;
    [SerializeField] private BoxCollider2D boxCollider2D;
    [SerializeField] private PolygonCollider2D polygonCollider2D;
    [SerializeField] private DragWallCollider dragWallCollider;

    [SerializeField] private ColorCtrl colorCtrl;



    public DragWallMove DragWallMove  => dragWallMove; 
    public SpriteRenderer SpriteRenderer => spriteRenderer; 
    //public WallColor WallColor => wallColor;

    public BoxCollider2D BoxCollider2D => boxCollider2D;


    public DragWallCollider DragWallCollider => dragWallCollider;

    public ColorCtrl ColorCtrl => colorCtrl;

    public PolygonCollider2D PolygonCollider2D { get => polygonCollider2D;}

    public void Awake()
    {
        this.LoadDragWallMove();
        this.LoadSpriteRenderer();
        //this.LoadWallColor();
        this.LoadBoxCollider2D();
        this.LoadDragWallCollider();
        this.LoadColorCtrl();
        this.LoadPolygon2D();
    }
    private void LoadDragWallMove()
    {
        if (this.dragWallMove != null) return;
        this.dragWallMove = GetComponentInChildren<DragWallMove>();
    }
    private void LoadSpriteRenderer()
    {
        if (this.spriteRenderer != null) return;
        this.spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    //public void LoadWallColor()
    //{
    //    if (this.wallColor != null) return;
    //    this.wallColor = GetComponentInChildren<WallColor>();
    //}
    public void LoadBoxCollider2D()
    {
        if (this.boxCollider2D != null) return;
        this.boxCollider2D = GetComponentInChildren<BoxCollider2D>();
    }
    public void LoadPolygon2D()
    {
        if (this.polygonCollider2D != null) return;
        this.polygonCollider2D = GetComponentInChildren<PolygonCollider2D>();
    }
    public void LoadDragWallCollider()
    {
        if (this.dragWallCollider != null) return;
        this.dragWallCollider = GetComponentInChildren<DragWallCollider>();
    }
    public void LoadColorCtrl()
    {
        if (this.colorCtrl != null) return;
        this.colorCtrl = GetComponentInChildren<ColorCtrl>();
    }

}
