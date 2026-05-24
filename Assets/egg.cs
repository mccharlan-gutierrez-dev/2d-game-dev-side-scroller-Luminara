using UnityEngine;

public class egg : MonoBehaviour
{
    public GameObject collectedParticles;
    public AudioClip collectSFX;
    PlayerAttributes pa;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManger.Instance.playSFX(collectSFX, 1, transform);
            GameObject p = Instantiate(collectedParticles,transform.position,Quaternion.identity);
            Destroy(gameObject);
            Destroy(p, .60f);
            GameManger.Instance.eggCollected += 1;
            
        }
    }
}
