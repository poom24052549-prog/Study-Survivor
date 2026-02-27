using System.Collections;
using UnityEngine;

public class OrbitBullet : MonoBehaviour
{
    public int damage = 20;           // พลังโจมตีของลูกกลมๆ
    public float cooldownTime = 12f;  // เวลาคูลดาวน์ก่อนจะกลับมาใหม่ (12 วินาที)
    private bool isReady = true;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // ถ้ากระสุนกำลังคูลดาวน์อยู่ หรือชนสิ่งที่ไม่ใช่ศัตรู ให้ข้ามไปเลย
        if (!isReady || !hitInfo.CompareTag("Enemy")) return;

        // สั่งลดเลือดศัตรู
        CharacterStats enemyStats = hitInfo.GetComponent<CharacterStats>();
        if (enemyStats != null)
        {
            enemyStats.TakeDamage(damage);
        }

        // ชนเสร็จปุ๊บ สั่งให้กระสุนหายไปพักฟื้น 12 วินาที
        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        isReady = false;
        if (spriteRenderer != null) spriteRenderer.enabled = false; // ซ่อนรูปภาพ
        if (col != null) col.enabled = false;                       // ปิดการชน (ทะลุผ่าน)

        yield return new WaitForSeconds(cooldownTime); // รอ 12 วินาที

        // กลับมาทำงานใหม่!
        isReady = true;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (col != null) col.enabled = true;
    }
}