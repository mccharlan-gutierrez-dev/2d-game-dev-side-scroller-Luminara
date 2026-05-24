using UnityEngine;

public class Saw : MonoBehaviour
{
    int moveSpeed = 5;
    int direction = -1;

    Rigidbody2D rb;
   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void FixedUpdate()
    {
        rb.linearVelocityX = moveSpeed * direction;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Invert"))
        {
            direction *= -1;
        }
    }
}
