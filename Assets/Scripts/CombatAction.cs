using UnityEngine;

public class CombatAction : MonoBehaviour
{
    public BattleSystem battleSystem;
    public Unit target;
    public Unit unit;
    private void Start()
    {
        unit = battleSystem.playerUnit;
        target = battleSystem.enemyUnit;
    }
    public void Attack()
    {
        // Implement attack logic here
        Debug.Log("Attack performed!");
        var isAlive = DealDamage(unit.damage);
        if (!isAlive)
        {
            Debug.Log($"{target.unitName} has been defeated!");
            battleSystem.state = BattleState.Win;
            battleSystem.Win();
        }
        else
        {
            battleSystem.state = BattleState.EnemyTurn;
            battleSystem.EnemyTurn();
        }
    }
    public void Heal()
    {
        // Implement heal logic here
        Debug.Log("Heal performed!");
    }
    public bool TakeDamage(float amount)
    {
        unit.currentHealth -= amount;
        if (unit.currentHealth <= 0)
        {
            unit.currentHealth = 0;
            return false;
        }
        return true;
    }
    public bool DealDamage(float amount)
    {
        target.currentHealth -= amount;
        if (target.currentHealth <= 0)
        {
            target.currentHealth = 0;
            return false;
        }
        return true;
    }
}
