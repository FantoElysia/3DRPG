using DG.Tweening;
using UnityEngine;

public class StoneMan : AIController
{
    protected override void Start()
    {
        base.Start();
        
    }

    protected override void PerformEnterOrExitBattleEnvironment(bool enter, BaseCtrl bc)
    {
        
    }

    protected override void HandleEngagement()
    {
        
        if (currentState >= AISTATE.ENGAGE)
        {
            return;
        }
        if (Vector3.Distance(GetTargetPos(), transform.position) >= viewRange)
        {
            CatchLockTarget(null);
            return;
        }
        //print("StoneMan CurrentState:" + fsm.currentState);
        Change(STATE.BATTLE);
        ChangeAIState(AISTATE.ENGAGE);
        meshAgent.isStopped = true;
        Vector3 targetPos = transform.position;
        ic.SetInputValue(InputCode.HorizontalMoveValue, 0);
        ic.SetInputValue(InputCode.VerticalMoveValue, 0);

    }

    public override void EnterOrExitBattle(bool enter, BaseCtrl bc)
    {
        base.EnterOrExitBattle(enter, bc);
        viewRange = enter ? 15 : 10;
    }

    protected override void HandleMoveMent()
    {
        base.HandleMoveMent();
    }


    protected override void RandomAttackCount()
    {
        //attackCount = 0;
        //attackRange = 5;
        //ic.SetInputValue(InputCode.SpellState[0], true);
        //Change(BEHAVIOUR.SKILL, 0);
        Change(STATE.UNSTOPPABLE);
        //attackRange = 3;
        //attackCount = Random.Range(0, 3);
        int useSkill = Random.Range(0, 3);
        if (useSkill < 2)//平A
        {
            attackRange = 3;
            attackCount = Random.Range(0, 3);
        }
        else//技能
        {
            attackRange = 6;
            ic.SetInputValue(InputCode.SpellState[0], true);
            Change(BEHAVIOUR.SKILL, 0);
        }
    }

    public override void KnockBack(int damage, Vector3 hitPos)
    {
        //base.KnockBack(damage, hitPos);
        DOTween.Kill(transform);
        hitPos.y = transform.position.y;
        Vector3 backwardDir = (transform.position - hitPos).normalized;
        Vector3 targetPos = transform.position + backwardDir * ((float)damage / 50);
        //print("进入Parried状态");
        Change(STATE.PARRIED);
        transform.DOMove(targetPos, 0.4f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            DOVirtual.DelayedCall((float)damage / 60, () => { RecoverFreeState(); });
        });
    }


}
