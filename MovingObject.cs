using UnityEngine;

public class MovingObject : MonoBehaviour
{
    [Header("Settings")]
    public float destroyBoundary = -15f;

    void Update()
    {
        float currentSpeed = GameManager.GlobalSpeed;

        transform.Translate(Vector3.up * currentSpeed * Time.deltaTime);

        if (transform.position.y < destroyBoundary)
        {
            Destroy(gameObject);
        }
    }
}