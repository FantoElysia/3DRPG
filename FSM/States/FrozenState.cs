using UnityEngine;

public class FrozenState : BaseState
{
    public FrozenState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.speed = 0;
    }

    public override void ExitState()
    {
        animator.speed = 1;
    }

    public override void InitState()
    {
        
    }

    public override void UpdateState()
    {
        
    }

}
