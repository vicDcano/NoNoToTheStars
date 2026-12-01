/****************************************************************************************************************************************************************
* 
* Giving the players visual feedback in how they are doing with the selected song. Managing and showing their hardwork.
*
****************************************************************************************************************************************************************/

using UnityEngine;
using TMPro;

public class ScoreTracker : MonoBehaviour
{
    [Header("Score text mesh pro assets")]
    public TMP_Text perfectScore;
    public TMP_Text goodScore;
    public TMP_Text okayScore;
    public TMP_Text comboScore;

    [Header("Variables")]
    public int setPerfScore = 00;
    public int setGoodScore = 00;
    public int setOkayScore = 00;
    public int setComboScore = 00;
    public bool comboScoreVisible = false;



    void Awake()
    {
        perfectScore.text = "Perfect: \n" + setPerfScore;
        goodScore.text = "Perfect: \n" + setGoodScore;
        okayScore.text = "Perfect: \n" + setOkayScore;
        comboScore.text = "Perfect: \n" + setComboScore;

        if(comboScore == true)
        {
            comboScore.enabled = false; 
        }  
    }

    void FixedUpdate()
    {
        
    }

}
