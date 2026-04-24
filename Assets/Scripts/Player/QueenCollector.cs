using UnityEngine;

public class QueenCollector : MonoBehaviour
{
    private ColonyInventory inventory;

    private void Awake()
    {
        inventory = GetComponent<ColonyInventory>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        FoodResource food = collision.GetComponent<FoodResource>();
        if (food == null) return;

        int amount = food.GetFood();

        if (inventory != null)
        {
            inventory.AddFood(amount);
        }

        Destroy(collision.gameObject);
    }
}