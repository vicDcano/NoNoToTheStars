/****************************************************************************************************************************************************************
* 
* In this script we monitor and analyze the behavior in which we can detect the lifesapn of the statue.
* The logic is that when the collision happens and the statue still has remaining lives left,
* then it still stands till it hits ZERO.
*
****************************************************************************************************************************************************************/

using UnityEngine;

public class StatueHealthMonitor : MonoBehaviour
{

    [Header("Health Value")]
    public static int health = 3;
    public int damageInTake = 1; // In case we want to be unforgiving increase the damage could be done to the statue

    public static int SetHealth()
    {
        return health;
    }

    public static int CurrentHealth()
    {
        return health;
    }

    // Call this function when the damage is taken in subtracting itself from the global variable
    public void TakeDamage(int damage)
    {
        health -= damage; //minus the global health with the damage intake

        // If health becomes 0 then it shall destroy the game object that it is attach to aka the statue
        if(health == 0)
        {
            Destroy(gameObject);
        }
    }

    // Collision detection when the paintballs hit the statue
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Calls the function and subtracts the health away with the damgeInTake integer
        TakeDamage(damageInTake);
    }
}
