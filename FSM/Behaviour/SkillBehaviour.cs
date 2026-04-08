using UnityEngine;

public class SkillBehaviour : BaseBehaviour
{
    public SkillBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        animator.CrossFade("Skill" + arg, 0);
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
