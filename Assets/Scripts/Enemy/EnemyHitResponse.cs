using UnityEngine;

public class EnemyHitResponse : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Animator animator;
    void OnEnable()
    {
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    void OnDamaged(float amount)
    {
        Debug.Log($"Hit for {amount}hp");
        animator?.SetTrigger("Hit");

    }
    public void RemoveGameObject() =>  Destroy(health.gameObject);

    void OnDied()
    {
        animator.CrossFade("Dead", 0.05f);
    }
}