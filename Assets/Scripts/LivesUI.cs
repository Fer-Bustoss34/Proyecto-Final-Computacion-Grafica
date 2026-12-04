using UnityEngine;

public class LivesUI : MonoBehaviour
{
    public static LivesUI Instance;

    [SerializeField] private GameObject[] hearts;

    private void Awake()
    {
        Instance = this;
    }

    public void SetLives(int lives)
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].SetActive(i < lives);
    }
}