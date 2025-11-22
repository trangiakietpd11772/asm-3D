using UnityEngine;
using TMPro; // nếu dùng TextMeshPro
using UnityEngine.UI; // nếu dùng UI Text bình thường

public class KillCounter : MonoBehaviour
{
    public int kills = 0;

    [Header("UI")]
    public TextMeshProUGUI killText; // hoặc public Text killText; nếu dùng UI Text

    void Start()
    {
        UpdateUI();
    }

    public void AddKill(int amount = 1)
    {
        kills += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (killText != null)
            killText.text = "Kills: " + kills;
    }

    public void ResetKills()
    {
        kills = 0;
        UpdateUI();
    }
}

