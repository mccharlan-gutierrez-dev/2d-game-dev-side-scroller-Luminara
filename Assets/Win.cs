using UnityEngine;

public class Win : MonoBehaviour
{
    public GameObject gameWinnerPanel;
    public AudioClip WinSFX;
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameManger.Instance.playSFX(WinSFX,1,transform);
        if (collision.gameObject.CompareTag("Player"))
        {
            
            gameWinner();
            animator.enabled = true;
        }
    }
    void gameWinner()
    {
        gameWinnerPanel.SetActive(true);
    }

}
