using UnityEngine;
using TMPro; // Necesario para TextMeshPro [3, 4]
using UnityEngine.SceneManagement; // Para gestionar el cambio de escenas [5, 6]

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // Instancia estática para acceso global [1, 7]

    [Header("Interfaz de Usuario")]
    [SerializeField] private TextMeshProUGUI scoreText; // Texto de puntuación [4, 8]
    [SerializeField] private TextMeshProUGUI timeText;  // Texto del temporizador [4]
    [SerializeField] private GameObject gameOverPanel; // El panel de Game Over [9, 10]

    private int score = 0;           // Contenedor para la puntuación [11, 12]
    private float timeElapsed = 0f;  // Contenedor para el tiempo transcurrido [11, 13]
    private bool isPlaying = true;   // Estado para saber si el juego sigue activo [11]

    private void Awake()
    {
        // Configuración del Singleton e inicialización del tiempo [1, 14]
        if (instance == null) instance = this;
        Time.timeScale = 1f; // Asegura que el juego no empiece pausado [15, 16]
    }

    private void Update()
    {
        if (isPlaying)
        {
            // Incrementa el tiempo usando el tiempo real por fotograma [17]
            timeElapsed += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    // Función pública para sumar puntos desde la burbuja [3, 18]
    public void AddScore(int points)
    {
        score += points;
        if (scoreText != null)
        {
            scoreText.text = "score: " + score.ToString(); // Actualiza el texto visual [19, 20]
        }
    }

    private void UpdateTimerUI()
    {
        // Formatea el tiempo en minutos y segundos [20]
        int minutes = Mathf.FloorToInt(timeElapsed / 60);
        int seconds = Mathf.FloorToInt(timeElapsed % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Se llama cuando una burbuja se escapa [21, 22]
    public void TriggerGameOver()
    {
        isPlaying = false;
        Time.timeScale = 0f; // Pausa el movimiento y las físicas [15, 23]

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Muestra el panel visual [9, 16]
        }
    }

    // Función para el botón del menú [6, 24]
    public void VolverAlMenu()
    {
        Time.timeScale = 1f; // IMPORTANTE: Reestablecer el tiempo antes de cambiar de escena [15, 16]
        SceneManager.LoadScene("NombreDeTuMenu"); // Carga la escena de inicio [25, 26]
    }
}