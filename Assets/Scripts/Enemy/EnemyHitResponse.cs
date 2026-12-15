using UnityEngine;

public class EnemyHitResponse : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Animator animator;
    public Animator Animator => animator;

    [SerializeField] enemyController enemy;
    [SerializeField] float KnockbackStrength = 1f;
    [SerializeField] Transform player;

    Rigidbody rb;

    void Awake() => rb = GetComponent<Rigidbody>();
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
        Knockback();
        if (health.CurrentHealth <= 0) return;
        if(animator) animator. CrossFadeInFixedTime("Flinch", 0.05f);

    }

    void Knockback()
    {
        var knockBackDir = transform.position - player.position;
        knockBackDir.y = 0;
        knockBackDir.Normalize();
        
        rb.AddForce(knockBackDir * KnockbackStrength, ForceMode.Impulse);
    }
    void OnDied()
    {
        animator.CrossFadeInFixedTime("Dead", 0.05f);
        enemy.enabled = false;
    }
    public void RemoveGameObject() =>  Destroy(health.gameObject);
}