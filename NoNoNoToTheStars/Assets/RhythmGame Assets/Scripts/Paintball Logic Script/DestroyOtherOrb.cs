/****************************************************************************************************************************************************************
* 
* In this script we monitor the paintballs when they collide and interact with each other.
* we also use this script to differentiate what each paintball does what and look out for.
* Example: Can this paintball hit the statue? Yes it can and if still alive destroy paintball
* This is how we manage and customize the colliding object if they have the same tag or has a specific role
* This script also calls out and uses the Score Detectiton script where we pull the location where the two objects hit each other
* When two objects hit each other on a specific location on the game, it should update the score board
*
****************************************************************************************************************************************************************/

using UnityEngine;

public class DestroyOtherOrb : MonoBehaviour
{
    public bool canDefaceSatue = false; // This is for paintballs to be able to attack the statue and destroy itself

    private ScoreDetection score; // Access to the enum and the reference used
    private bool destroyNote = false; // Seeing if the notes are destroyed by player and enemy

    // When the paintball meets with their corresponding color via the tag system in unity
    private void OnTriggerEnter2D(Collider2D collision)
    {
        ScoreDetection clone = collision.GetComponent<ScoreDetection>(); // Collect the gameobject that was collided with on here first

        // If note null lets copy the score it was landed and pass it to our variable of score
        if(clone != null)
        {
            score = clone;
            return;
        }

        // When we collide the other paint orb, we make a temp copy of it and its componenet
        DestroyOtherOrb other = collision.GetComponent<DestroyOtherOrb>();

        if (other != null)
        {
            // So we do not duplicate
            if (other.destroyNote)
            {
                return;
            }

            // We set both collided objects into true thus avoiding duplicates and issues that may arrise
            destroyNote = true;
            other.destroyNote = true;

            // We want to see where we collided at so we made a activeArea variable to see where the collision happen
            ScoreDetection activeArea;

            // While score and the the other gameobject gets the acitve area that occured the collision we set the active area to them
            if(score != null)
            {
                activeArea = score;
            } 
            
            else
            {
                activeArea = other.score;
            }

            // Making sure we check that we have both the ScoreTracker and activeArea variables and asset to activate the rest
            if(activeArea != null && ScoreTracker.Instance != null)
            {
                // If the collision that happens in a perfect area then it be a perfect score
                if(activeArea.areaNames == ScoreDetection.AreaNames.Perfect)
                {
                    ScoreTracker.Instance.PerfectHit();
                }

                if(activeArea.areaNames == ScoreDetection.AreaNames.Good)
                {
                    ScoreTracker.Instance.GoodHit();
                }

                if(activeArea.areaNames == ScoreDetection.AreaNames.Okay)
                {
                    ScoreTracker.Instance.OkayHit();
                }
                // If player misses we treat both bad areas and the statue as a miss hit
                else
                {
                    ScoreTracker.Instance.MissHit();
                }
                    
            }

            // We destroy both objects right away
            Destroy(other.gameObject);
            Destroy(gameObject);
            return; // We continue on making sure we do not break the game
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

    // This void function is to make sure we stop right away from doing duplicate scoring to occur or any other errors that could happen
    // We make sure that they are scored oncee
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision != null || score != null)
        {
            return;
        }

        if(collision.GetComponent<ScoreDetection>() == score)
        {
            score = null;
        }
    }


}
