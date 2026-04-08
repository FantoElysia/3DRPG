using DG.Tweening;
using UnityEngine;

public class MeleeAICtrl : AIController
{
    public int defaultAttackCount = 0;

    protected override void HandleEngagement()
    {
        if (currentState >= AISTATE.ENGAGE)
        {
            return;
        }
        meshAgent.isStopped = true;
        ic.SetInputValue(InputCode.HorizontalMoveValue, 0);
        ic.SetInputValue(InputCode.VerticalMoveValue, 0);
        ChangeAIState(AISTATE.ENGAGE);
    }

    protected override void RandomAttackCount()
    {
        base.RandomAttackCount();
    }

    public override void ReturnToEngagementPos()
    {
        if (attackCount<=-2)
        {
            Destroy(gameObject);
        }
        else
        {
            base.ReturnToEngagementPos();

        }
    }

    public override void KnockBack(int damage, Vector3 hitPos)
    {
        //((BaseCtrl)this).KnockBack(damage, hitPos);
        DOTween.Kill(transform);
        hitPos.y = transform.position.y;
        Vector3 backwardDir = (transform.position - hitPos).normalized;
        Vector3 targetPos = transform.position + backwardDir * ((float)damage / 50);
        //print("½øÈëParried×´Ì¬");
        Change(STATE.PARRIED);
        transform.DOMove(targetPos, 0.4f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            DOVirtual.DelayedCall((float)damage / 60, () => { RecoverFreeState(); });
        });
    }

    protected override void AfterDie()
    {
        GameManager.Instance.PlayerGetEXP(exp);
        //DOVirtual.DelayedCall(6f, () => { gameObject.SetActive(false); });
    }

}
