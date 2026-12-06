using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    // Estatica: conserva el puntaje al cambiar de escena
    public static int TotalScore = 0;

    [SerializeField] private TMP_Text scoreText;

    private int _levelStartScore;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _levelStartScore = TotalScore;
        UpdateUI();
    }

    public void AddPoints(int points)
    {
        TotalScore += points;
        UpdateUI();
    }

    // Se usa cuando el jugador reaparece y los enemigos reviven
    public void ResetToLevelStart()
    {
        TotalScore = _levelStartScore;
        UpdateUI();
    }

    public static void ResetAll()
    {
        TotalScore = 0;
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "PUNTOS: " + TotalScore;
    }
}