using System.Collections;
using TMPro;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    private InputHandler _inputHandler;
    
    private void OnEnable()
    {
        FirstTimeCheck.SetFirstTime(false);
        _inputHandler = FindAnyObjectByType<InputHandler>();
        int finalScore = FindAnyObjectByType<ScoreCounter>().GetScore();
        _scoreText.text = "Final Score: " + finalScore.ToString();
        StartCoroutine(PauseBeforeReset());
    }

    private IEnumerator PauseBeforeReset()
    {
       yield return new WaitForSeconds(0.5f);
       _inputHandler.OnShiftLane += ResetGame;
    }

    private void ResetGame(int shiftDirection)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene
            (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        _inputHandler.OnShiftLane -= ResetGame;
    }

    
}
