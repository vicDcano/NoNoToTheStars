/****************************************************************************************************************************************************************
* 
* In this script notes from the player is projected with no rhythm
* It is up to the player to play to the beat and know what color they are shooting
*
****************************************************************************************************************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBeatNote : MonoBehaviour
{
    [Header("GameObject")]
    public Rigidbody2D paintBall;

    public PlayerControls inputAction; // Calling out the Action Control feature of Unity 6

    private InputAction playerBullets;

    [Header("Properties")]
    public float speed = 5f; //Variable to change the speed of the paintball for the song
    public float destroyTime = 1f; // A variable to adjust the lifespan of the paintball
    public string keyPress; // String variable to get the assign key that needs to be press

    // When the game starts we set the controller
    void Awake()
    {
        inputAction = new PlayerControls();
    }

    // The following two voids make sure that the controls and input work
    private void OnEnable()
    {
        playerBullets = inputAction.Player.playerBullets;
        playerBullets.Enable();
        playerBullets.performed += PaintSpawning;
    }

    private void OnDisable()
    {
        playerBullets.Disable();
    }

    /*
     * In this void function we are able to detect the player pressing the 'S' in their keyboard
     * When the the keyboard button is press, it shall Instantiate the red bullet from the position
     * of the spawn point and moves to the right direction
     */
    private void PaintSpawning(InputAction.CallbackContext context)
    {
        // If there is no action being performed return nothing
        if(!context.performed) return;

        // If the action is performed in context then it shall see if match with the correct key pressed string
        // That we set up in the inpector to know what object prefab we have to spawn
        if(context.performed && context.control.name == keyPress)
        {
            // Moves the game object across the x-axis and a fixed y-axis via the spawn point
            Rigidbody2D obj = Instantiate(paintBall, transform.position, Quaternion.identity);
            obj.linearVelocity = Vector2.right * Mathf.Abs(speed);
            
             // Later needs to be adjusted with the flow of the tempo and speed
            Destroy(obj.gameObject, destroyTime);
        }
    }
}
