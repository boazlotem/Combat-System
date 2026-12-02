using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Health playerHealth;
    public EnemySpawner spawner;
    public TMP_Text resultText;
    public string winMessage = "You Won";
    public string loseMessage = "You Lose";

    private Health enemyHealth;
    private bool gameOver;

    void Start()
    {
        if (playerHealth == null)
        {
            Debug.LogError(name + ": player Health is not assigned.");
            return;
        }

        if (spawner == null)
        {
            Debug.LogError(name + ": spawner is not assigned.");
            return;
        }

        if (resultText == null)
        {
            Debug.LogError(name + ": result text is not assigned.");
            return;
        }

        resultText.gameObject.SetActive(false);

        EnemyController enemy = spawner.GetSpawnedEnemy();
        if (enemy == null)
        {
            Debug.LogError(name + ": spawner did not create an enemy.");
            return;
        }

        enemyHealth = enemy.GetComponent<Health>();
        if (enemyHealth == null)
        {
            Debug.LogError(name + ": the spawned enemy has no Health component.");
        }
    }

    void Update()
    {
        if (gameOver || playerHealth == null || enemyHealth == null || resultText == null)
        {
            return;
        }

        if (enemyHealth.IsDead())
        {
            ShowResult(winMessage);
        }
        else if (playerHealth.IsDead())
        {
            ShowResult(loseMessage);
        }
    }

    private void ShowResult(string message)
    {
        gameOver = true;
        resultText.text = message;
        resultText.gameObject.SetActive(true);
    }
}