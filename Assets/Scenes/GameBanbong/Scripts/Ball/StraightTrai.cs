using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(LineRenderer))]
public class StraightTrail : MonoBehaviour
{
    private LineRenderer line;
    private List<Vector3> points = new List<Vector3>();

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.startWidth = 0.01f;
        line.endWidth = 0.01f;
        line.startColor = Color.white;
        line.endColor = Color.white;

 
        points.Add(transform.position);
        line.positionCount = 1;
        line.SetPosition(0, transform.position);
 
    }

    void Update()
    {
        Vector3 currentPos = transform.position;
        if (points.Count == 0 || Vector3.Distance(points[points.Count - 1], currentPos) > 0.05f)
        {
            points.Add(currentPos);
            line.positionCount = points.Count;
            line.SetPosition(points.Count - 1, currentPos);
        }
    }
}
