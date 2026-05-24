using UnityEngine;

public class BombMovement : MonoBehaviour
{
    BombAttributes ba;
    Rigidbody2D rb;
    float horizontal;
    void Start()
    {
        ba = GetComponent<BombAttributes>();
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 15f);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        rb.linearVelocityX = -ba.moveSpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
