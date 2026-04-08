using UnityEngine;

public class MoveToMeditateBehaviour : BaseBehaviour
{
    public MoveToMeditateBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        animator.SetFloat("BattleState", 0);
        animator.SetFloat("MoveState", 1);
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
