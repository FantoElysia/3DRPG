using UnityEngine;

public class HitBehaviour : BaseBehaviour
{
    public HitBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        animator.SetTrigger("Hit");
    }

    public override void ExitBehaviour()
    {
        //animator.ResetTrigger("Hit");
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }
}
