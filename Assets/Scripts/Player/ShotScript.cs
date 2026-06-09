using UnityEngine;

public class ShotScript : MonoBehaviour
{
    public float speed = 8f;

    private BulletType bulletType;

    public Vector2 targetPosition;

    private Rigidbody2D rb;
    private Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bulletType = GetComponent<BulletType>();

        if (bulletType == null)
        {
            Debug.LogError(
                gameObject.name +
                " に BulletType が付いていません"
            );
        }
    }

    public void Initialize()
    {
        direction =
            (targetPosition - (Vector2)transform.position).normalized;

        Debug.Log(direction);
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        rb.linearVelocity = direction * speed;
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