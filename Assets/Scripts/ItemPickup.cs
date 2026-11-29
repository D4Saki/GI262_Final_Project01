using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [Header("Item Data")]
    [SerializeField] private Item itemData;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void OnValidate()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisuals();
    }

    private void Start()
    {
        UpdateVisuals();
    }

    // เผื่อกรณี MapGenerator เสกไอเทมขึ้นมากลางเกมแล้วส่งข้อมูลมาให้
    public void SetItem(Item newItem)
    {
        itemData = newItem;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (spriteRenderer != null && itemData != null && itemData.Icon != null)
        {
            spriteRenderer.sprite = itemData.Icon;
        }
    }

    public bool CanInteract() => itemData != null;

    public string GetInteractPrompt()
    {
        return itemData != null ? $"กด [E] เพื่อเก็บ {itemData.ItemName}" : "";
    }

    public void Interact(GameObject interactor)
    {
        if (itemData == null) return;

        Inventory inventory = interactor.GetComponent<Inventory>();
        if (inventory != null)
        {
            inventory.AddItem(itemData);
            Destroy(gameObject);
        }
    }
}