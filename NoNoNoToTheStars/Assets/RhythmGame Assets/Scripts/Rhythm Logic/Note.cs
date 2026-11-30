using UnityEngine;

public class Note : MonoBehaviour
{
    [Header("Note")]
    public string matchingTag;
    public string statueTag;
    public float speed = 7f;

    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true; // Ensures the note is visible
        }

         transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime, Space.World);
    }

    // private void ColisionEnter2D(Collision2D collision)
    // {
    //     if(collision.gameObject.CompareTag(matchingTag))
    //     {
    //         Destroy(collision.gameObject);
    //         Destroy(gameObject);
    //     }
    // }
}
