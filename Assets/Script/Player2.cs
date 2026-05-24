using UnityEngine;

public class Player2 : MonoBehaviour
{
    Rigidbody2D rb;
    PlayerAttributes pa;
    Animator animation;
    float horizontal;
    bool isAppearing = true;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        pa = GetComponent<PlayerAttributes>();
        animation = GetComponent<Animator>();
        Invoke("stopAppearing", 1);
    }

    void stopAppearing()
    {
        isAppearing = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isAppearing) {
            return;
                }
        horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal < 0) transform.localScale = new Vector2(-1,1);
        else if (horizontal > 0) transform.localScale = new Vector2(1,1);

        if (horizontal != 0) animation.SetBool("isRunning", true);
        else animation.SetBool("isRunning", false);

        animation.SetBool("isRunning", horizontal != 0);
        animation.SetBool("isFalling", rb.linearVelocityY < -0.05f);

        if (Input.GetKeyDown(KeyCode.W) && pa.jumpLeft > 0)
        {
            rb.AddForceY(pa.jumpForce, ForceMode2D.Impulse);
            animation.SetTrigger("jump");
            pa.jumpLeft--;
        }
    }
    private void FixedUpdate()
    {
        rb.linearVelocityX = horizontal * pa.moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            pa.jumpLeft = 2;
        }
    }
}
