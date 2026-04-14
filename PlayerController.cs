using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float laneDistance = 2.5f;
    public float sideSpeed = 10f;
    public float jumpForce = 7f;
    public float gravity = -20f;

    private int targetLane = 1;
    private Vector3 targetPosition;
    private Vector3 velocity;
    private bool isGrounded = true;

    void Update()
    {
        HandleInput();
        CalculatePosition();
        ApplyMovement();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (targetLane > 0) targetLane--;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (targetLane < 2) targetLane++;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = jumpForce;
            isGrounded = false;
        }
    }

    private void CalculatePosition()
    {
        float targetX = (targetLane - 1) * laneDistance;
        targetPosition = new Vector3(targetX, transform.position.y, 0);

        if (!isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
            if (transform.position.y <= 0.05f && velocity.y < 0) 
            {
                transform.position = new Vector3(transform.position.x, 0, transform.position.z);
                velocity.y = 0;
                isGrounded = true;
            }
        }
    }

    private void ApplyMovement()
    {
        Vector3 nextPosition = Vector3.Lerp(transform.position, targetPosition, sideSpeed * Time.deltaTime);

        nextPosition.y += velocity.y * Time.deltaTime;

        transform.position = nextPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            FindObjectOfType<GameManager>().ShowGameOver();
        }

        if (other.CompareTag("Star"))
        {
            FindObjectOfType<ScoreManager>().AddStarBonus();
            Destroy(other.gameObject);
        }
    }
}