/****************************************************************************************************************************************************************
* 
* In this script we spawn and make the notes appear in the game accordingly to the spawn point location they are at
*
****************************************************************************************************************************************************************/

using UnityEngine;

public class Note : MonoBehaviour
{
    [Header("Note")]
    public string matchingTag;
    public string statueTag;
    public float speed = 7f;

    private SpriteRenderer spriteRenderer; // Needing this to help manage the control of the sprites appearing

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // In case the sprite render is null when spawning it will turn it true
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true; // Ensures the note is visible
        }
        
        // Gets and sets the position of the notes to be spawning from
         transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        // The paintball notes from the enemy is moving in the x-axis accordingly
        transform.Translate(Vector2.left * speed * Time.deltaTime, Space.World);
    }
}
