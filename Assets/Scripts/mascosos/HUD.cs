using TMPro;
using UnityEngine;

// Se conecta a los UnityEvents de GameManager y WaveSpawner desde el inspector
public class HUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    private WaveSpawner waveSpawner;

    private void Start()
    {
        waveSpawner = FindAnyObjectByType<WaveSpawner>();
    }

    // Actualiza los contadores leyendo los valores reales del juego
    private void Update()
    {
        if (GameManager.Instance != null) SetLives(GameManager.Instance.Lives);
        if (waveSpawner != null) SetWave(waveSpawner.CurrentWave);
    }

    public void SetLives(int value) => livesText.text = "Vidas: " + value;
    public void SetWave(int value) => waveText.text = "Oleada " + value;
    public void ShowGameOver() => gameOverPanel.SetActive(true);
    public void ShowVictory() => victoryPanel.SetActive(true);
}
