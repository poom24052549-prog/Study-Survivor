using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum UpgradeType
{
    Buff_Speed, Buff_Atk, Buff_AtkSpeed, Buff_MaxHP, Buff_Orbit, Buff_Barrier, 
    Buff_BulletSize, Buff_Pierce, Buff_ExtraBullet, 
    Debuff_Speed, Debuff_AtkSpeed, Debuff_Atk, 
    Debuff_EnemyHP, Debuff_BulletSize, Debuff_StartHP
}

[System.Serializable]
public class UpgradeCard
{
    public string cardName;           
    [TextArea] public string desc;    
    public UpgradeType type;          
}

public class UpgradeManager : MonoBehaviour
{
    [Header("UI หน้าเลือกการ์ด")]
    public GameObject upgradePanel;
    public TextMeshProUGUI[] cardNameTexts; 
    public TextMeshProUGUI[] cardDescTexts; 

    [Header("ฐานข้อมูลการ์ด")]
    public List<UpgradeCard> allBuffs;
    public List<UpgradeCard> allDebuffs;

    private List<UpgradeCard> currentChoices = new List<UpgradeCard>();

    [Header("เชื่อมต่อตัวละคร")]
    public PlayerController playerMovement;
    public AutoShooter playerShooter;
    public CharacterStats playerStats; 
    public OrbitManager orbitManager; 
    
    // ไว้ดึงค่ามอนสเตอร์มาจาก WaveSpawner
    public WaveSpawner waveSpawner; 

    private int buffSpeedStacks = 0;
    private int buffAtkStacks = 0;

    void Start()
    {
        if (upgradePanel != null) upgradePanel.SetActive(false);
    }

    public void ShowUpgrades(bool isBuff)
    {
        if (upgradePanel != null) upgradePanel.SetActive(true);
        currentChoices.Clear();

        List<UpgradeCard> pool = new List<UpgradeCard>(isBuff ? allBuffs : allDebuffs);

        for (int i = 0; i < 3; i++)
        {
            if (pool.Count > 0)
            {
                int rand = Random.Range(0, pool.Count);
                currentChoices.Add(pool[rand]);
                pool.RemoveAt(rand);
            }
        }

        for (int i = 0; i < 3; i++)
        {
            if (i < currentChoices.Count)
            {
                cardNameTexts[i].text = currentChoices[i].cardName;
                cardDescTexts[i].text = currentChoices[i].desc;
            }
        }
    }

    public void SelectCard(int cardIndex)
    {
        if (cardIndex >= currentChoices.Count) return;

        ApplyUpgrade(currentChoices[cardIndex].type);

        if (upgradePanel != null) upgradePanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    void ApplyUpgrade(UpgradeType type)
    {
        switch (type)
        {
            // --- 3 บัฟใหม่ ---
            case UpgradeType.Buff_BulletSize:
                playerShooter.bulletSizeMultiplier += 0.5f; 
                break;
            case UpgradeType.Buff_Pierce:
                playerShooter.pierceCount += 1; 
                break;
            case UpgradeType.Buff_ExtraBullet:
                playerShooter.extraBullets += 1;
                playerShooter.fireRate *= 1.03f; // ยิงช้าลง 3%
                break;

            // --- 3 ดีบัฟใหม่ ---
            case UpgradeType.Debuff_EnemyHP:
                if (waveSpawner != null) waveSpawner.enemyHpMultiplier += 0.2f; 
                break;
            case UpgradeType.Debuff_BulletSize:
                playerShooter.bulletSizeMultiplier = Mathf.Max(0.5f, playerShooter.bulletSizeMultiplier - 0.2f); 
                break;
            case UpgradeType.Debuff_StartHP:
                if (waveSpawner != null) waveSpawner.startWaveDamage += 5; 
                break;

            // (ของเก่าที่เคยทำไว้ ผมเก็บไว้ให้เหมือนเดิมครับ ไม่หายแน่นอน!)
            case UpgradeType.Buff_Orbit:
                if (orbitManager != null) orbitManager.AddOrbitBullet();
                break;
            case UpgradeType.Buff_Speed:
                if (buffSpeedStacks < 6) { buffSpeedStacks++; playerMovement.moveSpeed *= 1.06f; if (buffSpeedStacks == 6) StartCoroutine(SpeedMaxBonus()); }
                break;
            case UpgradeType.Buff_Atk:
                buffAtkStacks++; playerStats.attackPower = Mathf.CeilToInt(playerStats.attackPower * 1.03f); if (buffAtkStacks % 3 == 0) { playerStats.maxHealth += 10; playerStats.currentHealth += 10; }
                break;
            case UpgradeType.Buff_AtkSpeed: playerShooter.fireRate *= 0.95f; break;
            case UpgradeType.Buff_MaxHP: playerStats.maxHealth += 20; playerStats.currentHealth += 20; break;
            case UpgradeType.Debuff_AtkSpeed: playerShooter.fireRate *= 1.08f; break;
            case UpgradeType.Debuff_Speed: playerMovement.moveSpeed *= 0.995f; break;
            case UpgradeType.Debuff_Atk: playerStats.attackPower = Mathf.FloorToInt(playerStats.attackPower * 0.95f); if (playerStats.attackPower < 1) playerStats.attackPower = 1; break;
        }
    }

    IEnumerator SpeedMaxBonus()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f); 
            float originalFireRate = playerShooter.fireRate;
            playerShooter.fireRate /= 2f; 
            yield return new WaitForSeconds(5f); 
            playerShooter.fireRate = originalFireRate; 
        }
    }
}