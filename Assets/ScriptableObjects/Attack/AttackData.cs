using UnityEngine;
public enum AttackType {Light, Heavy, Dash}
[CreateAssetMenu(fileName = "AttackData", menuName = "Combat/AttackData")]
public class AttackData : ScriptableObject
{
    public AnimationClip animationState;
    public float damage = 10f;
    public float stamina = 10f;
    public float staggerDamage = 5f;
    public bool canBeParried = true;
    public float KnockbackStrength = 0.8f;
    public bool canKnockdown = false;
    public float duration => animationState.length;
    public float speed = 1f;
    public float lungeSpeed = 4f;
    public float HitStopDuration = 0.06f;
    [Range(0f, 1f)] public float lungeStart = 0.1f;
    [Range(0f, 1f)] public float lungeEnd = 0.35f;
    
    [Range(0f, 1f)] public float attackTimerBufferPercentage = 0.8f;
    public AttackType type;
    public AttackData nextOnLight;
    public AttackData nextOnHeavy;
    public AttackData nextOnDash;


}
