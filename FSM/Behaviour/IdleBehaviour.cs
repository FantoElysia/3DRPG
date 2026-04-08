using UnityEngine;

public class IdleBehaviour : BaseBehaviour
{
    public IdleBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        animator.SetFloat("MoveState", 0);
        animator.SetFloat("MoveX", 0);
        animator.SetFloat("MoveY", 0);
        //animator.SetBool("ContinueGame", true);
    }

    public override void ExitBehaviour()
    {
        
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }

   
}
