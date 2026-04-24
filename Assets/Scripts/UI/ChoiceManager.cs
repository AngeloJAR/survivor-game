using System.Collections.Generic;
using UnityEngine;

public class ChoiceManager : MonoBehaviour
{
    public static ChoiceManager Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private List<ChoiceData> allChoices;

    private Nest currentNest;

    private void Awake()
    {
        Instance = this;

        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    public void OpenChoices(Nest nest)
    {
        if (panel == null || cardContainer == null || cardPrefab == null) return;

        currentNest = nest;

        panel.SetActive(true);
        Time.timeScale = 0f;

        ClearCards();

        List<ChoiceData> selectedChoices = GetRandomChoices(3);

        foreach (ChoiceData choice in selectedChoices)
        {
            GameObject cardObj = Instantiate(cardPrefab, cardContainer);
            ChoiceCardUI cardUI = cardObj.GetComponent<ChoiceCardUI>();

            if (cardUI != null)
            {
                cardUI.Setup(choice, currentNest, OnChoiceSelected);
            }
        }
    }

    private void OnChoiceSelected(ChoiceData choice)
    {
        Time.timeScale = 1f;

        if (panel != null)
        {
            panel.SetActive(false);
        }

        if (currentNest == null || choice == null) return;

        if (choice.type == ChoiceType.Worker)
        {
            currentNest.TryCreateEgg(choice.workerType);
        }
    }

    private List<ChoiceData> GetRandomChoices(int count)
    {
        List<ChoiceData> result = new List<ChoiceData>();
        List<ChoiceData> pool = new List<ChoiceData>(allChoices);

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return result;
    }

    private void ClearCards()
    {
        for (int i = cardContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(cardContainer.GetChild(i).gameObject);
        }
    }
}