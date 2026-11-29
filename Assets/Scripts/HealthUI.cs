using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerHealth playerHealth;
    public GameObject[] lifeIcons;

    void Update()
    {
        if (playerHealth == null || lifeIcons == null) return;

        int lives = playerHealth.currentLives;

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null)
            {
                lifeIcons[i].SetActive(i < lives);
            }
        }
    }
}