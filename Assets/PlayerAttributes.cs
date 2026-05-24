using UnityEngine;

public class PlayerAttributes : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    public float jumpLeft;
    public bool isDead;

    public Transform spawnPoint;

    public AudioClip jumpSFX1;
    public AudioClip jumpSFX2;
    public AudioClip deathSFX;
    public AudioClip collectSFX;

}
