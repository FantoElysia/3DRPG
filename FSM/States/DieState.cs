using UnityEngine;

public class DieState : BaseState
{
    public DieState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.SetBool("Dead", true);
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
