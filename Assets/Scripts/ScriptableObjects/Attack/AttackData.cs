using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Combat/AttackData")]
public class AttackData : ScriptableObject
{
    public AnimationClip animationState;
    public float damage = 10f;
    public float staggerDamage = 5f;
    public bool canBeParried = true;
    public float comboWindowStart = 0.4f;
    public float duration = 0.6f;
}
