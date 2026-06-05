using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private float speed;
    private Vector2 moveDirection;

    [SerializeField] private BallCtrl ballCtrl;

    private void Start()
    {
        ballCtrl = GetComponentInParent<BallCtrl>();
    }
    public void Initialize(float s, int bounces, Vector2 direction)
    {
        speed = s;
        moveDirection = direction.normalized;
    }

    void FixedUpdate()
    {
        if (transform.parent != null)
        {

            transform.parent.position += (Vector3)(moveDirection * speed * Time.fixedDeltaTime);
        }
    }

    public void HandleWallHit(Vector2 normal, Vector2 contactPoint, CircleCollider2D collider)
    {

        moveDirection = moveDirection - 2 * Vector2.Dot(moveDirection, normal) * normal;
        moveDirection.Normalize();

        if (transform.parent != null && collider != null)
        {

            float separationDistance = collider.radius + 0.0001f;
            Vector3 correctBallPosition = (Vector3)contactPoint + (Vector3)normal * separationDistance;
            Vector3 offsetFromParent = transform.position - transform.parent.position;
            transform.parent.position = correctBallPosition - offsetFromParent;
        }

    }

    public void HandleFinishHit()
    {
        if (transform.parent != null)
        {
            ballCtrl.BallDestroy.DestroyBall();
        }
    }
}