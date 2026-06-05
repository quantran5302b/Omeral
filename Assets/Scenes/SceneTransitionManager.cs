using System.Collections;
using UnityEngine;

public class SceneTransitionManager : MonoBehaviour
{
    [Header("Scene Root")]
    public Transform scene1Root;

    [Header("Slide Settings")]
    public float sceneOffset = 50f;
    public float slideSpeed = 15f;

    private Transform scene2Root;
    private Vector3 targetPos;
    private bool sliding;


    private bool mapCreated;
    private bool mapIdle;
    private Coroutine idleCoroutine;


    private int slideDir = -1;

    //[SerializeField] private MenuManager pauseMenu;


    public void RequestMapTransition(int direction)
    {
        if (sliding) return;

        slideDir = direction;

        MenuManager.Instance.SetCanPause(false);

        if (!mapCreated)
        {
            mapCreated = true;
            LoadMap();
            return;
        }

        if (mapIdle)
        {
            RestartIdleTimer();
        }
    }

    void LoadMap()
    {
        PrefabLoader.Load("Map", prefab =>
        {
            scene2Root = Instantiate(prefab).transform;

            scene2Root.position =
                scene1Root.position + Vector3.left * sceneOffset * slideDir;

            targetPos = scene1Root.position;
            sliding = true;
        });
    }


    void Update()
    {
        if (!sliding || scene2Root == null) return;

        Vector3 move = Vector3.right * slideSpeed * Time.deltaTime * slideDir;
        scene1Root.position += move;
        scene2Root.position += move;

        bool reached =
            slideDir < 0
                ? scene2Root.position.x <= targetPos.x
                : scene2Root.position.x >= targetPos.x;

        if (!reached) return;

        FinishSlide();
    }

    void FinishSlide()
    {
        sliding = false;
        scene2Root.position = targetPos;

        Destroy(scene1Root.gameObject);
        scene1Root = scene2Root;
        scene2Root = null;

        if (mapCreated)
        {

            MenuManager.Instance.SetNextButtonAndPreviousButton(true);
            mapIdle = true;
            StartIdleTimer();
        }
        else
        {

            MenuManager.Instance.SetCanPause(true);
        }
    }


    void StartIdleTimer()
    {
        RestartIdleTimer();
    }

    void RestartIdleTimer()
    {
        if (idleCoroutine != null)
            StopCoroutine(idleCoroutine);

        idleCoroutine = StartCoroutine(MapIdleRoutine());
    }

    IEnumerator MapIdleRoutine()
    {
        yield return new WaitForSeconds(3f);

        mapIdle = false;
        mapCreated = false;

        MenuManager.Instance.SetNextButtonAndPreviousButton(false);

        LoadLevel();
    }


    void LoadLevel()
    {
        int level = LevelProgress.GetCurrentLevel();

        PrefabLoader.Load("Level_" + level, prefab =>
        {
            scene2Root = Instantiate(prefab).transform;

            scene2Root.position =
                scene1Root.position + Vector3.left * sceneOffset * slideDir;

            targetPos = scene1Root.position;
            sliding = true;
        });
    }


    public void ReplayScene()
    {
        if (sliding) return;

        // reset state
        sliding = false;
        mapCreated = false;
        mapIdle = false;

        MenuManager.Instance.SetCanPause(false);


        if (scene1Root != null)
            Destroy(scene1Root.gameObject);

        int level = LevelProgress.GetCurrentLevel();

        PrefabLoader.Load("Level_" + level, prefab =>
        {
            scene1Root = Instantiate(prefab).transform;

            scene1Root.position = Vector3.zero;

            // cho phép pause lại
            MenuManager.Instance.SetCanPause(true);
        });
    }
}
