using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameGoal : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("ชื่อของ Panel หน้าต่างจบด่านที่อยู่ภายใต้ Canvas")]
    public string uiPanelName = "EndGameUI";
    public GameObject stageClearUI;

    private bool isTriggered = false; // กันชนซ้ำหลายรอบ

    private void Start()
    {
        // ค้นหา UI จบด่านจาก Canvas อัตโนมัติ (รองรับกรณี Object ถูกเสกจาก Prefab)
        if (stageClearUI == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                Transform uiTransform = canvas.transform.Find(uiPanelName);
                if (uiTransform != null)
                {
                    stageClearUI = uiTransform.gameObject;
                }
            }
        }

        // บังคับปิด UI ไว้ก่อนตอนเริ่มด่าน เผื่อลืมกดปิดใน Inspector
        if (stageClearUI != null)
        {
            stageClearUI.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTriggered) return;

        if (collision.CompareTag("Player"))
        {
            isTriggered = true;
            Debug.Log("เคลียร์ด่านสำเร็จ (Stage Clear)!");

            if (stageClearUI != null)
            {
                stageClearUI.SetActive(true); // เรียกหน้าต่าง UI End Game ทันที
                Time.timeScale = 0f;          // หยุดเวลาในเกม
                PauseMenu.GameIsPaused = true; // ล็อกการควบคุมของ Player
            }
            else
            {
                Debug.LogWarning($"ไม่พบ UI ชื่อ '{uiPanelName}' ใน Canvas! ระบบจะโหลดด่านใหม่แทน");
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}