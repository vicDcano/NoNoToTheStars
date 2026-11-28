using UnityEngine;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyGreenBullet : MonoBehaviour
{
    [Header("GameObject")]
    public Rigidbody2D greenBullet;   

    public PlayerControls inputAction;

    private InputAction playerBullets;

[Header("Properties")]
    public float speed = 5f;
    public float destroyTime = 1f;

    void Awake()
    {
        inputAction = new PlayerControls();
    }

    private void OnEnable()
    {
        playerBullets = inputAction.Player.playerBullets;
        playerBullets.Enable();
        playerBullets.performed += GreenBulletSpawning;
    }

    private void OnDisable()
    {
        playerBullets.Disable();
    }

    private void GreenBulletSpawning(InputAction.CallbackContext context)
    {
        if(!context.performed) return;

        string key = context.control.name;

        if (key == "d" || key == "D")
        {
            Rigidbody2D rbObj = Instantiate(greenBullet, transform.position, Quaternion.identity);
            rbObj.linearVelocity = Vector2.left * speed;
            
            // Destroy(rbObj.gameObject, 1f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("GreenBullet"))
        {
            Destroy(collision.gameObject);
        }
    }
}
