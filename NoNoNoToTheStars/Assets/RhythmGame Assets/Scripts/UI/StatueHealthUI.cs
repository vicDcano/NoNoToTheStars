/****************************************************************************************************************************************************************
* 
* Handling the Satue UI for visual effect of how the health of the statue is doing.
* It is a visual queue for the player to be aware and quide them in their progress in the song.
*
****************************************************************************************************************************************************************/

using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StatueHealthUI : MonoBehaviour
{
    [Header("GameObject")]
    public GameObject statue; // Game object of the statue with its scripts [Might delete later if not needed later on]
    public Slider healthSlider; // UI element

    // When the game is awake, set the slider to the value of the statue
    void Awake()
    {
        int hp = StatueHealthMonitor.SetHealth();
        healthSlider.value = hp; 
    }

    // Update when it is needed to show that the statue health is running low
    void FixedUpdate()
    {
        healthSlider.value = StatueHealthMonitor.CurrentHealth();
    }


    
}
