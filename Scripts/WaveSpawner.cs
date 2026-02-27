using System.Collections;
using UnityEngine;
using TMPro;

[System.Serializable]
public class QuizQuestion
{
    public string question;
    public string choice0; 
    public string choice1; 
    public string choice2; 
    public int correctChoiceIndex; 
}

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    
    public UpgradeManager upgradeManager; 

    [Header("การตั้งค่า Wave")]
    public int currentWave = 1;
    public int baseEnemyCount = 10;
    public int extraEnemiesPerWave = 5;
    public float timeBetweenWaves = 30f; 
    public float spawnRadius = 10f;
    public float spawnDelay = 0.5f;

    [Header("ดีบัฟจากเกม (UpgradeManager จะมาแก้ตรงนี้)")]
    public float enemyHpMultiplier = 1f; // ตัวคูณเลือดมอนสเตอร์
    public int startWaveDamage = 0;      // ดาเมจที่โดนตอนเริ่มเวฟ

    [Header("UI และคำถาม")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI timerText;
    public GameObject quizPanel;         
    public TextMeshProUGUI questionText; 
    public TextMeshProUGUI choice0Text; 
    public TextMeshProUGUI choice1Text; 
    public TextMeshProUGUI choice2Text; 
    public QuizQuestion[] questions;     

    private bool hasAnswered = false;
    private int currentCorrectIndex;

    void Start()
    {
        Time.timeScale = 1f; 
        if (quizPanel != null) quizPanel.SetActive(false); 
        if (timerText != null) timerText.text = "";
        StartCoroutine(StartWaveCycle());
    }

    IEnumerator StartWaveCycle()
    {
        while (true)
        {
            if (waveText != null) waveText.text = "Wave: " + currentWave;
            
            // --- ทำงานของดีบัฟ "เริ่มเวฟเจ็บตัว" ---
            if (startWaveDamage > 0 && player != null)
            {
                player.GetComponent<CharacterStats>().TakeDamage(startWaveDamage);
                Debug.Log("ดีบัฟทำงาน: โดนโจมตีตอนเริ่มเวฟ!");
            }

            int enemiesToSpawn = baseEnemyCount + ((currentWave - 1) * extraEnemiesPerWave);

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(spawnDelay);
            }

            while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
            {
                yield return new WaitForSeconds(0.5f);
            }

            yield return StartCoroutine(QuizPhase());
            currentWave++;
        }
    }

    IEnumerator QuizPhase()
    {
        if (questions == null || questions.Length == 0) yield break; 

        int randomIndex = Random.Range(0, questions.Length);
        if (questionText != null) questionText.text = questions[randomIndex].question;
        if (choice0Text != null) choice0Text.text = questions[randomIndex].choice0;
        if (choice1Text != null) choice1Text.text = questions[randomIndex].choice1;
        if (choice2Text != null) choice2Text.text = questions[randomIndex].choice2;
        currentCorrectIndex = questions[randomIndex].correctChoiceIndex;

        if (quizPanel != null) quizPanel.SetActive(true); 
        Time.timeScale = 0f; 
        hasAnswered = false;

        float countdown = timeBetweenWaves;
        while (countdown > 0 && !hasAnswered)
        {
            if (timerText != null) timerText.text = "เวลาตอบคำถาม: " + Mathf.CeilToInt(countdown).ToString();
            countdown -= Time.unscaledDeltaTime; 
            yield return null;
        }

        if (!hasAnswered)
        {
            if (upgradeManager != null) upgradeManager.ShowUpgrades(false);
        }

        if (quizPanel != null) quizPanel.SetActive(false); 
        if (timerText != null) timerText.text = "";
    }

    public void AnswerQuiz(int playerChoiceIndex)
    {
        if (hasAnswered) return; 
        hasAnswered = true;

        if (playerChoiceIndex == currentCorrectIndex)
        {
            if (upgradeManager != null) upgradeManager.ShowUpgrades(true);
        }
        else
        {
            if (upgradeManager != null) upgradeManager.ShowUpgrades(false);
        }
    }

    void SpawnEnemy()
    {
        if (player == null || enemyPrefab == null) return; 
        Vector2 spawnDirection = Random.insideUnitCircle.normalized;
        Vector2 spawnPos = (Vector2)player.position + (spawnDirection * spawnRadius);
        
        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        
        // --- ทำงานของดีบัฟ "มอนถึกขึ้น" ---
        CharacterStats enemyStats = enemy.GetComponent<CharacterStats>();
        if (enemyStats != null)
        {
            enemyStats.maxHealth = Mathf.RoundToInt(enemyStats.maxHealth * enemyHpMultiplier);
            enemyStats.currentHealth = enemyStats.maxHealth;
        }
    }
}