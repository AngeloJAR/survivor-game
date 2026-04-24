using UnityEngine;
using UnityEngine.InputSystem;

public class QueenNestInteraction : MonoBehaviour
{
    [SerializeField] private float interactionRange = 2f;
    [SerializeField] private Key openChoicesKey = Key.E;

    private QueenNestBuilder nestBuilder;

    private void Awake()
    {
        nestBuilder = GetComponent<QueenNestBuilder>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[openChoicesKey].wasPressedThisFrame)
        {
            OpenChoices();
        }
    }

    private void OpenChoices()
    {
        if (nestBuilder == null) return;

        GameObject nestObject = nestBuilder.GetCurrentNest();
        if (nestObject == null)
        {
            Debug.Log("Primero debes construir un nido");
            return;
        }

        float distance = Vector2.Distance(transform.position, nestObject.transform.position);
        if (distance > interactionRange)
        {
            Debug.Log("Debes estar cerca del nido");
            return;
        }

        Nest nest = nestObject.GetComponent<Nest>();
        if (nest == null) return;

        if (ChoiceManager.Instance == null)
        {
            Debug.LogWarning("No existe ChoiceManager en la escena");
            return;
        }

        ChoiceManager.Instance.OpenChoices(nest);
    }
}