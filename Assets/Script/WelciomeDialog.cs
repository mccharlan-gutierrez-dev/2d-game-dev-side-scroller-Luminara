using UnityEngine;

public class WelciomeDialog : MonoBehaviour
{
    public GameObject dialog;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        dialog.SetActive(true);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        dialog.SetActive(false);
    }
}
