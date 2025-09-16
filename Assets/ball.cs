using UnityEngine;

public class ball : MonoBehaviour
{
    public float moveSpeed = .3f;
    private Vector2 currentDirection = Vector2.left;
    private Rigidbody2D rb;
    public float speedIncreaseAmount = .001f;
    void Start()
    {
    SpriteRenderer sr;
    rb = GetComponent<Rigidbody2D>();
        // 2) get a reference to our SpriteRenderer component
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //float around screen slightly
        //transform.Translate(0.01f, .01f, 0f);
        //transform.Translate(currentDirection * moveSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        AudioSource audioSource;
        audioSource = GetComponent<AudioSource>();
        audioSource.Play(); // ensure looping and play on awake are disabled


/*
        if (collision.gameObject.CompareTag("player"))
        {
            Vector2 currentVelocity = rb.linearVelocity;
// Invert the horizontal direction
            currentDirection.x *= -1;
            currentDirection.y *= -1;
            rb.linearVelocity = currentVelocity.normalized * (currentVelocity.magnitude + speedIncreaseAmount);

        }
*/
        //if the ball collides, then it translates in the opposite direction?????
    }
    
}
