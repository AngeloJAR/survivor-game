using UnityEngine;

public class AntEgg : MonoBehaviour
{
    [SerializeField] private float hatchTime = 5f;
    [SerializeField] private GameObject workerPrefab;

    private Nest homeNest;
    private float timer;
    private WorkerType workerType = WorkerType.Normal;

    public void Initialize(Nest nest, GameObject workerPrefabReference, WorkerType type)
    {
        homeNest = nest;
        workerPrefab = workerPrefabReference;
        workerType = type;
        ApplyVisual();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= hatchTime)
        {
            Hatch();
        }
    }

    private void Hatch()
    {
        if (workerPrefab == null || homeNest == null)
        {
            Destroy(gameObject);
            return;
        }

        GameObject workerObj = Instantiate(workerPrefab, transform.position, Quaternion.identity);

        WorkerAnt worker = workerObj.GetComponent<WorkerAnt>();
        if (worker != null)
        {
            worker.Initialize(homeNest, workerType);
        }

        Destroy(gameObject);
    }

    private void ApplyVisual()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) return;

        switch (workerType)
        {
            case WorkerType.Fast:
                spriteRenderer.color = Color.yellow;
                break;

            case WorkerType.Strong:
                spriteRenderer.color = Color.red;
                break;

            case WorkerType.Soldier:
                spriteRenderer.color = Color.cyan;
                break;

            case WorkerType.Fire:
                spriteRenderer.color = new Color(1f, 0.5f, 0f);
                break;

            case WorkerType.Water:
                spriteRenderer.color = Color.blue;
                break;

            case WorkerType.Normal:
            default:
                spriteRenderer.color = Color.white;
                break;
        }
    }
}