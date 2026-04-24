using UnityEngine;

public enum ChoiceType
{
    Worker
}

[CreateAssetMenu(menuName = "Game/Choice Data")]
public class ChoiceData : ScriptableObject
{
    public string title;
    public string description;
    public ChoiceType type;
    public WorkerType workerType;
}