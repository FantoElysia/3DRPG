using UnityEngine;

public class DodgeBehaviour : BaseBehaviour
{
    public DodgeBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        animator.SetTrigger("Dodge");
    }

    public override void ExitBehaviour()
    {
        animator.ResetTrigger("Dodge");
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }
}
