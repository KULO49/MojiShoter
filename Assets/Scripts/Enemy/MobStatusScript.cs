using UnityEngine;

public class MobStatusScript : MonoBehaviour
{
    protected enum StatusEnum
    {
        Normal,
        Attack,
        Die
    }

    public bool IsMovable => StatusEnum.Normal == status;
    public bool IsAttack => StatusEnum.Attack == status;
    public float LifeMax => lifeMax;
    public float Life => life;

    [SerializeField] private float lifeMax = 10;
    protected StatusEnum status = StatusEnum.Normal;
    [SerializeField] private float life;

    protected virtual void Start()
    {
        life = lifeMax;
    }

    protected virtual void OnDie()
    {
        Debug.Log("Enemy died!");
        Destroy(gameObject);
    }

    public void Damage(int damage)
    {
        if (status == StatusEnum.Die) return;

        life -= damage;
        if (life > 0) return;

        status = StatusEnum.Die;
        OnDie();
    }

    public void GotoAttackStatusIfPossible()
    {
        if (!IsAttack) return;
        status = StatusEnum.Attack;
    }

    public void GotoNormalStatusIfPossible()
    {
        if (status == StatusEnum.Die) return;
        status = StatusEnum.Normal;
    }

}
