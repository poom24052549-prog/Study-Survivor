using System.Collections.Generic;
using UnityEngine;

public class OrbitManager : MonoBehaviour
{
    public GameObject orbitBulletPrefab; // ช่องใส่ Prefab กระสุนหมุน
    public float rotationSpeed = 150f;   // ความเร็วในการหมุนรอบตัว
    public float orbitRadius = 2f;       // ระยะห่างจากตัวละครผู้เล่น

    private int currentBulletCount = 0;
    private List<GameObject> activeBullets = new List<GameObject>();
    private Transform pivot;

    void Start()
    {
        // สร้างจุดหมุนตรงกลางตัวละคร
        GameObject pivotObj = new GameObject("OrbitPivot");
        pivotObj.transform.SetParent(transform);
        pivotObj.transform.localPosition = Vector3.zero;
        pivot = pivotObj.transform;
    }

    void Update()
    {
        // สั่งให้หมุนตลอดเวลา
        if (pivot != null)
        {
            pivot.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }

    // ฟังก์ชันเพิ่มกระสุน (UpgradeManager จะเป็นคนเรียกใช้)
    public void AddOrbitBullet()
    {
        if (currentBulletCount >= 8)
        {
            Debug.Log("กระสุนหมุนเต็ม 8 ลูกแล้ว!");
            return;
        }

        currentBulletCount++;
        
        GameObject newBullet = Instantiate(orbitBulletPrefab, pivot);
        activeBullets.Add(newBullet);
        
        RearrangeBullets(); // จัดเรียงตำแหน่งให้สวยงาม
    }

    void RearrangeBullets()
    {
        float angleStep = 360f / currentBulletCount;
        for (int i = 0; i < currentBulletCount; i++)
        {
            float angle = i * angleStep;
            Vector2 pos = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * orbitRadius;
            activeBullets[i].transform.localPosition = pos;
        }
    }
}