using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    public GameObject bomb;

    public float startDelay = 1f;
    public float spawnInterval = 3f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnBomb), startDelay, spawnInterval);
       
    }

    void SpawnBomb()
    {
        Vector3 spawnPos = transform.position;
        Instantiate(bomb, spawnPos, Quaternion.identity);
       
    }
    private void FixedUpdate()
    {

       
    }

}