using System.Collections;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [Header("Rotate")]
    [SerializeField] private float baseSpeed = 50f;
    [SerializeField] private float currentSpeed;

    [Header("Boost Rotate")]
    [SerializeField] private float boostAmount = 100f;
    [SerializeField] private float returnDuration = 5f;

    [Header("Scale Effect")]
    [SerializeField] private float scaleAmount = 2f;
    [SerializeField] private float scaleDuration = 1f;

    [Header("No Collision Check")]
    [SerializeField] private float noCollisionTime = 5f;

    private float rotateTimer;
    private float startSpeed;

    private Vector3 originalScale;

    private bool isScaling;
    private float scaleTimer;



    [SerializeField] private Animator anim;

    private Coroutine noCollisionCoroutine;

    private void Start()
    {
        currentSpeed = baseSpeed;

        originalScale = transform.localScale;

        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        RotateUpdate();
        ScaleUpdate();
        //NoCollisionUpdate();
    }

    private void RotateUpdate()
    {

        transform.Rotate(0, 0, currentSpeed * Time.deltaTime);


        if (currentSpeed > baseSpeed)
        {
            rotateTimer += Time.deltaTime;

            float t = rotateTimer / returnDuration;

            currentSpeed = Mathf.Lerp(startSpeed, baseSpeed, t);

            if (t >= 1f)
            {
                currentSpeed = baseSpeed;
            }
        }
    }

    private void ScaleUpdate()
    {
        if (!isScaling) return;

        scaleTimer += Time.deltaTime;

        float t = scaleTimer / scaleDuration;

        float curve = Mathf.Sin(t * Mathf.PI);

        transform.localScale =
            originalScale + Vector3.one * curve * scaleAmount;


        if (t >= 1f)
        {
            isScaling = false;
            transform.localScale = originalScale;
        }
    }

    private IEnumerator NoCollisionCoroutine()
    {
        yield return new WaitForSeconds(noCollisionTime);

        PlayAnimation("End");
    }
    public void BoostRotate()
    {

        PlayAnimation("Start");
        currentSpeed += boostAmount;
        startSpeed = currentSpeed;
        rotateTimer = 0f;
        scaleTimer = 0f;
        isScaling = true;

        if (noCollisionCoroutine != null)
        {
            StopCoroutine(noCollisionCoroutine);
        }

        noCollisionCoroutine =
            StartCoroutine(NoCollisionCoroutine());
    }
    public void PlayAnimation(string name)
    {
        anim.Play(name);
    }

}