using UnityEngine;
using UnityEngine.Events;

// Guarda la variable de vida que bajan los enemigos al llegar al final
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int lives = 20;

    public UnityEvent<int> onLivesChanged;
    public UnityEvent onGameOver;

    // Paneles de menu (registro, login, ubicacion): se cierran al entrar al juego
    [SerializeField] private GameObject[] menuPanels;

    public int Lives => lives;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 0f;   // el juego inicia detenido mientras se esta en el menu
    }

    private void Start()
    {
        onLivesChanged.Invoke(lives);
    }

    // Cierra los menus y despausa el juego
    public void StartGame()
    {
        foreach (GameObject panel in menuPanels)
        {
            if (panel != null) panel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void LoseLife(int amount)
    {
        if (lives <= 0) return;

        lives = Mathf.Max(0, lives - amount);
        onLivesChanged.Invoke(lives);

        if (lives == 0)
        {
            onGameOver.Invoke();
            Time.timeScale = 0f;
        }
    }
}
