using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage;
    public int pierceCount = 0; // ตัวแปรเก็บว่าทะลุได้กี่ตัว

    void Start()
    {
        Destroy(gameObject, 3f); 
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Enemy"))
        {
            // ลดเลือดมอนสเตอร์
            CharacterStats enemyStats = hitInfo.GetComponent<CharacterStats>();
            if (enemyStats != null) enemyStats.TakeDamage(damage);
            
            // เช็คว่าทะลุได้ไหม
            if (pierceCount > 0)
            {
                pierceCount--; // ลดจำนวนการทะลุลง แล้วบินทะลุไปต่อ!
            }
            else
            {
                Destroy(gameObject); // ถ้าโควต้าทะลุหมดแล้ว ค่อยแตก
            }
        }
    }
}