using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    public float range = 5f;
    private float nextFire;

    [Header("สถานะอัปเกรดปืน")]
    public float bulletSizeMultiplier = 1f; // ตัวคูณขนาดกระสุน
    public int pierceCount = 0;             // จำนวนการทะลุ
    public int extraBullets = 0;            // จำนวนกระสุนแถม (ลูกซอง)

    void Update()
    {
        if (Time.time > nextFire)
        {
            Transform target = FindClosestEnemy();
            if (target != null)
            {
                Shoot(target);
                nextFire = Time.time + fireRate;
            }
        }
    }

    Transform FindClosestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range);
        Transform closest = null;
        float minDist = Mathf.Infinity;
        foreach (var e in enemies)
        {
            if (e.CompareTag("Enemy"))
            {
                float dist = Vector2.Distance(transform.position, e.transform.position);
                if (dist < minDist) { closest = e.transform; minDist = dist; }
            }
        }
        return closest;
    }

    void Shoot(Transform target)
    {
        int playerAtk = GetComponent<CharacterStats>().attackPower;
        Vector2 baseDir = (target.position - transform.position).normalized;

        // คำนวณจำนวนกระสุนทั้งหมด และ องศาการกระจาย
        int totalBullets = 1 + extraBullets;
        float spreadAngle = 15f; // กระสุนจะกางออกทีละ 15 องศา
        float startAngle = -spreadAngle * (totalBullets - 1) / 2f;

        for (int i = 0; i < totalBullets; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            
            // 1. ส่งค่าดาเมจและทะลุเกราะไปให้กระสุน
            Bullet bScript = bullet.GetComponent<Bullet>();
            bScript.damage = playerAtk;
            bScript.pierceCount = pierceCount; 

            // 2. ปรับขนาดกระสุน
            bullet.transform.localScale = Vector3.one * bulletSizeMultiplier;

            // 3. ปรับทิศทางการยิงให้กางออก
            float currentAngle = startAngle + (i * spreadAngle);
            Vector2 dir = Quaternion.Euler(0, 0, currentAngle) * baseDir;
            
            bullet.GetComponent<Rigidbody2D>().velocity = dir * 10f;
        }
    }
}