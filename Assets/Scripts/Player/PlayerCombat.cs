using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public int comboIndex { get; private set;}
    public float attackTimer { get; private set;}
    public bool attackBuffered { get; private set;}

    public AttackData Current => lightCombo[comboIndex];
    public bool IsFinished => attackTimer >= Current.duration;
    public bool CanChain => attackTimer >= Current.comboWindowStart;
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