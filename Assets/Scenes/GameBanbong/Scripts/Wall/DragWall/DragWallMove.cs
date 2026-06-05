using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragWallMove : MonoBehaviour
{
    private Vector3 offset;
    public bool isDragging = false;

    private CellCtrl startCell = null;
    private CellCtrl nearestCell = null;
    private CellCtrl highlightedCell = null;

    [SerializeField] private float snapRange = 3f;

    private Transform parentObject;
    [SerializeField] private DragWallCtrl dragWallCtrl;

    private bool pendingEndDrag = false;

    [Header("Raycast")]
    [SerializeField] private LayerMask dragWallLayer;
    private Camera cam;

    private SceneRoot root;

    void Awake()
    {
        cam = Camera.main;
        parentObject = transform.parent;
        LoadDragWallCtrl();
        dragWallLayer = LayerMask.GetMask("DragWall");
        root = GetComponentInParent<SceneRoot>();
    }

    void Start()
    {
        startCell = root.gridManager.FindCurrentCell(parentObject.position);
        if (startCell != null)
        {
            //startCell.CellStatus.SetOccupantWall(this);

            startCell.Cellsts.SetStaticOccupant(this);
            parentObject.position = startCell.transform.position;
        }

    }

    void Update()
    {
        HandleInput();
        if (isDragging && !Input.GetMouseButton(0))
            pendingEndDrag = true;

        if (pendingEndDrag)
        {
            pendingEndDrag = false;
            EndDrag();
        }
    }

    private void HandleInput()
    {
        if (MenuManager.Instance != null && MenuManager.Instance.isPaused)
            return;

        if (Input.GetMouseButtonDown(0))
            TryStartDrag();

        if (isDragging && Input.GetMouseButton(0))
            Dragging();

        if (isDragging && Input.GetMouseButtonUp(0))
            EndDrag();
    }

    //private void TryStartDrag()
    //{
    //    if (EventSystem.current != null &&
    //        EventSystem.current.IsPointerOverGameObject())
    //        return;

    //    Vector2 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);

    //    RaycastHit2D hit = Physics2D.Raycast(
    //        mouseWorldPos,
    //        Vector2.zero,
    //        0f,
    //        dragWallLayer
    //    );

    //    if (!hit) return;
    //    if (!hit.collider.transform.IsChildOf(parentObject)) return;

    //    startCell = root.gridManager.FindCurrentCell(parentObject.position);

    //    Vector3 mousePos = mouseWorldPos;
    //    offset = parentObject.position - mousePos;

    //    isDragging = true;
    //    dragWallCtrl.BoxCollider2D.enabled = false;
    //    dragWallCtrl.SpriteRenderer.sortingOrder++;
    //}
    private void TryStartDrag()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(
            mouseWorldPos,
            dragWallLayer
        );

        if (hit == null) return;

        if (!hit.transform.IsChildOf(parentObject)) return;

        startCell = root.gridManager.FindCurrentCell(parentObject.position);

        offset = parentObject.position - (Vector3)mouseWorldPos;

        isDragging = true;

        dragWallCtrl.BoxCollider2D.enabled = false;
        dragWallCtrl.SpriteRenderer.sortingOrder++;
        RestoreAfterDrag();
    }
    private void Dragging()
    {
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        parentObject.position = mousePos + offset;

        if (highlightedCell != null)
        {
            highlightedCell.CellColor.SetHighlight(false);
            highlightedCell = null;
        }

        List<CellCtrl> cells = root.gridManager.AllCells;

        CellCtrl closest = null;
        float minDist = Mathf.Infinity;

        foreach (CellCtrl cell in cells)
        {
            if (!cell.gameObject.activeInHierarchy) continue;

            float dist = Vector2.Distance(
                parentObject.position,
                cell.transform.position
            );

            if (dist < minDist)
            {
                minDist = dist;
                closest = cell;
            }
        }

        if (closest != null && minDist <= snapRange)
        {
            closest.CellColor.SetHighlight(true);
            if (startCell != null)
                startCell.CellColor.SetHighlight(false);

            nearestCell = closest;
            highlightedCell = closest;
        }
        else
        {
            nearestCell = null;
            if (startCell != null)
                startCell.CellColor.SetHighlight(true);
        }
    }

    private void EndDrag()
    {
        if (!isDragging) return;
        isDragging = false;

        if (highlightedCell != null)
        {
            highlightedCell.CellColor.SetHighlight(false);
            highlightedCell = null;
        }

        if (nearestCell != null && !nearestCell.Cellsts.IsOccupied())
        {
            DragWallMove otherWall =
                //nearestCell.CellStatus.GetOccupantWall();
                nearestCell.Cellsts.GetStaticOccupant();



            if (otherWall == null)
            {
                //startCell.CellStatus.SetOccupantWall(null);
                startCell.Cellsts.SetStaticOccupant(null);

                SnapWall(nearestCell);
                startCell = nearestCell;
            }
            else
            {
                if (startCell != null)
                {
                    otherWall.parentObject.position =
                        startCell.transform.position;
                    otherWall.startCell = startCell;
                    //startCell.CellStatus.SetOccupantWall(otherWall);
                    startCell.Cellsts.SetStaticOccupant(otherWall);


                }

                SnapWall(nearestCell);
                startCell = nearestCell;
            }
            CancelInvoke(nameof(DisableTrigger));
            Invoke(nameof(DisableTrigger), 0.15f);
        }
        else
        {
            SnapWall(startCell);

        }


    }

    private void SnapWall(CellCtrl cell)
    {
        //if (!nearestCell.Cellsts.IsOccupied()) return; 
       
            if (cell == null) return;
        //cell.CellStatus.SetOccupantWall(this);

        cell.Cellsts.SetStaticOccupant(this);
        dragWallCtrl.PolygonCollider2D.enabled = true;
        parentObject.position = cell.transform.position;
        CancelInvoke(nameof(DisableTrigger));
        Invoke(nameof(DisableTrigger), 0.01f);
    }
    

    private void RestoreAfterDrag()
    {
        dragWallCtrl.SpriteRenderer.sortingOrder--;

        dragWallCtrl.BoxCollider2D.enabled = false;
        dragWallCtrl.PolygonCollider2D.enabled = false;

    }

    private void DisableTrigger()
    {
        //dragWallCtrl.BoxCollider2D.isTrigger = false;
        dragWallCtrl.BoxCollider2D.enabled = true;
    }

    private void LoadDragWallCtrl()
    {
        if (dragWallCtrl != null) return;
        dragWallCtrl = GetComponentInParent<DragWallCtrl>();
    }
}
