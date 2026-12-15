
using System;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    
    [SerializeField] Stamina stamina;
    //public int comboIndex { get; private set;}
    public float attackTimer { get; private set;}
    //public bool attackBuffered { get; private set;}

    public AttackData Current /*=> lightCombo[comboIndex]*/;
    public AttackData lightOpener;
    public AttackData heavyOpener;
    public AttackData dashAttack;
    //public AttackData Current { get; private set;}
    public float attackDuration => Current.duration / Current.speed;
    public bool IsFinished => attackTimer >= attackDuration;
    public bool inChainWindow => attackTimer >= attackDuration * Current.attackTimerBufferPercentage;
    public bool attackBuffered => bufferedInput.HasValue;
    public bool HasNextAttack => GetNextAttack() != null;
    //public bool HasNextAttack => comboIndex < lightCombo.Length - 1;
    AttackType? bufferedInput;
    //[SerializeField] AttackData[] lightCombo;
    [SerializeField] Animator playerAnim;
   
    public void StartCombo(AttackType input)
    {
        //BeginAttack(input == AttackType.Light ? lightOpener : heavyOpener);
        BeginAttack (input switch
        {
            AttackType.Dash => dashAttack,
            AttackType.Light => lightOpener,
            _ => heavyOpener
        });
    }
    
    public void NextAttack()
    { 
        BeginAttack(GetNextAttack());
    }

    AttackData GetNextAttack()
    {
                

        return bufferedInput switch
        {
            AttackType.Light => Current.nextOnLight,
            AttackType.Heavy => Current.nextOnHeavy,
            AttackType.Dash => Current.nextOnDash,
            _ => null
        };
    
    }

    
    public float GetCurrentAnimationSpeed()
    {
        var state = playerAnim.GetCurrentAnimatorStateInfo(1).speed;
        return state;
    }
    /*public void StartCombo()
    {
        comboIndex = 0; 
        BeginAttack();
    }*/
    /*public void NextAttack()
    {
       comboIndex++;
        //Debug.Log($"combo index: {comboIndex}");
        BeginAttack();
    }*/
    void BeginAttack(AttackData attack)
    {
        Current = attack;

        attackTimer = 0f;
        bufferedInput = null;

        stamina.StartStaminaReduction(Current.stamina);
    }

    public void AttackTick(bool lightPressed, bool heavyPressed, bool dashPressed)
    {
        attackTimer += Time.deltaTime;

        if(lightPressed)
        {
            bufferedInput = AttackType.Light;
        }
        if (heavyPressed)
        {
            bufferedInput = AttackType.Heavy;
        }
        if (dashPressed)
        {
            bufferedInput = AttackType.Dash;
        }
    }


}