using UnityEngine;
using UnityEngine.InputSystem;

public class MoveBehaviour : BaseBehaviour
{
    private InputController ic;
    private InputAction moveAction;

    public MoveBehaviour(Animator animator, BEHAVIOUR behaviour) : base(animator, behaviour)
    {
    }

    public override void EnterBehaviour(int arg = 0)
    {
        moveAction=GameManager.Instance.GetPlayerInputActionAsset().FindActionMap("Player").FindAction("Move");
    }

    public override void ExitBehaviour()
    {
        
    }

    public override void InitBehaviour()
    {
        ic = animator.transform.GetComponentInParent<BaseCtrl>().GetIC();
    }

    public override void UpdateBehaviour()
    {
        float verticalInput = moveAction.ReadValue<Vector2>().y;
        float horizontalInput = moveAction.ReadValue<Vector2>().x;
        float moveWeight = animator.transform.GetComponentInParent<BaseCtrl>().CanRun() ? 3 : 2;
        if (ic.isAI)
        {
            moveWeight = 1;
        }
        animator.SetFloat("MoveState", moveWeight);
        animator.SetFloat("MoveX", horizontalInput * moveWeight);
        animator.SetFloat("MoveY", verticalInput * moveWeight);

    }

}
