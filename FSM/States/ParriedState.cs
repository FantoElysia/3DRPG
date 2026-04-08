using UnityEngine;

public class ParriedState : BaseState
{
    public ParriedState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.SetTrigger("Parried");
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
