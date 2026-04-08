using UnityEngine;

public class NormalState : BaseState
{
    public NormalState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.SetFloat("BattleState", 0);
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
