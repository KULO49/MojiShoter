using UnityEngine;

public class AttackCheck : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Target"))
        {
            HPMover hp = other.GetComponent<HPMover>();
            if (hp != null)
            {
                hp.TakeDamage(1);
            }

            Destroy(gameObject);
        }
    }
}