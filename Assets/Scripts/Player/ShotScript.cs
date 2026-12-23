using UnityEngine;

public enum DirectionType
{
    Left,
    Right
}

public enum ColorType
{
    red,
    blue,
}

public class ShotScript : MonoBehaviour
{
    public DirectionType direction;
    public ColorType color;

    public float speed = 8f;

    public Transform targetPosition;

    private Rigidbody2D rb;
    private Vector2 directionVector;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize()
    {
        if (targetPosition == null)
        {
            return;
        }
            
        directionVector =
            (targetPosition.position 
            - transform.position
            ).normalized;

        rb.linearVelocity = directionVector * speed;

        Debug.Log(direction);
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        rb.linearVelocity = directionVector * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyScript enemy =
            other.GetComponent<EnemyScript>();

        if (enemy == null)
            return;

        if (enemy.IsAttackable())
        {
            enemy.TakeDamage(1);

            if (ScoreTextManager.Instance != null)
            {
                ScoreTextManager.Instance.AddScore(100);
            }
        } 
        else
        {
            HPMover hp = FindFirstObjectByType<HPMover>();

            if (hp != null)
            {
                hp.TakeDamage(1);
            }

            enemy.TakeDamage(1);
        }
        

        Destroy(gameObject);
    }
}