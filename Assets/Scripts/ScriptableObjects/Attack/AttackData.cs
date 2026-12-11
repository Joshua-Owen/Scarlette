using UnityEngine;
public enum AttackType {Light, Heavy}
[CreateAssetMenu(fileName = "AttackData", menuName = "Combat/AttackData")]
public class AttackData : ScriptableObject
{
    public AnimationClip animationState;
    public float damage = 10f;
    public float staggerDamage = 5f;
    public bool canBeParried = true;
    public float duration => animationState.length;
    public float speed = 1f;
    
    [Range(0f, 1f)] public float attackTimerBufferPercentage = 0.8f;
    public AttackType type;
    public AttackData nextOnLight;
    public AttackData nextOnHeavy;
}
