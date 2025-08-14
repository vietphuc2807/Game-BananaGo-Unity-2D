using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Score")]
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public float plusDuration = 1.5f;
    private Coroutine plusCoroutine;

    [Header("Hearts")]
    public int maxHearts = 3;
    private int currentHearts;
    public Image[] heartImages; // Mảng ảnh trái tim

    [Header("Game Over Popup")]
    public GameObject gameOverPopup;
    public TextMeshProUGUI currentScoreText;
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        currentHearts = maxHearts;
        UpdateHeartsUI();
    }

    public void AddScore(int amount)
    {
        score += amount;

        if (score < 0)
            score = 0;

        scoreText.text = "Score: " + score.ToString();

        if (plusCoroutine != null)
        {
            StopCoroutine(plusCoroutine);
            plusCoroutine = null;
        }

        plusCoroutine = StartCoroutine(ShowPlus(amount));
    }

    private IEnumerator ShowPlus(int amount)
    {
        string sign = amount > 0 ? "+" : "";

        // Đổi màu chữ: Xanh khi cộng, Đỏ khi trừ
        if (amount > 0)
            scoreText.color = Color.green;
        else if (amount < 0)
            scoreText.color = Color.red;
        else
            scoreText.color = Color.white;

        scoreText.text = $"Score: {score} ({sign}{amount})";

        yield return new WaitForSeconds(plusDuration);

        // Trả màu chữ về trắng
        scoreText.color = Color.white;
        scoreText.text = $"Score: {score}";

        plusCoroutine = null;
    }

    public void LoseHeart()
    {
        currentHearts--;
        if (currentHearts < 0) currentHearts = 0;

        UpdateHeartsUI();

        if (currentHearts <= 0)
        {
            GameOver();
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentHearts)
                heartImages[i].gameObject.SetActive(true); // hiện tim
            else
                heartImages[i].gameObject.SetActive(false); // ẩn tim
        }
    }

    void GameOver()
    {
        SoundManager.Instance.StopMusic("monkey_island_band_loop");
        SoundManager.Instance.PlaySFX("total_fail_quiet");

        scoreText.gameObject.SetActive(false);

        Time.timeScale = 0f; // dừng game

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        gameOverPopup.SetActive(true);
        currentScoreText.text = "Score: " + score;
        highScoreText.text = "High Score: " + highScore;
    }

    public void RestartGame()
    {
        SoundManager.Instance.PlaySFX("click");

        Time.timeScale = 1f; 

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}

