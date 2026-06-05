using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DragWallCollider : MonoBehaviour
{

    [SerializeField]public bool isCollidingWall = false;

    //public bool IsCollidingWall { get => isCollidingWall;}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        this.CollideBall(collision);
        //this.CollideSlideWall(collision);
    }
    private void CollideBall(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Ball"))
        {
            Destroy(collider.transform.parent.gameObject);
            Debug.Log("Collide Ball - Destroy Ball");
        }
    }
   

}
