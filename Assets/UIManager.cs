using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    [SerializeField] TMPro.TextMeshProUGUI healthText;
    [SerializeField] TMPro.TextMeshProUGUI killCountText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdatePlayerHealth(int currentHealth, int maxHealth)
    {
        healthText.text = $"Health: {currentHealth} / {maxHealth}";
    }

    public void UpdateKillCount(int killCount)
    {
        killCountText.text = $"Kill Count: {killCount}";
    }
}
