using UnityEngine;
using UnityEngine.SceneManagement; 

public class CharacterStats : MonoBehaviour
{
    public OrbitManager orbitManager;
    [Header("ตั้งค่าสถานะ")]
    public int maxHealth = 100;    // เลือดสูงสุด
    public int currentHealth;      // เลือดปัจจุบัน
    public int attackPower = 10;   // พลังโจมตี

    void Start()
    {
        currentHealth = maxHealth;
    }

    // ฟังก์ชันรับความเสียหาย
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(gameObject.name + " โดนโจมตี! เลือดเหลือ: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // ฟังก์ชันตอนตาย
    void Die()
    {
        if (gameObject.CompareTag("Player"))
        {
            Debug.Log("ผู้เล่นตายแล้ว!");
            GameOverManager gm = FindObjectOfType<GameOverManager>();
            if (gm != null)
            {
                gm.ShowGameOver();
            }
        }
        else if (gameObject.CompareTag("Enemy"))
        {
            // ถ้าเป็นมอนสเตอร์ให้ทำลายตัวเองทิ้ง
            Destroy(gameObject); 
        }
    }

    // ==========================================
    // [แก้ไขใหม่] ใช้ OnTriggerEnter2D แทน เพื่อให้ทำงานกับ Is Trigger ได้
    // ==========================================
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // ถ้า "ตัวเราคือมอนสเตอร์" และ "พุ่งไปแตะโดนผู้เล่น"
        if (gameObject.CompareTag("Enemy") && hitInfo.gameObject.CompareTag("Player"))
        {
            // 1. ดึงสคริปต์เลือดของผู้เล่นมา
            CharacterStats playerStats = hitInfo.gameObject.GetComponent<CharacterStats>();
            if (playerStats != null)
            {
                // ลดเลือดผู้เล่น ตามพลังโจมตีของมอนสเตอร์ตัวนี้
                playerStats.TakeDamage(attackPower);
            }

            // 2. มอนสเตอร์ระเบิดตัวเองตายทันที!
            Die(); 
        }
    }
}