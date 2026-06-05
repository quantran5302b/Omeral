using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SetText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMeshProUGUI;

    // Update is called once per frame
    void Update()
    {
        this.GetLevel();
    }
    private void GetLevel()
    {
        int level = LevelProgress.GetCurrentLevel();
        if (level < 1)
        {
            level = 1;
        }
        textMeshProUGUI.text = "Level " + level.ToString();
    }
}