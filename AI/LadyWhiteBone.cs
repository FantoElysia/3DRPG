using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadyWhiteBone : AIController
{
    public int level;
    private bool attackAtOnce;
    public List<AIController> serventList = new List<AIController>();
    protected override void OnEnable()
    {
        isBOSS = true;
        base.OnEnable();


    }

    protected override IEnumerator OnEnableEnumerator()
    {
        yield return base.OnEnableEnumerator();

        if (GameManager.Instance.GetAssignMainStoryState(saveID + 2) == 0 || GameManager.Instance.bossSaveState[saveID] != 1)
        {
            gameObject.SetActive(false);
        }
        //gameObject.SetActive(GameManager.Instance.bossSaveState[saveID] == 1);
        if (!gameObject.activeSelf)
        {
            yield break;
        }
    }

    protected override void StopRandomBehaviour()
    {
        base.StopRandomBehaviour();
        if (level>=2)
        {
            int randomNum = Random.Range(0, 2);
            if (randomNum<=0)
            {
                attackRange = 3f;
            }
            else
            {
                attackRange = 12f;
            }
        }
    }

    protected override void RandomAttackCount()
    {
        Vector3 targetPos = GetTargetPos();
        Change(STATE.UNSTOPPABLE);
        switch (level)
        {
            case 1:
                base.RandomAttackCount();
                Change(BEHAVIOUR.ATTACK);
                break;
            case 2:
                //ic.SetInputValue(InputCode.SpellState[1], true);
                //Change(BEHAVIOUR.SKILL, 1);
                int randomNum = Random.Range(0, 2);
                if (Vector3.Distance(transform.position, targetPos) > 4)
                {
                    if (randomNum == 1)
                    {
                        attackAtOnce = true;
                    }
                    ic.SetInputValue(InputCode.SpellState[randomNum], true);
                    Change(BEHAVIOUR.SKILL, randomNum);
                }
                else
                {
                    if (randomNum <= 0)
                    {
                        attackCount = 3;
                        Change(BEHAVIOUR.ATTACK);
                    }
                    else
                    {
                        ic.SetInputValue(InputCode.SpellState[0], true);
                        Change(BEHAVIOUR.SKILL);
                    }
                }
                break;
            case 3:
                //ic.SetInputValue(InputCode.SpellState[1], true);
                //Change(BEHAVIOUR.SKILL, 1);
                int randomID = Random.Range(0, 3);
                if (Vector3.Distance(transform.position, targetPos) > 4)
                {
                    ic.SetInputValue(InputCode.SpellState[randomID], true);
                    Change(BEHAVIOUR.SKILL, randomID);
                }
                else
                {
                    if (randomID <= 0)
                    {
                        base.RandomAttackCount();
                        Change(BEHAVIOUR.ATTACK);
                    }
                    else
                    {
                        ic.SetInputValue(InputCode.SpellState[0], true);
                        Change(BEHAVIOUR.SKILL);
                    }
                }
                break;
        }

    }

    public override void ReturnToEngagementPos()
    {
        if (level<=1)
        {
            base.ReturnToEngagementPos();
        }
        else
        {
            ResetAIBehaviour(attackAtOnce);
        }
        attackAtOnce = false;
    }

    public override void TakeDamage(int damage, BaseCtrl bc)
    {
        base.TakeDamage(damage, bc);
        GameManager.Instance.ChangePlayerValue(damage, VALUETYPE.BOSSHP);
    }

    public override void KnockBack(int damage, Vector3 hitPos)
    {
        //print("进入KnockBack");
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

    protected override void Die()
    {
        if (Judge(STATE.DEAD))
        {
            return;
        }
        Change(STATE.DEAD);
        DOTween.Kill(transform);
        meshAgent.isStopped = true;
        GetComponent<Collider>().enabled = false;
        GameManager.Instance.ChangeGameState(GAMESTATE.NORMAL);
        GameManager.Instance.PlayOrStopMusic(0, false);
        if (serventList.Count>0)
        {
            for (int i = 0; i < serventList.Count; i++)
            {
                serventList[i].TakeDamage(2000, this);
            }
            serventList.Clear();
        }
        DOVirtual.DelayedCall(0.2f, () =>
        {
            Time.timeScale = 0.2f;
            UIManager.Instance.ShowBossKillPanel(characterName);
            DOVirtual.DelayedCall(3, () => 
            { 
                Time.timeScale = 1; 
            }).OnComplete(() => { AfterDie(); });
        });
        
        GameManager.Instance.ChangeBossSaveState(saveID, true);
        UIManager.Instance.ShowOrHideBossHP(false, characterName);
        GameManager.Instance.SetCurrentMainStoryIndex();
        GameManager.Instance.UpdateMainStoryErea();
        GameManager.Instance.SaveDataInGame();
    }

    public override void EnterOrExitBattle(bool enter, BaseCtrl bc)
    {
        if (enterBattle==enter)
        {
            return;
        }
        base.EnterOrExitBattle(enter, bc);
        
        UIManager.Instance.ShowOrHideBossHP(enter, characterName);
        GameManager.Instance.SetBossHP(maxHP);
        GameManager.Instance.PlayOrStopMusic(level + 1,enter);
    }

    protected override void PerformEnterOrExitBattleEnvironment(bool enter, BaseCtrl bc)
    {
        
    }

}
