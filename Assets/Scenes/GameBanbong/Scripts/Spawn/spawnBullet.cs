using UnityEngine;

public class SpawnBullet : MonoBehaviour
{
    [SerializeField] private GameObject ballPrefab;
    private float ballSpeed = 2.5f;
    [SerializeField] private int maxBounces = 5;

    private bool isActive = false;

    private bool isSubscribed = false;

    private SpawnCtrl spawnCtrl;

    private void Start()
    {
        this.LoadSpawnCtrl();
    }
    private void OnEnable()
    {
        if (isActive)
            Subscribe();
    }
    private void LoadSpawnCtrl()
    {
        if (spawnCtrl != null) return;
        this.spawnCtrl = GetComponentInParent<SpawnCtrl>();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void OnMouseDown()
    {
        if (MenuManager.Instance != null && MenuManager.Instance.isPaused)
            return;
        isActive = !isActive;

        if (isActive)
            Subscribe();
        else
            Unsubscribe();
    }

    private void Subscribe()
    {
        if (TimeLoop.Instance == null) return;
        if (isSubscribed) return;

        TimeLoop.Instance.OnTick += TryShoot;
        isSubscribed = true;
        spawnCtrl.CannonAnimation.PlayAnimation("Start");
    }

    private void Unsubscribe()
    {
        if (TimeLoop.Instance == null) return;
        if (!isSubscribed) return;

        TimeLoop.Instance.OnTick -= TryShoot;
        isSubscribed = false;
        spawnCtrl.CannonAnimation.PlayAnimation("End");
    }

    private void TryShoot()
    {
        if (!isActive) return;

        ShootBall();
    }

    private void ShootBall()
    {
        GameObject ball = Instantiate(
            ballPrefab,
            transform.parent.position,
            Quaternion.identity,
             transform.root
        );

        BallCtrl ballCtrl = ball.GetComponent<BallCtrl>();
        ballCtrl.ColorCtrl.SetColor(spawnCtrl.ColorCtrl.GetWallColor());
        //ballCtrl.BallColor = 
        if (ballCtrl != null)
        {
            spawnCtrl.CannonAnimation.PlayAnimation("Shoot");
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_SpanwBall,0.3f);
            ballCtrl.BallMovement.Initialize(
                ballSpeed,
                maxBounces,
                transform.parent.right.normalized
            );
        }
    }
}
