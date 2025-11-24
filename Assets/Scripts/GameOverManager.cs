using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public Text finalScoreText;   // 최종 점수 텍스트
    public Text highScoreText;    // 최고 점수 텍스트

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (finalScoreText != null)
            finalScoreText.text = "최종 점수 : " + finalScore;

        if (highScoreText != null)
            highScoreText.text = "최고 점수 : " + highScore;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
