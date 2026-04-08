using UnityEngine;

public class FlingBehaviour : BaseBehaviour
{
    public FlingBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        Debug.Log("½øÈëFLING×´Ì¬");
        animator.SetTrigger("Fling");
    }

    public override void ExitBehaviour()
    {
        //animator.ResetTrigger("Fling");
        //Debug.Log("ÍË³öFLING×´Ì¬");
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }
}
