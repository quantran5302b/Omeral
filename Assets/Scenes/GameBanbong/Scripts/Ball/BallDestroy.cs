using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallDestroy : MonoBehaviour
{
    private TrailRenderer trailRenderer;
    [SerializeField] private GameObject ballModel;
    [SerializeField] private GameObject ballMovement;
    private bool isDestroyed;
    private void Start()
    {
        trailRenderer = GetComponent<TrailRenderer>();
    }
    void Update()
    {
        if (isDestroyed) return;
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewPos.x < -1 || viewPos.x > 2 ||
            viewPos.y < -1 || viewPos.y > 2)
        {
            //Destroy(transform.parent.gameObject);
            this.DestroyBall();
        }
    }
    public void DestroyBall()
    { 
         isDestroyed = true;
        Destroy(ballModel);
        Destroy(ballMovement);

        //trailRenderer.transform.SetParent(null);
        trailRenderer.emitting = false;

        Destroy(trailRenderer.gameObject, trailRenderer.time);
        Destroy(transform.parent.gameObject, trailRenderer.time);
    }
}
