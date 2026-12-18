using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private int score;
    private bool flag = true;

    public void addScore(int amount)
    {
        score += amount;
        flag = true;
    }

    private void Update()
    {
        if (flag)
        {
            UpdateScoreUI();
            flag = false;
        }
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }
}
