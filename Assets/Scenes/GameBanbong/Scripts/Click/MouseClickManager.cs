using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseClickManager : MonoBehaviour
{
    void Update()
    {
        
        if (Input.GetMouseButtonDown(0) && !MenuManager.Instance.isPaused)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                Iclickable clickable = hit.collider.GetComponent<Iclickable>();
                if (clickable != null)
                {
                    clickable.Onclick();
                }
            }
        }
    } 
}
