using UnityEngine;

public class EnemyStatusBars : MonoBehaviour
{
    [SerializeField] GameObject enemyCanvas;
    [SerializeField] Health health;
    [SerializeField] TargetFinder targetFinder;
    [SerializeField] float showAfterHitSeconds = 4f;
    float showTime;
    void OnEnable()
    {
        if (health == null) return;
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        if (health == null) return;

        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }
    void Update()
    {
        bool lockedOn = health != null
        && targetFinder != null
        && targetFinder.isLockedOn
        && targetFinder.currentTarget != null
        && targetFinder.currentTarget.GetComponentInParent<Health>() == health;
        Debug.Log($"lockedOn Status: {lockedOn}");
        bool visible = lockedOn || Time.time < showTime;

        if(enemyCanvas.activeSelf != visible) enemyCanvas.SetActive(visible);
    }
    public void OnDamaged(float x) => ShowUntil();
    void OnDied() =>ShowUntil();


    public void ShowUntil() => showTime = Time.time + showAfterHitSeconds;
} 