using UnityEngine;

public class WakeUpState : BaseState
{
    public WakeUpState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.SetTrigger("Wake");
    }

    public override void ExitState()
    {
        //animator.ResetTrigger("Wake");
    }

    public override void InitState()
    {
        
    }

    public override void UpdateState()
    {
        
    }

    
}
