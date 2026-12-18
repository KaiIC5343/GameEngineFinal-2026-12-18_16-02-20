using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected int health = 3;
    [SerializeField] protected float speed = 2f;
    public abstract void Attack();

    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0)
        {
            Die();
        }
    }
    public virtual void Die()
    {
        Destroy(gameObject); //fix to object pooling
    }
}
