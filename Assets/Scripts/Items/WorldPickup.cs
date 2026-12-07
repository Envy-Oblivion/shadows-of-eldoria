using UnityEngine;

public class WorldPickup : MonoBehaviour
{
    [SerializeField] private string itemId = "herb";
    [SerializeField] private int quantity = 1;
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 startPosition;

    private void Start() => startPosition = transform.position;

    private void Update()
    {
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        InventorySystem inventory = other.GetComponentInParent<InventorySystem>();
        if (inventory == null) return;
        if (inventory.AddItem(itemId, quantity)) Destroy(gameObject);
    }
}