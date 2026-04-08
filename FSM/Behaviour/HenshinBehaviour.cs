using UnityEngine;

public class HenshinBehaviour : BaseBehaviour
{
    private PlayerController pc;

    public HenshinBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
        pc = animator.GetComponentInParent<PlayerController>();
    }

    public override void EnterBehaviour(int arg = 0)
    {
        GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
        GameManager.Instance.PlayerPlusViewpointMove(true);
        animator.CrossFade("Dance", 0);
        animator.SetBool("ContinueGame", false);
    }

    public override void ExitBehaviour()
    {
        animator.SetBool("ContinueGame", true);
    }

    public override void InitBehaviour()
    {
        
    }

    public override void UpdateBehaviour()
    {
        
    }

}
