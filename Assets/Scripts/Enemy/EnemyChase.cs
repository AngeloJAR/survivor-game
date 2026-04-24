using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;

    private Rigidbody2D rb;
    private Transform target;
    private float speedMultiplier = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        UpdateTarget();
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            UpdateTarget();

            if (target == null)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = direction * (speed * speedMultiplier);
    }

    private void UpdateTarget()
    {
        Nest nest = FindFirstObjectByType<Nest>();

        if (nest != null)
        {
            target = nest.transform;
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0.1f, multiplier);
    }
}