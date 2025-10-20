using UnityEngine;

public class Lerp : MonoBehaviour
{
    public Vector3 positionA = new Vector3(-3, 0, 0);
    public Vector3 positionB = new Vector3(3, 0, 0);
    public float speed = 1f;

    private float t = 0f;
    private bool movingToB = true;

    void Update()
    {
        t += Time.deltaTime * speed;

        if (movingToB)
            transform.position = Vector3.Lerp(positionA, positionB, t);
        else
            transform.position = Vector3.Lerp(positionB, positionA, t);

        if (t >= 1f)
        {
            t = 0f;
            movingToB = !movingToB;
        }
    }
}

