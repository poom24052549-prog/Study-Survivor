using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private Transform player;
    public float speed = 3f;

    void Start()
    {
        // หาตัวผู้เล่นอัตโนมัติ
        player = GameObject.Find("Player").transform; 
    }

    void Update()
    {
        // เดินเข้าหาผู้เล่นตลอดเวลา
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
    }
}