using UnityEngine;

public class ConnectObjects: MonoBehaviour
{
    public Transform A;
    public Transform B;
    public Transform C;

    void Update()
    {
        C.position = (A.position + B.position) / 2f;
        Vector3 scale = C.localScale;
        if (A.position.y == B.position.y)
        {
            float distance = Mathf.Abs(A.position.x - B.position.x);
            scale.x = distance;
            transform.parent.Find("Wall").rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (A.position.x == B.position.x)
        {
            float distance = Mathf.Abs(A.position.y - B.position.y);
            scale.y = distance;
            transform.parent.Find("Wall").rotation = Quaternion.Euler(0, 0, 90);
        }
        C.localScale = scale;
    }
}