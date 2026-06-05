using System;
using System.Collections;
using UnityEngine;

public class TimeLoop : MonoBehaviour
{
    public static TimeLoop Instance;

    [SerializeField] private float interval = 1f;

    private Coroutine loopCoroutine;
    private bool isRunning;

    public event Action OnTick;

    public  bool AnySlideWallMoving;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        SetRunning(true);
    }

    public void SetRunning(bool state)
    {
        if (state && !isRunning)
        {
            isRunning = true;
            loopCoroutine = StartCoroutine(LoopRoutine());
        }
        else if (!state && isRunning)
        {
            isRunning = false;
            StopCoroutine(loopCoroutine);
            loopCoroutine = null;
        }
    }

    private IEnumerator LoopRoutine()
    {
        while (true)
        {
            OnTick?.Invoke();
            yield return new WaitForSeconds(interval);
        }
    }
}
