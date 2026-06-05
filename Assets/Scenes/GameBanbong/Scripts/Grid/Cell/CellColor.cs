using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CellColor : MonoBehaviour
{
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    public void SetHighlight(bool highlight)
    {

        sr.color = highlight ? new Color(1f, 1f, 1f, 0.5f): new Color(1f, 1f, 1f, 0.1f) ;
    }
}
