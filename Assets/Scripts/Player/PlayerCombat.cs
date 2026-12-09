using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public int comboIndex { get; private set;}
    public float attackTimer { get; private set;}
    public bool attackBuffered { get; private set;}

    public AttackData Current => lightCombo[comboIndex];
    //public AttackData Current { get; private set;}
    public float attackDuration => Current.duration / Current.speed;
    public bool IsFinished => attackTimer >= attackDuration;
    public bool inChainWindow => attackTimer >= attackDuration * Current.attackTimerBufferPercentage;
    
    public bool HasNextAttack => comboIndex < lightCombo.Length - 1;
    bool lightBuffered; 
    bool heavyBuffered;
    [SerializeField] AttackData[] lightCombo;
    [SerializeField] Animator playerAnim;
    public float GetCurrentAnimationSpeed()
    {
        var state = playerAnim.GetCurrentAnimatorStateInfo(1).speed;
        return state;
    }
    public void StartCombo()
    {
        comboIndex = 0; 
        BeginAttack();
    }
    public void NextAttack()
    {
       comboIndex++;
        //Debug.Log($"combo index: {comboIndex}");
        BeginAttack();
    }
    void BeginAttack()
    {
        attackTimer = 0f;
        attackBuffered = false;
    }

    public void AttackTick(bool attackPressed)
    {
        attackTimer += Time.deltaTime;

        if(attackPressed)
        {
            attackBuffered = true;
        }
    }
    public void HandleAttack()
    {
        
    }
}