using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText; // Поле для отображения рекорда
    
    private float score;
    private float highScore;

    void Start()
    {
        // Загрузка рекорда при старте. Если ключа "HighScore" нет, вернет 0.
        highScore = PlayerPrefs.GetFloat("HighScore", 0f);
        UpdateHighScoreUI();
    }

    void Update()
    {
        score += Time.deltaTime;
        UpdateUI();
    }

    public void AddStarBonus()
    {
        score += 10f;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Очки: " + Mathf.FloorToInt(score).ToString();
    }

    void UpdateHighScoreUI()
    {
        highScoreText.text = "Рекорд: " + Mathf.FloorToInt(highScore).ToString();
    }

    // Этот метод нужно вызывать строго в момент смерти (столкновения)
    public void CheckAndSaveHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat("HighScore", highScore);
            PlayerPrefs.Save(); // Принудительная запись на диск
            UpdateHighScoreUI();
        }
    }
}