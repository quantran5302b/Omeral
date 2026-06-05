using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SlideWallMovement : MonoBehaviour, Iclickable
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float moveSpeed = 3f;
    //[SerializeField] private LayerMask wallLayer;
    [SerializeField] private GridManagerStatic grid;

    [SerializeField] private List<CellCtrl> pathCells = new();
    [SerializeField] private float cellSnapDistance;
    //private SceneRoot root;
    //private Cellsts currentCell;
    private CellCtrl currentCell;
    private bool movingToB = true;

    [SerializeField] private bool isMoving = false;

    public bool IsMoving { get => isMoving; }

    private void Start()
    {
        //root = GetComponentInParent<SceneRoot>();
        transform.position = pointA.position;
        UpdateCellSignal();
    }
    public void Onclick()
    {
        //if (IsMoving) return;
        //StartCoroutine(SlideRoutine());

        if (IsMoving)
            return;

        if (TimeLoop.Instance.AnySlideWallMoving)
            return;

        StartCoroutine(SlideRoutine());
    }

    private IEnumerator SlideRoutine()
    {
        TimeLoop.Instance.AnySlideWallMoving = true;
        isMoving = true;
        cellSnapDistance = 1f;
        Vector3 target = movingToB ? pointB.position : pointA.position;

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            Vector3 dir = (target - transform.position).normalized;

            Vector3 checkPos = transform.position + dir * 0.45f;
            //CellCtrl frontCell = grid.FindCurrentCell(checkPos);
            CellCtrl frontCell = FindCurrentCell(checkPos);

            if (frontCell != null && frontCell.Cellsts.IsBlocking())
                break;

            if (frontCell != null && frontCell.Cellsts.IsOccupied())
            {
                //break;
                ////Debug.Log("va cham");
                SlideWallMovement other = frontCell.Cellsts.GetDynamicOccupant();

                if (other != this)
                {
                    //Debug.Log("va cham");
                    break;
                }

            }


            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            UpdateCellSignal();
            yield return null;


        }
        cellSnapDistance = 0.01f;
        TimeLoop.Instance.AnySlideWallMoving = false;
        movingToB = !movingToB;
        isMoving = false;
        UpdateCellSignal();
    }

    private void UpdateCellSignal()
    {
        foreach (CellCtrl cell in pathCells)
        {
            if (!cell.gameObject.activeInHierarchy) continue;

            float dist = Vector2.Distance(transform.position, cell.transform.position);

            bool isNear = dist <= cellSnapDistance;
            bool check = cell.Cellsts.IsOccupied();
            SlideWallMovement check2 = cell.Cellsts.GetDynamicOccupant();

            if (isNear)
            {
                if (!check2)
                {
                    Debug.Log("Trống");
                    cell.Cellsts.SetDynamicOccupant(this);
                }
                //else
                //{
                //    Debug.Log("Có");
                //}

            }
            //else
            //{
            //    cell.Cellsts.ClearDynamicOccupant(this);
            //}
            if (!isNear)
            {
                cell.Cellsts.ClearDynamicOccupant(this);
            }
        }
    }
    public CellCtrl FindCurrentCell(Vector3 worldPos)
    {
        CellCtrl closest = null;
        float minDist = 0.3829f;

        foreach (CellCtrl cell in pathCells)
        {
            if (!cell.gameObject.activeInHierarchy) continue;

            float dist = Vector2.Distance(worldPos, cell.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = cell;
            }
        }
        return closest;
    }
}
