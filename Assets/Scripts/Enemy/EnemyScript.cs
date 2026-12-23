using TMPro;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [Header("文字")]
    public string character;

    [SerializeField]
    private TMP_Text textMesh;

    [Header("弱点")]
    public DirectionType weakDirection;
    public ColorType weakColor;

    [Header("スルー可")]
    public bool attackable = true;

    [Header("移動")]
    public Transform target;
    public float baseSpeed = 0.5f;

    private TimeScript timeScript;
    private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D boxCollider;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        timeScript = FindFirstObjectByType<TimeScript>();

        if (textMesh != null)
        {
            textMesh.text = character;
        }

        UpdateColliderSize();
    }

    void FixedUpdate()
    {
        if (target == null)
            return;

        if (timeScript == null)
            return;

        Vector2 dir =
            (target.position - transform.position).normalized;

        float speed =
            baseSpeed * timeScript.difficultyMultiplier;

        rb.linearVelocity = dir * speed;
    }

    void UpdateColliderSize()
    {
        if (textMesh == null || boxCollider == null)
            return;

        textMesh.ForceMeshUpdate();

        Vector2 size = textMesh.textBounds.size;

        boxCollider.size = size;

        boxCollider.offset =
            textMesh.textBounds.center;
    }

    public void SetCharacter(string value)
    {
        character = value;

        if (textMesh != null)
        {
            textMesh.text = value;
        }

        UpdateColliderSize();
    }

    public bool IsAttackable()
    {
        return
            (weakDirection == DirectionType.Left &&
            weakColor == ColorType.red)
            ||
            (weakDirection == DirectionType.Right &&
            weakColor == ColorType.blue);
    }

    public void TakeDamage(int damage)
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Target"))
            return;

        if (IsAttackable())
        {
            HPMover hp =
                other.GetComponent<HPMover>();

            if (hp != null)
            {
                hp.TakeDamage(1);
            }
        }

        Destroy(gameObject);
    }
}