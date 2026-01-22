using UnityEngine;

public class PlayerMovementLabyrinthe : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 spawnPosition;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = transform.position;
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveX, moveY);
        rb.linearVelocity = movement * speed;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("Object pickedup !");

        if (other.gameObject.CompareTag("Wall"))
        {
            transform.position = spawnPosition;
        }
    }
}

