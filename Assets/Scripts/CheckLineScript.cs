using UnityEngine;

public class CheckLineScript : MonoBehaviour
{
    public EnemyScript currentEnemy;
    public Vector2 enterPosition; 
    public DirectionType weakDirection;
    public ColorType weakColor;

    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyScript enemy = collision.GetComponent<EnemyScript>();
        if (enemy != null)
        {
            currentEnemy = enemy;

            // ★入った瞬間の位置を記録
            enterPosition = enemy.transform.position;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        EnemyScript enemy = collision.GetComponent<EnemyScript>();
        if (enemy == null)
        return;

        if (!enemy.attackable)
        {
            Destroy(enemy.gameObject);
        }

        if (enemy == currentEnemy)
        {
            currentEnemy = null;
        }
    }
}