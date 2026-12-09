/****************************************************************************************************************************************************************
* 
* Giving the players visual feedback in how they are doing with the selected song. Managing and showing their hardwork.
*
****************************************************************************************************************************************************************/

using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreTracker : MonoBehaviour
{
    public static ScoreTracker Instance;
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
        Instance = this;
        perfectScore.text = "Perfect: \n" + setPerfScore;
        goodScore.text = "Good: \n" + setGoodScore;
        okayScore.text = "Okay: \n" + setOkayScore;
        comboScore.text = "Combo: \n" + setComboScore;

        if(comboScore == true)
        {
            comboScore.enabled = false; 
        }  
    }

    public void ScoreUpdate()
    {
        perfectScore.text = "Perfect: \n" + setPerfScore;
        goodScore.text = "Good: \n" + setGoodScore;
        okayScore.text = "Okay: \n" + setOkayScore;

        if(setComboScore > 3)
        {
            ComboChain();
        }
    }

    public void ComboChain()
    {
        if(comboScoreVisible == false && setComboScore >= 3)
        {
            comboScore.enabled = true;
        }

        if(comboScoreVisible == true)
            comboScore.text = "Combo: \n" + setComboScore;
    }

    public void PerfectHit()
    {
        setPerfScore+=1;

        setComboScore+=1;

        ScoreUpdate();
    }

    public void GoodHit()
    {
        setGoodScore+=1;

        setComboScore+=1;

        ScoreUpdate();
    }

    public void OkayHit()
    {
        setOkayScore+=1;

        ScoreUpdate();
    }

    public void MissHit()
    {
        setComboScore = 0;

        if(comboScoreVisible == true) comboScore.enabled = false;

        ScoreUpdate();
    }

}
