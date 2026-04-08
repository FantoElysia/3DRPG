using UnityEngine;

public class CharmedState : BaseState
{
    private BaseCtrl baseCtrl;

    public CharmedState(Animator animator, STATE state) : base(animator, state)
    {
    }

    public override void EnterState()
    {
        baseCtrl = animator.GetComponentInParent<BaseCtrl>();
        animator.SetFloat("MoveState", 1);
        animator.SetFloat("BattleState", 0);
    }

    public override void ExitState()
    {
        animator.SetFloat("MoveState", 0);
        animator.SetFloat("BattleState", 1);
    }

    public override void InitState()
    {
        
    }

    public override void UpdateState()
    {
        if (baseCtrl.GetLockTarget())
        {
            if (baseCtrl.GetDistanceBetweenLockTarget()>=2)
            {
                Vector3 moveDir = baseCtrl.transform.forward;
                baseCtrl.GetComponent<CharacterController>()
                    .Move(moveDir * baseCtrl.GetCurrentMoveSpeed() * 0.2f * Time.deltaTime);
            }
            else
            {
                animator.SetFloat("MoveState", 0);
            }
        }
    }

}
