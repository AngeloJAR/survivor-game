using UnityEngine;

public class FoodResource : MonoBehaviour
{
    [SerializeField] private FoodType foodType = FoodType.Normal;
    [SerializeField] private int foodAmount = 5;

    public FoodType FoodType => foodType;
    public int FoodAmount => foodAmount;

    public int GetFood()
    {
        return foodAmount;
    }

    public FoodType GetFoodType()
    {
        return foodType;
    }

    public void SetFoodType(FoodType newType)
    {
        foodType = newType;
        ApplyVisual();
    }

    private void Awake()
    {
        ApplyVisual();
    }

    private void ApplyVisual()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) return;

        switch (foodType)
        {
            case FoodType.Fire:
                spriteRenderer.color = Color.red;
                break;

            case FoodType.Water:
                spriteRenderer.color = Color.blue;
                break;

            case FoodType.Earth:
                spriteRenderer.color = new Color(0.55f, 0.27f, 0.07f);
                break;

            case FoodType.Wind:
                spriteRenderer.color = Color.green;
                break;

            case FoodType.Poison:
                spriteRenderer.color = new Color(0.5f, 0f, 0.5f);
                break;

            case FoodType.Mental:
                spriteRenderer.color = Color.magenta;
                break;

            case FoodType.Normal:
            default:
                spriteRenderer.color = Color.white;
                break;
        }
    }
}