using UnityEngine;

public class DrinkBehaviour : BaseBehaviour
{
    public DrinkBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        animator.SetTrigger("Drink");
    }

    public override void ExitBehaviour()
    {
       // animator.ResetTrigger("Drink");
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }
}
