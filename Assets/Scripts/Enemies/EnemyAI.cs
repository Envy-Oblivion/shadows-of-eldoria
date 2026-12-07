using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float detectionRange = 7f;
    [SerializeField] private float stopDistance = 0.9f;
    [SerializeField] private Transform target;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (target == null)
        {
            PlayerHealth player = FindObjectOfType<PlayerHealth>();
            if (player != null) target = player.transform;
        }
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector2 delta = target.position - transform.position;
        if (delta.magnitude > detectionRange || delta.magnitude <= stopDistance)
        {
            body.velocity = new Vector2(0f, body.velocity.y);
            return;
        }

        float direction = Mathf.Sign(delta.x);
        body.velocity = new Vector2(direction * moveSpeed, body.velocity.y);

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (direction >= 0 ? 1f : -1f);
        transform.localScale = scale;
    }
}