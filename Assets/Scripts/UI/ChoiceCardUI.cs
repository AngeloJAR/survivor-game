using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChoiceCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Button button;

    private ChoiceData data;
    private Action<ChoiceData> onSelected;
    private Nest currentNest;

    public void Setup(ChoiceData choiceData, Nest nest, Action<ChoiceData> callback)
    {
        data = choiceData;
        onSelected = callback;
        currentNest = nest;

        titleText.text = data.title;
        descriptionText.text = data.description;

        UpdateCostAndState();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
    }

    private void UpdateCostAndState()
    {
        if (currentNest == null)
        {
            button.interactable = false;
            return;
        }

        ColonyInventory inventory = currentNest.GetInventory();

        if (inventory == null)
        {
            button.interactable = false;
            return;
        }

        bool canAfford = CanAfford(inventory);

        button.interactable = canAfford;

        if (costText != null)
        {
            costText.text = GetCostText();
            costText.color = canAfford ? Color.white : Color.red;
        }
    }

    private bool CanAfford(ColonyInventory inventory)
    {
        switch (data.workerType)
        {
            case WorkerType.Fire:
                return inventory.NormalFood >= 10 && inventory.FireFood >= 5;

            case WorkerType.Water:
                return inventory.NormalFood >= 10 && inventory.WaterFood >= 5;

            case WorkerType.Soldier:
                return inventory.NormalFood >= 25;

            case WorkerType.Strong:
                return inventory.NormalFood >= 20;

            case WorkerType.Fast:
                return inventory.NormalFood >= 15;

            case WorkerType.Normal:
            default:
                return inventory.NormalFood >= 10;
        }
    }

    private string GetCostText()
    {
        switch (data.workerType)
        {
            case WorkerType.Fire:
                return "Costo: 10 comida + 5 fuego";

            case WorkerType.Water:
                return "Costo: 10 comida + 5 agua";

            case WorkerType.Soldier:
                return "Costo: 25 comida";

            case WorkerType.Strong:
                return "Costo: 20 comida";

            case WorkerType.Fast:
                return "Costo: 15 comida";

            case WorkerType.Normal:
            default:
                return "Costo: 10 comida";
        }
    }

    private void OnClick()
    {
        if (button.interactable)
        {
            onSelected?.Invoke(data);
        }
    }
}