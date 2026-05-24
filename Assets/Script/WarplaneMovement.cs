using UnityEngine;

public class WarplaneMovement : MonoBehaviour
{
    WarplaneAttributes wa;
    Rigidbody2D rb;
    void Start()
    {
        wa = GetComponent<WarplaneAttributes>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        rb.linearVelocityX = - wa.moveSpeed;
    }
}
