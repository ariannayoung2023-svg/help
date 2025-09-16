using UnityEngine;

public class LeftPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // 1) Create a variable of type SpriteRenderer
        SpriteRenderer sr;

        // 2) get a reference to our SpriteRenderer component
        sr = GetComponent<SpriteRenderer>();

        // 3) access the component
        sr.color = Color.red;

    }
    void Update()
    {
        //transform.Translate(0.01f, 0f, 0f);

        // 1) create a variable of type AudioSource
        AudioSource audioSource;

        // 2) get a refrence to our AudioSource
        audioSource = GetComponent<AudioSource>();

        if (Input.GetKey(KeyCode.W) && transform.position.y < 2.5f) //|| Input.GetKey(KeyCode.S
        {
            transform.Translate(0f, 0.1f, 0f);
            audioSource.Play(); // 3) access the component
        }

        else if (Input.GetKey(KeyCode.S) && transform.position.y > -2.5f)
        {
            transform.Translate(0f, -0.1f, 0f);
            audioSource.Play();
        }
        else
        {
            audioSource.Stop(); // 3) access the component
        }


       
        /*else
        {
            audioSource.Stop(); // 3) access the component
        }*/
    }
}
