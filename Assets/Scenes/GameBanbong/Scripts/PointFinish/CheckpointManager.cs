using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField]private List<CheckpointCtrl> allCheckpoints = new List<CheckpointCtrl>();

    [SerializeField] private int currentLevelNumber;
    private void Start()
    {
        CheckpointCtrl[] foundCheckpoints = GetComponentsInChildren<CheckpointCtrl>();

        if (foundCheckpoints.Length == 0)
        {
            Debug.Log("Không tìm thấy checkpoint");
            return;
        }

        for (int i = 0; i < foundCheckpoints.Length; i++)
        {
            CheckpointCtrl cp = foundCheckpoints[i];
            cp.Checkpoint.SetManager(this);
            cp.Checkpoint.checkpointID = i;
            allCheckpoints.Add(cp);
        }
    }
    public void CheckWinCondition()
    {
            if (allCheckpoints.Count == 0) return;
        int completedCount = allCheckpoints.Count(cp => cp.Checkpoint.isCompleted);

        if (completedCount == allCheckpoints.Count)
        {
            this.CheckFinish();

        }
        else
        {
            MenuManager.Instance.SetPointFinish(false);
        }
    }
    public void CheckFinish()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_Victory,0.3f);
        MenuManager.Instance.SetPointFinish(true);
    }
}