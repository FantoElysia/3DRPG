using UnityEngine;

public class BattleState : BaseState
{
    public BattleState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.SetFloat("BattleState", 1);
    }

    public override void ExitState()
    {
        
    }

    public override void InitState()
    {
        
    }

    public override void UpdateState()
    {
        
    }

    
}
