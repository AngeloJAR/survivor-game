using UnityEngine;
using UnityEngine.InputSystem;

public class QueenNestBuilder : MonoBehaviour
{
    [SerializeField] private GameObject nestPrefab;
    [SerializeField] private Key buildKey = Key.Space;

    private ColonyInventory colonyInventory;
    private GameObject currentNest;

    private void Awake()
    {
        colonyInventory = GetComponent<ColonyInventory>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (!Keyboard.current[buildKey].wasPressedThisFrame) return;

        if (currentNest != null) return;

        BuildNest();
    }

    private void BuildNest()
    {
        if (nestPrefab == null) return;

        currentNest = Instantiate(nestPrefab, transform.position, Quaternion.identity);

        Nest nest = currentNest.GetComponent<Nest>();
        if (nest != null)
        {
            nest.Initialize(colonyInventory);
        }

        Debug.Log("Nido construido");
    }

    public GameObject GetCurrentNest()
    {
        return currentNest;
    }
}