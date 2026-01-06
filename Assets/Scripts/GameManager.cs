using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI powerText;
    private int score = 0;

    public float gameSpeed = 3f;
    public float maxSpeed = 15f;
    public float minSpeed = 1f;

    private void Awake()
    {
        Instance = this;    
    }

    private void Start()
    {
        UpdateScoreText();
    }

    public void ShowPowerText(string message, Color color ,float duration)
    {
        StopCoroutine("PowerUpTextRoutine");
        StartCoroutine(PowerTextRoutine(message, color , duration));
    }

    private IEnumerator PowerTextRoutine(string message, Color color, float duration)
    {
        powerText.text = message;
        powerText.color = color;
        powerText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        powerText.gameObject.SetActive(false);
    }

    public void IncreaseSpeed(float amount)
    {
        gameSpeed += amount;
        if (gameSpeed > maxSpeed)
            gameSpeed = maxSpeed;
    }

    public void DecreaseSpeed(float amount)
    {
        gameSpeed -= amount;
        if (gameSpeed < minSpeed)
            gameSpeed = minSpeed;
    }

    public void TemporarySpeedBoost(float amount, float duration)
    {
        StartCoroutine(SpeedBoostRoutine(amount, duration));
    }

    public void TemporarySpeedDown(float amount, float duration)
    {
        StartCoroutine(SpeedDownRoutine(amount, duration));
    }

    private IEnumerator SpeedBoostRoutine(float amount, float duration)
    {
        IncreaseSpeed(amount);
        yield return new WaitForSeconds(duration);
        DecreaseSpeed(amount); 
    }

    private IEnumerator SpeedDownRoutine(float amount, float duration)
    {
        DecreaseSpeed(amount);
        yield return new WaitForSeconds(duration);
        IncreaseSpeed(amount); 
    }


    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }


    public void UpdateScoreText()
    {
        scoreText.text = " " + score;
    }
}
