using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class RedBulletSpawn : MonoBehaviour
{
    [Header("GameObject")]
    public Rigidbody2D redBullet;   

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
        playerBullets.performed += RedBulletSpawning;
    }

    private void OnDisable()
    {
        playerBullets.Disable();
    }

    private void RedBulletSpawning(InputAction.CallbackContext context)
    {
        if(!context.performed) return;

        string key = context.control.name;

        if (key == "s" || key == "S")
        {
            Rigidbody2D rbObj = Instantiate(redBullet, transform.position, Quaternion.identity);
            rbObj.linearVelocity = transform.right * speed;

            
            // Destroy(rbObj.gameObject, 1f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("RedBullet"))
        {
            Destroy(collision.gameObject);
        }
    }

}
