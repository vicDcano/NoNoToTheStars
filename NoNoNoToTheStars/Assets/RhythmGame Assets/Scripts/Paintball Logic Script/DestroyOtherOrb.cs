/****************************************************************************************************************************************************************
* 
* In this script we monitor the paintballs when they collide and interact with each other.
* we also use this script to differentiate what each paintball does what and look out for.
* Example: Can this paintball hit the statue? Yes it can and if still alive destroy paintball
* This is how we manage and customize the colliding object if they have the same tag or has a specific role
*
****************************************************************************************************************************************************************/

using UnityEngine;

public class DestroyOtherOrb : MonoBehaviour
{
    public string matchingTag; // Getting the inspector string of what is needed to destroy

    public bool canDefaceSatue = false; // This is for paintballs to be able to attack the statue and destroy itself

    // When the paintball meets with their corresponding color via the tag system in unity
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // When the two orbs of the same color collide
        if(collision.gameObject.CompareTag(matchingTag))
        {
            Destroy(collision.gameObject);
        }

        // Making sure that the statue is not destroyed and only destroy itself the paintball
        if(canDefaceSatue == true && collision.gameObject.CompareTag("Statue"))
        {
            Destroy(gameObject);
        }

        else
        {
            Destroy(gameObject, 7f); //in case the statue is dead and gone, we kill the orbs
        }
    }

    
}
