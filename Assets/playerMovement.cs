using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class playerMovement : MonoBehaviour
{
    
    
    Rigidbody2D rb;
    Animator animator;
    PlayerAttributes pa;

    float horizontal;

    public bool isMobile;
    public bool canMove = true;
    bool isAppearing = true;
    
    
    public GameObject gameOverPanel;
    public int maxLives = 3;
    int currentLives;

    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        pa = GetComponent<PlayerAttributes>();
        currentLives = maxLives;
        Invoke("stopAppearing", 1);
       
    }

    void stopAppearing()
    {
        isAppearing = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(!canMove || isAppearing)
        {
            animator.SetBool("isRunning", false);
           
            return;
        }
        if(!isMobile) horizontal = Input.GetAxisRaw("Horizontal");
        

        if (horizontal < 0) transform.localScale = new Vector2(-1, 1);
        else if (horizontal > 0) transform.localScale = new Vector2(1, 1);

        //running animation
        if (horizontal != 0) animator.SetBool("isRunning", true);
        else animator.SetBool("isRunning", false);

        //falling animation
        animator.SetBool("isRunning", horizontal != 0);
        animator.SetBool("isFalling", rb.linearVelocityY < -0.05f);

        if (Input.GetKeyDown(KeyCode.W) )
        {
            jump();
        }
    }
    public void moveLeft()
    {
        horizontal = -1;
        Debug.Log("move LEFT");

    }
    public void moveRight()
    {
        horizontal = 1;
    }
    public void moveStop()
    {
        horizontal = 0;
    }
    public void jump()
    {
        if(pa.jumpLeft > 0)
        {
            rb.linearVelocityY = 0;
            rb.AddForceY(pa.jumpForce, ForceMode2D.Impulse);
            pa.jumpLeft--;
            if (pa.jumpLeft == 0)
            {
                GameManger.Instance.playSFX(pa.jumpSFX2, 1, transform);
                animator.SetTrigger("jump");
            }
            else
            {
                GameManger.Instance.playSFX(pa.jumpSFX1, 1, transform);
                animator.SetTrigger("jump");
            }

        }
    }
    private void FixedUpdate()
    {
        if(!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocityX = horizontal * pa.moveSpeed;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {

        //jumpLeft reset = 2
        if (collision.CompareTag("Ground"))
        {
            pa.jumpLeft = 2;
        }
        if (collision.CompareTag("win"))
        {
            canMove = false;
            rb.linearVelocity = Vector2.zero;
           
           
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            Die();
        }
        if (collision.gameObject.CompareTag("spike"))
        {
            Die();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("spike"))
        {
            Die();
        }
    }
    void Die()
    {
        if (pa.isDead) return;
        pa.isDead = true;
        animator.ResetTrigger("jump");
        animator.SetTrigger("death");
        horizontal = 0;
        rb.linearVelocity =  Vector2.zero;
        rb.gravityScale = 0;


        GameManger.Instance.playSFX(pa.deathSFX, 1, transform);

        currentLives--;

        if(currentLives > 0)
        {
            Invoke("reSpawn", 1.5f);
        }
        else
        {
            Invoke("ShowGameOver", 1.5f);
        }
        
    }

    void ShowGameOver()
    {
        animator.ResetTrigger("jump");
        animator.SetTrigger("death");
        gameOverPanel.SetActive(true);
    }

    void reSpawn()
    {
        pa.isDead = false;
        transform.position = pa.spawnPoint.position;
        transform.localScale = new Vector2(1, 1);
        rb.gravityScale = 1;
    }

}
