using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text coinsText;
    public TMP_Text timeText;

    private int score = 0;
    private int coins = 0;
    private float timeLeft = 400f;

    void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft < 0)
            timeLeft = 0;

        timeText.text = "TIME: " + Mathf.FloorToInt(timeLeft);
        scoreText.text = "SCORE: " + score;
        coinsText.text = "COINS: " + coins;
    }

    public void AddCoin()
    {
        coins++;
        score += 100;
    }
}