using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    [SerializeField] Collider hitCollider;
    [SerializeField] Health ownHealth;
    public bool isHitBoxOpen;
    AttackData currentAttack;
    readonly HashSet<Hurtbox> alreadyHit = new();

    void Awake()
    {
        hitCollider.enabled = false;
        
    }
    void Update()
    {
        isHitBoxOpen = hitCollider.enabled;
    }
    public void Open(AttackData attack)
    {
        currentAttack = attack;
        alreadyHit.Clear();
        hitCollider.enabled = true;
    }

    public void Close() => hitCollider.enabled = false;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Hurtbox hurtbox)) return;
        if (hurtbox.Owner == ownHealth) return;
        if(!alreadyHit.Add(hurtbox)) return;
        Debug.Log("Hurtbox found");
        hurtbox.ReceiveHit(currentAttack);
    }
}