using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public int comboIndex { get; private set;}
    public float attackTimer { get; private set;}
    public bool attackBuffered { get; private set;}

    public AttackData Current => lightCombo[comboIndex];
    public bool IsFinished => attackTimer >= Current.animationState.length;
    public bool inChainWindow => attackTimer >= Current.animationState.length * .8;
    public bool HasNextAttack => comboIndex < lightCombo.Length - 1;
    
    [SerializeField] AttackData[] lightCombo;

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

    public void Tick(bool attackPressed)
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