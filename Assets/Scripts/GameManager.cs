using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int score = 0;
    private int highScore = 0;  // 최고 점수
    private int life = 3;

    public Text scoreText;  // 에디터에서 연결할 텍스트 컴포넌트
    public Text LifeText;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        highScore = PlayerPrefs.GetInt("HighScore", 0); // 이전 최고 점수 로드
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateLifeUI(life);
    }

    public void AddScore(int amount)
    {
        score += amount;

        // 최고 점수 갱신 및 저장
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        // 현재 점수 저장 (최종 점수를 오버씬에서 불러오기 위해)
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();

        UpdateScoreUI();
    }

    public void DecreaseLife(int amount)
    {
        life -= amount;
        if (life < 0)
            life = 0;
        UpdateLifeUI(life);

        if (life <= 0)
        {
            Over();
        }
    }

    private void Over()
    {
        // 게임오버 UI 갱신을 위한 점수 표시 등 업데이트
        UpdateScoreUI();

        // 게임오버 씬으로 씬 전환
        UnityEngine.SceneManagement.SceneManager.LoadScene("Over");
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    public void UpdateLifeUI(int life)
    {
        if (LifeText != null)
            LifeText.text = "Life : " + life;
    }
}