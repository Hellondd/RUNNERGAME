using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject gameOverPanel; // Сюда перетяни панель из Hierarchy
    public GameObject Text1;
    public GameObject Text2;

    [Header("Difficulty Settings")]
    public float initialSpeed = 10f;     // Стартовая скорость
    public float speedMultiplier = 0.2f; // На сколько растет скорость в секунду
    public float maxSpeed = 30f;        // Максимальный предел скорости

    // Статическая переменная, которую видит скрипт MovingObject
    public static float GlobalSpeed;

    void Awake()
    {
        // Устанавливаем начальную скорость сразу при загрузке
        GlobalSpeed = initialSpeed;
    }

    void Start()
    {
        // Убедимся, что время идет
        Time.timeScale = 1;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Если игра не на паузе, увеличиваем скорость
        if (Time.timeScale > 0)
        {
            if (GlobalSpeed < maxSpeed)
            {
                GlobalSpeed += speedMultiplier * Time.deltaTime;
            }
        }
    }

    public void ShowGameOver()
    {
        FindObjectOfType<ScoreManager>().CheckAndSaveHighScore();
        
        Text1.SetActive(false);
        
        gameOverPanel.SetActive(true);
        Time.timeScale = 0; // Останавливаем движение


    }

    public void RestartGame()
    {
        // Сброс GlobalSpeed перед перезагрузкой не обязателен, 
        // так как Awake сделает это сам, но для надежности:
        GlobalSpeed = initialSpeed;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}