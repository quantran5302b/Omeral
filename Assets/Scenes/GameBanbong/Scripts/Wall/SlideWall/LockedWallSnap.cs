using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockedWallSnap : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject cell;
    void Awake()
    {
        transform.position = cell.transform.position;
    }


}
