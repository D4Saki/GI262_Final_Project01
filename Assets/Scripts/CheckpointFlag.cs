using UnityEngine;

public class CheckpointFlag : MonoBehaviour
{
    public SpriteRenderer flagSprite; // (Optional) ลากรูปธงมาใส่เพื่อเปลี่ยนสีตอนเซฟติด
    public Color activatedColor = Color.green;
    private bool isActivated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated) return;

        if (collision.CompareTag("Player"))
        {
            PlayerStats stats = collision.GetComponent<PlayerStats>();
            if (stats != null)
            {
                isActivated = true;
                stats.SetCheckpoint(transform.position);
                if (flagSprite != null) flagSprite.color = activatedColor;
                Debug.Log("บันทึกจุด Checkpoint เรียบร้อย!");
            }
        }
    }
}