using UnityEngine;

public class SmoothDamp : MonoBehaviour
{
    public Vector3 positionC = new Vector3(0, -2, 0);
    public Vector3 positionD = new Vector3(0, 2, 0);
    public float smoothTime = 0.5f;

    private Vector3 velocity = Vector3.zero;
    private bool movingToD = true;

    void Update()
    {
        if (movingToD)
            transform.position = Vector3.SmoothDamp(transform.position, positionD, ref velocity, smoothTime);
        else
            transform.position = Vector3.SmoothDamp(transform.position, positionC, ref velocity, smoothTime);

        float distance = Vector3.Distance(transform.position, movingToD ? positionD : positionC);
        if (distance < 0.01f)
        {
            movingToD = !movingToD;
            velocity = Vector3.zero;
        }
    }
}
