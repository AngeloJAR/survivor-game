using TMPro;
using UnityEngine;

public class ColonyHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private TextMeshProUGUI workersText;
    [SerializeField] private TextMeshProUGUI eggsText;
    [SerializeField] private TextMeshProUGUI nestText;
    [SerializeField] private TextMeshProUGUI elementalFoodText;

    private ColonyInventory colonyInventory;
    private QueenNestBuilder queenNestBuilder;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            colonyInventory = player.GetComponent<ColonyInventory>();
            queenNestBuilder = player.GetComponent<QueenNestBuilder>();
        }
    }

    private void Update()
    {
        UpdateFood();
        UpdateWorkers();
        UpdateEggs();
        UpdateNest();
        UpdateElementalFood();
    }

    private void UpdateFood()
    {
        if (foodText == null) return;

        int food = colonyInventory != null ? colonyInventory.NormalFood : 0;
        foodText.text = "Comida normal: " + food;
    }

    private void UpdateWorkers()
    {
        if (workersText == null) return;

        WorkerAnt[] workers = FindObjectsByType<WorkerAnt>(FindObjectsSortMode.None);
        workersText.text = "Obreras: " + workers.Length;
    }

    private void UpdateEggs()
    {
        if (eggsText == null) return;

        AntEgg[] eggs = FindObjectsByType<AntEgg>(FindObjectsSortMode.None);
        eggsText.text = "Huevos: " + eggs.Length;
    }

    private void UpdateNest()
    {
        if (nestText == null) return;

        bool hasNest = false;

        if (queenNestBuilder != null)
        {
            hasNest = queenNestBuilder.GetCurrentNest() != null;
        }

        nestText.text = hasNest ? "Nido: Construido" : "Nido: No creado";
    }

    private void UpdateElementalFood()
    {
        if (elementalFoodText == null) return;

        if (colonyInventory == null)
        {
            elementalFoodText.text = "";
            return;
        }

        elementalFoodText.text =
            "Fuego: " + colonyInventory.FireFood +
            "\nAgua: " + colonyInventory.WaterFood +
            "\nTierra: " + colonyInventory.EarthFood +
            "\nViento: " + colonyInventory.WindFood +
            "\nVeneno: " + colonyInventory.PoisonFood +
            "\nMental: " + colonyInventory.MentalFood;
    }
}