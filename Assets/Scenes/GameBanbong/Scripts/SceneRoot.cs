using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneRoot : MonoBehaviour
{
    public GridManagerStatic gridManager;

    private void Awake()
    {
        this.LoadGridManager();
    }

    private void LoadGridManager()
    {
        if (this.gridManager != null) return;
        this.gridManager = GetComponentInChildren<GridManagerStatic>();
    }
}
