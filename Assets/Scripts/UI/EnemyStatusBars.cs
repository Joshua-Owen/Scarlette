using System.Xml.Serialization;
using UnityEngine;

public class EnemyStatusBars : MonoBehaviour
{
    [SerializeField] GameObject enemyCanvas;
    [SerializeField] Health health;
    TargetFinder targetFinder;
    [SerializeField] float showAfterHitSeconds = 4f;
    [SerializeField] float canvasRotateSpeed = 1000f;
    float showTime;
    void Awake()
    {
        targetFinder = FindAnyObjectByType<TargetFinder>();
    }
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
        
        bool visible = lockedOn || Time.time < showTime;

        if(enemyCanvas.activeSelf != visible) enemyCanvas.SetActive(visible);
        
        if (visible) RotateStatusBars();
    }
    public void OnDamaged(float x) => ShowUntil();
    void OnDied() => ShowUntil();
    public void ShowUntil() => showTime = Time.time + showAfterHitSeconds;

    void RotateStatusBars()
    {
        if(enemyCanvas == null || targetFinder == null) return;

        var towardsCamera = targetFinder.transform.position - enemyCanvas.transform.position;
        towardsCamera.y = 0;
        towardsCamera.Normalize();
        
        if (towardsCamera.sqrMagnitude < 0.0001f) return;

        enemyCanvas.transform.rotation = Quaternion.RotateTowards(enemyCanvas.transform.rotation, Quaternion.LookRotation(towardsCamera), canvasRotateSpeed * Time.deltaTime);
    }

} 