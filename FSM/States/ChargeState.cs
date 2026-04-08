using UnityEngine;

public class ChargeState : BaseState
{
    public ChargeState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        animator.SetBool("HeavyAttack", true);
    }

    public override void ExitState()
    {
        animator.SetBool("HeavyAttack", false);
    }

    

    public override void InitState()
    {
        
    }

    public override void UpdateState()
    {
        
    }
}
