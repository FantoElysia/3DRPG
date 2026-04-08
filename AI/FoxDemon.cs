using DG.Tweening;
using System.Collections;
using UnityEngine;

public class FoxDemon : AIController
{
    public bool equipSword;
    private bool attackAtOnce;
    private int lastAttackID;

    protected override void OnEnable()
    {
        isBOSS = true;
        base.OnEnable();

    }

    protected override IEnumerator OnEnableEnumerator()
    {
        yield return base.OnEnableEnumerator();

        if (GameManager.Instance.GetAssignMainStoryState(saveID+2) == 0 || GameManager.Instance.bossSaveState[saveID] != 1)
        {
            gameObject.SetActive(false);
        }
        //gameObject.SetActive(GameManager.Instance.bossSaveState[saveID] == 1);
        //gameObject.SetActive(false);
        if (!gameObject.activeSelf)
        {
            yield break;
        }

    }

    protected override void StopRandomBehaviour()
    {
        base.StopRandomBehaviour();
        int randomNum = Random.Range(0, 2);
        if (randomNum<=0)
        {
            attackRange = 3f;
        }
        else
        {
            attackRange = 10f;
        }
    }

    protected override void RandomAttackCount()
    {

        //ic.SetInputValue(InputCode.SpellState[1], true);
        //Change(BEHAVIOUR.SKILL, 1);
        Vector3 targetPos = GetTargetPos();
        Change(STATE.UNSTOPPABLE);
        //佩剑状态
        if (equipSword)
        {
            
            if (Vector3.Distance(transform.position, targetPos) > 4)//目标距离远，释放技能
            {
                int randomNum = Random.Range(0, 2);
                if (randomNum==lastAttackID)
                {
                    randomNum = Mathf.Abs(2 - randomNum);
                }
                ic.SetInputValue(InputCode.SpellState[randomNum], true);
                Change(BEHAVIOUR.SKILL, randomNum);
                if (randomNum==0)//魅惑
                {
                    attackAtOnce = true;
                }
                lastAttackID = randomNum;
            }
            else//目标距离近，随机近战或放技能
            {
                int randomNumNear = Random.Range(0, 3);
                if (randomNumNear <= 0)//近战攻击
                {
                    attackCount = 3;
                    Change(BEHAVIOUR.ATTACK);
                }
                else//释放技能
                {
                    if (randomNumNear==lastAttackID)
                    {
                        randomNumNear = Mathf.Abs(3 - randomNumNear);
                    }
                    ic.SetInputValue(InputCode.SpellState[randomNumNear], true);
                    Change(BEHAVIOUR.SKILL, randomNumNear);
                }
                lastAttackID = randomNumNear;
            }
        }
        //空手状态
        else
        {
            if (Vector3.Distance(transform.position, targetPos) > 3)//远距离，释放技能
            {
                int randomSkillID = Random.Range(0, 3);
                while (true)
                {
                    if (randomSkillID==lastAttackID)
                    {
                        randomSkillID = Random.Range(0, 3);
                    }
                    else
                    {
                        break;
                    }
                }
                ic.SetInputValue(InputCode.SpellState[randomSkillID], true);
                Change(BEHAVIOUR.SKILL, randomSkillID);
                if (randomSkillID==1)
                {
                    attackAtOnce = true;
                }
                lastAttackID = randomSkillID;
            }
            else//近距离，近战和技能随机释放
            {
                int randomNum = Random.Range(0, 3);
                if (randomNum <= 0)//近战攻击
                {
                    attackCount = 3;
                    Change(BEHAVIOUR.ATTACK);
                }
                else//释放技能
                {
                    if (randomNum==lastAttackID)
                    {
                        randomNum = Mathf.Abs(3 - randomNum);
                    }
                    ic.SetInputValue(InputCode.SpellState[randomNum], true);
                    Change(BEHAVIOUR.SKILL, randomNum);
                }
                lastAttackID = randomNum;
            }
        }
    }

    public override void ReturnToEngagementPos()
    {
        if (equipSword)
        {
            ResetAIBehaviour(attackAtOnce);
        }
        else
        {
            base.ReturnToEngagementPos();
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

        GameManager.Instance.ChangeBossSaveState(saveID, true);
        UIManager.Instance.ShowOrHideBossHP(false, characterName);

        DOVirtual.DelayedCall(0.2f, () =>
        {
            Time.timeScale = 0.2f;
            UIManager.Instance.ShowBossKillPanel(characterName);
            DOVirtual.DelayedCall(3, () =>
            {
                Time.timeScale = 1;
                DOVirtual.DelayedCall(0.5f, () =>
                {
                    GameManager.Instance.SetCurrentMainStoryIndex();//增加剧情索引

                    if (!equipSword)
                    {
                        //进入二阶段
                        //GameManager.Instance.PlayOrStopMusic(equipSword ? 1 : 0);//播放二阶段音乐
                        GameManager.Instance.PlayOrStopMusic(1);//播放二阶段音乐
                        GameManager.Instance.HandleMainStory();//播放下一剧情
                        //Destroy(gameObject);
                        
                    }
                    else
                    {
                        GameManager.Instance.PlayOrStopMusic(0, false);
                        GameManager.Instance.UpdateMainStoryErea();
                    }
                }).OnComplete(() => { GameManager.Instance.SaveDataInGame(); AfterDie(); });
            });
        });
        
    }

    protected override void AfterDie()
    {
        base.AfterDie();
        if (equipSword&&GameManager.Instance.playerLevel>=4&&!GameManager.Instance.GetSkillInfo(3).unLocked)
        {
            GameManager.Instance.PlayerUnlockSkills(3);   
        }
    }

    public override void EnterOrExitBattle(bool enter, BaseCtrl bc)
    {
        //print("当前战斗状态：" + enterBattle+"\n需要切换的状态："+enter);
        //if (enterBattle==enter)
        //{
        //    return;
        //}
        base.EnterOrExitBattle(enter, bc);
        UIManager.Instance.ShowOrHideBossHP(enter, characterName);
        GameManager.Instance.SetBossHP(maxHP);
        GameManager.Instance.PlayOrStopMusic(equipSword ? 1 : 0,enter);
    }

    protected override void PerformEnterOrExitBattleEnvironment(bool enter, BaseCtrl bc)
    {
        
    }

}
