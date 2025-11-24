using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class GameSceneLoader : MonoBehaviour
{
    public Button startButton;  // 게임 시작 버튼
    public Button exitButton;  // 게임 종료 버튼
    public Button goToStartButton;  // Start 씬으로 돌아가는 버튼

    void Start()
    {
        // 게임 시작 버튼에 클릭 이벤트 추가
        if (startButton != null)
            startButton.onClick.AddListener(OnGameStartButtonClicked);
        if (exitButton != null)
            exitButton.onClick.AddListener(OnGameExitButtonClicked);  // 종료 버튼 이벤트 연결
        if (goToStartButton != null)
            goToStartButton.onClick.AddListener(OnGoToStartButtonClicked);
    }

    // 게임 시작 버튼 클릭 시 씬을 전환
    public void OnGameStartButtonClicked()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnGameExitButtonClicked()
    {
        Debug.Log("게임 종료");
        Application.Quit();

        // Unity 에디터에서 테스트할 때 종료가 안되므로 아래 코드 추가
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // Start 버튼 클릭 시 Start 씬으로 전환
    public void OnGoToStartButtonClicked()
    {
        SceneManager.LoadScene("Start");
    }
}