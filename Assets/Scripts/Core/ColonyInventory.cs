using UnityEngine;

public class ColonyInventory : MonoBehaviour
{
    [Header("Basic Food")]
    [SerializeField] private int normalFood = 0;

    [Header("Elemental Food")]
    [SerializeField] private int fireFood = 0;
    [SerializeField] private int waterFood = 0;
    [SerializeField] private int earthFood = 0;
    [SerializeField] private int windFood = 0;
    [SerializeField] private int poisonFood = 0;
    [SerializeField] private int mentalFood = 0;

    public int Food => normalFood;

    public int NormalFood => normalFood;
    public int FireFood => fireFood;
    public int WaterFood => waterFood;
    public int EarthFood => earthFood;
    public int WindFood => windFood;
    public int PoisonFood => poisonFood;
    public int MentalFood => mentalFood;

    public void AddFood(int amount)
    {
        AddFood(FoodType.Normal, amount);
    }

    public void AddFood(FoodType type, int amount)
    {
        switch (type)
        {
            case FoodType.Fire:
                fireFood += amount;
                Debug.Log("Comida fuego total: " + fireFood);
                break;

            case FoodType.Water:
                waterFood += amount;
                Debug.Log("Comida agua total: " + waterFood);
                break;

            case FoodType.Earth:
                earthFood += amount;
                Debug.Log("Comida tierra total: " + earthFood);
                break;

            case FoodType.Wind:
                windFood += amount;
                Debug.Log("Comida viento total: " + windFood);
                break;

            case FoodType.Poison:
                poisonFood += amount;
                Debug.Log("Comida veneno total: " + poisonFood);
                break;

            case FoodType.Mental:
                mentalFood += amount;
                Debug.Log("Comida mental total: " + mentalFood);
                break;

            case FoodType.Normal:
            default:
                normalFood += amount;
                Debug.Log("Comida normal total: " + normalFood);
                break;
        }
    }

    public bool SpendFood(int amount)
    {
        if (normalFood < amount) return false;

        normalFood -= amount;
        Debug.Log("Comida normal total: " + normalFood);
        return true;
    }

    public bool SpendFood(FoodType type, int amount)
    {
        switch (type)
        {
            case FoodType.Fire:
                if (fireFood < amount) return false;
                fireFood -= amount;
                Debug.Log("Comida fuego total: " + fireFood);
                return true;

            case FoodType.Water:
                if (waterFood < amount) return false;
                waterFood -= amount;
                Debug.Log("Comida agua total: " + waterFood);
                return true;

            case FoodType.Earth:
                if (earthFood < amount) return false;
                earthFood -= amount;
                Debug.Log("Comida tierra total: " + earthFood);
                return true;

            case FoodType.Wind:
                if (windFood < amount) return false;
                windFood -= amount;
                Debug.Log("Comida viento total: " + windFood);
                return true;

            case FoodType.Poison:
                if (poisonFood < amount) return false;
                poisonFood -= amount;
                Debug.Log("Comida veneno total: " + poisonFood);
                return true;

            case FoodType.Mental:
                if (mentalFood < amount) return false;
                mentalFood -= amount;
                Debug.Log("Comida mental total: " + mentalFood);
                return true;

            case FoodType.Normal:
            default:
                return SpendFood(amount);
        }
    }

    public bool SpendCombinedFood(int normalAmount, FoodType elementalType, int elementalAmount)
    {
        if (normalFood < normalAmount) return false;

        bool hasElemental = elementalType switch
        {
            FoodType.Fire => fireFood >= elementalAmount,
            FoodType.Water => waterFood >= elementalAmount,
            FoodType.Earth => earthFood >= elementalAmount,
            FoodType.Wind => windFood >= elementalAmount,
            FoodType.Poison => poisonFood >= elementalAmount,
            FoodType.Mental => mentalFood >= elementalAmount,
            _ => true
        };

        if (!hasElemental) return false;

        normalFood -= normalAmount;

        switch (elementalType)
        {
            case FoodType.Fire:
                fireFood -= elementalAmount;
                break;
            case FoodType.Water:
                waterFood -= elementalAmount;
                break;
            case FoodType.Earth:
                earthFood -= elementalAmount;
                break;
            case FoodType.Wind:
                windFood -= elementalAmount;
                break;
            case FoodType.Poison:
                poisonFood -= elementalAmount;
                break;
            case FoodType.Mental:
                mentalFood -= elementalAmount;
                break;
        }

        Debug.Log("Comida normal total: " + normalFood);
        Debug.Log(elementalType + " total: " + GetFoodAmount(elementalType));
        return true;
    }

    public int GetFoodAmount(FoodType type)
    {
        return type switch
        {
            FoodType.Fire => fireFood,
            FoodType.Water => waterFood,
            FoodType.Earth => earthFood,
            FoodType.Wind => windFood,
            FoodType.Poison => poisonFood,
            FoodType.Mental => mentalFood,
            _ => normalFood
        };
    }
}