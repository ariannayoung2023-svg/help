using UnityEngine;

public class RightPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // 1) Create a variable of type SpriteRenderer
        SpriteRenderer sr;

        // 2) get a reference to our SpriteRenderer component
        sr = GetComponent<SpriteRenderer>();

        // 3) access the component
        sr.color = Color.blue;

    }
    void Update()
    {
        //transform.Translate(0.01f, 0f, 0f);

        AudioSource audioSource;

        // 2) get a refrence to our AudioSource
        audioSource = GetComponent<AudioSource>();

        if (Input.GetKey(KeyCode.UpArrow) && transform.position.y < 2.5f)
        {
            transform.Translate(0f, 0.1f, 0f);
            audioSource.Play();
        }

        else if (Input.GetKey(KeyCode.DownArrow) && transform.position.y > -2.5f)
        {
            transform.Translate(0f, -0.1f, 0f);
            audioSource.Play();
        }

        else
        {
            audioSource.Stop();
        }
    }
}
