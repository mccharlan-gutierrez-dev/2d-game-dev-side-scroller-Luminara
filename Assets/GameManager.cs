using TMPro;
using UnityEngine;

public class GameManger : MonoBehaviour
{
    public static GameManger Instance;
    public TextMeshProUGUI eggText;
    public int eggCollected = 0;

    //sound
    public GameObject SFXinstance;
    
    void Start()
    {
        if (Instance == null)
        {
            Instance = this;

        }
    }
    public void playSFX(AudioClip clip, int volume, Transform t)
    {
        AudioSource aud = Instantiate(SFXinstance, t.position, Quaternion.identity).GetComponent<AudioSource>();
        aud.clip = clip;
        aud.volume = volume;
        aud.Play();
    }
    
    // Update is called once per frame
    void Update()
    {
        eggText.text = eggCollected.ToString();
    }
}
