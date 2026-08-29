using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int health = 10;
    public Text healthText;
    public int score = 0;
    public Text scoreText;

    public GameObject gameOverScreen;
    public bool isGameOver = false;
    
    // define particle system variable
    public ParticleSystem prtclSystem;
    // public virusSpawnerScript virusSpawner;
    // public virus4Script virusP;
    public float gameDifficulty = 1.0f;
    private int lastHealth = 39;

    public HealthBarUI healthBar;

    private void Start()
    {
        // healthText.text = health.ToString();
        // scoreText.text = score.ToString();
        healthBar.SetHealth(health);
    }

    public void addScore(int scoreToAdd)
    {
        if (isGameOver)
        {
            return;
        }
        // increase score
        score = score + scoreToAdd;
        // update score text
        scoreText.text = score.ToString();
    }

    public void addHealth(int healthToAdd)
    {
        if (isGameOver)
        {
            return;
        }
        health = health + healthToAdd;
        healthText.text = health.ToString();
        healthBar.SetHealth(health);

        if (health <= 0)
        {
            gameOver();
        }

        // get the spawn rate of the spawner
        // float spawnRate = virusSpawner.spawnRate;
        var emission = prtclSystem.emission;
        // float virusSpeed = virusP.speed;

        // don't let game difficulty be less than 1.0f and never change it back down
        if (health > lastHealth)
        {
            lastHealth = health;
            gameDifficulty = health / 40.0f; // 1.0 at health 40, 2 at health 80, 3 at health 120, 4 at health 160, 5 at health 200
        }
        if (gameDifficulty < 1.0f)
        {
            gameDifficulty = 1.0f;
        }
        if (gameDifficulty > 5.0f)
        {
            gameDifficulty = 5.0f;
        }

        // change the emission rate based on health. Double every time gameDifficulty increases
        // if gameDifficulty is 1, emission rate is 2
        // if gameDifficulty is 2, emission rate is 4
        // if gameDifficulty is 3, emission rate is 8
        // if gameDifficulty is 4, emission rate is 16
        // if gameDifficulty is 5, emission rate is 32
        // if gameDifficulty is greater than 5, emission rate is 64
        emission.rateOverTime = 2 * Mathf.Pow(2, Mathf.FloorToInt(gameDifficulty) - 1);
        if (emission.rateOverTime.constant < 64)
        {
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(2 * Mathf.Pow(2, Mathf.FloorToInt(gameDifficulty) - 1));
        }
        else
        {
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(64);
        }

    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        isGameOver = false;
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        isGameOver = true;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");     
    }

}
