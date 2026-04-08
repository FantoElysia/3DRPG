using UnityEngine;

public class ResetTriggerParameters : StateMachineBehaviour
{
    public string TriggerName;
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger(TriggerName);
    }
}
