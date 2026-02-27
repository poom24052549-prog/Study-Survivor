using UnityEngine;
using UnityEngine.SceneManagement; // ใช้สำหรับการโหลดฉากใหม่

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    void Start()
    {
        // ซ่อนหน้าต่าง Game Over ตอนเริ่มเกม
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    // ฟังก์ชันนี้จะถูกเรียกตอนที่ผู้เล่นตาย
    public void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        
        // หยุดเวลาในเกมทั้งหมด (มอนสเตอร์จะหยุดเดิน กระสุนจะหยุดวิ่ง)
        Time.timeScale = 0f; 
    }

    // ฟังก์ชันนี้จะเอาไว้ผูกกับปุ่ม "เริ่มเล่นใหม่"
    public void RestartGame()
    {
        // สำคัญมาก! ต้องให้เวลากลับมาเดินปกติก่อนโหลดฉาก ไม่งั้นเปิดมาฉากใหม่เกมจะค้าง
        Time.timeScale = 1f; 
        
        // โหลดฉากปัจจุบันขึ้นมาใหม่ทั้งหมด (รีเซ็ตทุกอย่าง)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}