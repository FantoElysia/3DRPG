using UnityEngine;

public class AttackBehaviour : BaseBehaviour
{
    public AttackBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        if (arg==0)
        {
            animator.SetBool("Attack", true);
        }
        else
        {
            animator.CrossFade("HeavyAttack", 0);
        }
    }

    public override void ExitBehaviour()
    {
        animator.SetBool("Attack", false);
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }
}
