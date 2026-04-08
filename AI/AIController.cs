using DG.Tweening;
using UnityEngine;
//using Mono.Cecil;
using System.Collections;
using UnityEngine.AI;

public class AIController : BaseCtrl
{
    public AISTATE currentState;
    public AISTATE lastState;
    private Vector3 initPos;
    public float attackRange = 2;
    public float attackCD = 5;
    public float engagementRange = 4;//博弈距离（根据与目标距离由远及近：巡逻->追逐->博弈->攻击追逐->攻击）
    private float nextAttackTime;
    protected NavMeshAgent meshAgent;
    private Vector3 patrolPoint;
    private bool isWaking;

    public float viewRange;

    private AIHPSlider hpSlider;
    public int saveID;
    public int exp;
    protected bool isBOSS;

    private BaseCtrl masterBC;

    protected override void OnEnable()
    {
        base.OnEnable();

    }

    protected override IEnumerator OnEnableEnumerator()
    {
        yield return base.OnEnableEnumerator();

        isAI = true;
        initPos = transform.position;
        meshAgent = GetComponent<NavMeshAgent>();//Enable默认false
        hpSlider = GetComponentInChildren<AIHPSlider>(true);
        if (hpSlider)
        {
            hpSlider.gameObject.SetActive(false);
        }

        if (isWaking)
        {
            meshAgent.enabled = false;
            Change(STATE.WAKEUP);
        }
        else
        {
            meshAgent.enabled = true;
        }

    }

    protected override void Start()
    {
        isAI = true;
        base.Start();
    }

    protected override void Update()
    {
        
        if (isWaking||GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        base.Update();
        //if (!lockTarget || lockTarget.Judge(STATE.DEAD))
        //{
        //    lockTarget = null;
        //    //HandlePartol();//巡逻
        //    Change(STATE.NORMAL);
        //    CatchLockTarget(null);
        //    //ChangeAIState(AISTATE.RETURN);
        //    //transform.position = initPos;
        //}
        if (lockTarget&&lockTarget.Judge(STATE.DEAD))
        {
            lockTarget = null;
            CatchLockTarget(null);
        }
        //是否可以移动(当前状态小于霸体状态)
        if (!Compare(STATE.UNSTOPPABLE))
        {
            //不存在锁定目标或者目标已死亡
            if (!lockTarget || lockTarget.Judge(STATE.DEAD))
            {
                if (!isBOSS && lockTarget && lockTarget.Judge(STATE.DEAD))
                {
                    currentHP = maxHP;
                    hpSlider.ChangeHPValue(currentHP / (float)maxHP);
                    hpSlider.gameObject.SetActive(false);
                }
                lockTarget = null;
                //HandlePartol();//巡逻
                Change(STATE.NORMAL);
                CatchLockTarget(null);
                //ChangeAIState(AISTATE.RETURN);
                //transform.position = initPos;
            }
            //当前状态索引低于返回状态索引
            if (currentState < AISTATE.RETURN)
            {
                if (lockTarget)//发现目标
                {
                    GameManager.Instance.ChangeGameState(GAMESTATE.BATTLE);
                    transform.LookAt(GetTargetPos());//看向目标
                    float dis = Vector3.Distance(transform.position, GetTargetPos());//目标与自身之间距离
                    //当前状态是追逐状态并且与目标距离大于博弈距离
                    if (currentState == AISTATE.CHASE && dis > engagementRange)
                    {
                        HandleChase();//追逐，准备博弈
                    }
                    else
                    {
                        //攻击冷却完成
                        if (Time.time >= nextAttackTime)
                        {
                            StopRandomBehaviour();
                            //目标距离大于攻击距离，进行攻击追逐
                            if (dis > attackRange)
                            {
                                MoveToAttackPos();
                            }
                            //目标进入攻击距离，干他丫的
                            else
                            {
                                PerformAttack();
                            }
                        }
                        else
                        {
                            //攻击冷却中，进行博弈
                            HandleEngagement();
                        }
                    }
                    //如果目标超出视野范围，丢失目标
                    if (dis >= viewRange)
                    {
                        CatchLockTarget(null);
                    }
                }
                else//未发现目标
                {
                    GameManager.Instance.ChangeGameState(GAMESTATE.NORMAL);
                    //巡逻
                    HandlePartol();
                }

            }
            else if (currentState==AISTATE.RETURN)
            {
                HandleReturnMove();
                //HandleMoveMent();
            }
 
        }
    }
    /// <summary>
    /// 发现并捕捉到目标
    /// </summary>
    /// <param name="bc">目标</param>
    public void CatchLockTarget(BaseCtrl bc)
    {
        
        lockTarget = bc;
        EnterOrExitBattle(lockTarget != null, lockTarget);
        if (lockTarget)
        {
            ChangeAIState(AISTATE.CHASE);
            nextAttackTime = Time.time + attackCD * 1.5f;
        }
        else
        {
            if (lastState>AISTATE.PATROL&&lastState!=AISTATE.RETURN)
            {
                ChangeAIState(AISTATE.RETURN);
            }
            else if(currentState!=AISTATE.RETURN)
            {
                ChangeAIState(AISTATE.IDLE);
            }
            
        }

    }

    protected override void HandleAttack()
    {
    }
    /// <summary>
    /// 攻击逻辑
    /// </summary>
    private void PerformAttack()
    {
        if (currentState >= AISTATE.ATTACK)
        {
            return;
        }
        ChangeAIState(AISTATE.ATTACK);
        Change(BEHAVIOUR.ATTACK);
        Change(STATE.UNSTOPPABLE);
        meshAgent.isStopped = true;
        RandomAttackCount();
    }

    protected override void HandleMoveMent()
    {
        if (currentState>=AISTATE.ENGAGE&&currentState!=AISTATE.RETURN)
        {
            return;
        }
        //经过筛除，currentState只有IDLE、CHASE、PATROL、RETURN几种情况

        //当前处于巡逻状态
        if (currentState==AISTATE.PATROL)
        {
            StopCoroutine(MoveToTargetPos());
            meshAgent.speed = currentMoveSpeed / 3;
            Change(BEHAVIOUR.MOVE);
            ic.SetInputValue(InputCode.VerticalMoveValue, 1);
            if (meshAgent.remainingDistance<=meshAgent.stoppingDistance)
            {
                SetNewPatrolPoint();
            }
            else
            {
                MoveToPos(patrolPoint);
            }

        }
        //存在目标并且处于追逐状态
        else if (currentState == AISTATE.CHASE && lockTarget)
        {
            //meshAgent.SetDestination(GetTargetPos());
            //StartCoroutine(MoveToTargetPos());

            meshAgent.speed = currentMoveSpeed;
            Change(BEHAVIOUR.MOVE);
            ic.SetInputValue(InputCode.VerticalMoveValue, 2);
            MoveToPos(GetTargetPos());

        }
        else if (currentState==AISTATE.RETURN)
        {
            StopCoroutine(MoveToTargetPos());
            if (!lockTarget||lockTarget.Judge(STATE.DEAD))
            {
                meshAgent.speed = currentMoveSpeed / 2;
                Change(BEHAVIOUR.MOVE);
                ic.SetInputValue(InputCode.VerticalMoveValue, 1);
                MoveToPos(initPos);
            }else if (lockTarget && !lockTarget.Compare(STATE.WAKEUP))
            {
                ReturnToEngagementPos();
            }

        }


    }
    /// <summary>
    /// 移动至巡逻目标位置
    /// </summary>
    /// <param name="pos"></param>
    private void MoveToPos(Vector3 pos)
    {
        meshAgent.SetDestination(pos);
        if (meshAgent.remainingDistance<=meshAgent.stoppingDistance)//当前位置到达目标位置
        {
            Change(BEHAVIOUR.IDLE);
            meshAgent.isStopped = true;
            if (currentState==AISTATE.RETURN)
            {
                ChangeAIState(AISTATE.IDLE);
            }
        }
        else//未到目标位置
        {
            meshAgent.isStopped = false;
        }

    }

    IEnumerator MoveToTargetPos()
    {
        meshAgent.isStopped = true;
        while (meshAgent.pathPending||meshAgent.remainingDistance<=0.1f)
        {
            yield return null;
        }
        meshAgent.speed = currentMoveSpeed;
        Change(BEHAVIOUR.MOVE);
        ic.SetInputValue(InputCode.VerticalMoveValue, 2);
        meshAgent.isStopped = false;
    }
    /// <summary>
    /// 设置新的巡逻地点
    /// </summary>
    private void SetNewPatrolPoint()
    {
        ChangeAIState(AISTATE.PATROL);
        patrolPoint = new Vector3
            (transform.position.x + Random.Range(-7f, 7f),
            transform.position.y,
            transform.position.z + Random.Range(-7f, 7f));
        if (Vector3.Distance(transform.position, patrolPoint) < 2)
        {
            patrolPoint = new Vector3(
                transform.position.x + Random.Range(-7f, 7f),
                transform.position.y,
                transform.position.z + Random.Range(-7f, 7f));
        }
        MoveToPos(patrolPoint);

    }

    public void HandleReturnMove()
    {
        if (currentState==AISTATE.RETURN&&(lastState>AISTATE.PATROL&&lastState!=AISTATE.RETURN))
        {
            ChangeAIState(AISTATE.RETURN);
            HandleMoveMent();
        }
        else
        {
            return;
        }


    }
    /// <summary>
    /// 巡逻逻辑
    /// </summary>
    public void HandlePartol()
    {
        ChangeAIState(AISTATE.PATROL);
        HandleMoveMent();
    }
    /// <summary>
    /// 追逐逻辑
    /// </summary>
    private void HandleChase()
    {
        if (currentState>=AISTATE.ENGAGE)
        {
            return;
        }
        ChangeAIState(AISTATE.CHASE);
        HandleMoveMent();

    }
    /// <summary>
    /// 攻击追逐逻辑
    /// </summary>
    private void MoveToAttackPos()
    {
        meshAgent.speed = currentMoveSpeed * 1.5f;
        ChangeAIState(AISTATE.ATTACKCHASE);
        Change(BEHAVIOUR.MOVE);
        ic.SetInputValue(InputCode.VerticalMoveValue, 3); 
        meshAgent.SetDestination(GetTargetPos());

    }
    /// <summary>
    /// 博弈逻辑
    /// </summary>
    protected virtual void HandleEngagement()
    {
        if (currentState>=AISTATE.ENGAGE)
        {
            return;
        }
        if (Vector3.Distance(GetTargetPos(), transform.position) >= viewRange)
        {
            CatchLockTarget(null);
            return;
        }
        ChangeAIState(AISTATE.ENGAGE);
        meshAgent.isStopped = true;
        Vector3 targetPos = transform.position;
        ic.SetInputValue(InputCode.HorizontalMoveValue, 0);
        ic.SetInputValue(InputCode.VerticalMoveValue,0);
        int behaviour = Random.Range(0, 3);
        switch (behaviour)
        {
            case 0:
                Change(BEHAVIOUR.IDLE);
                break;
            case 1:
                //左移
                targetPos -= transform.right;
                Change(BEHAVIOUR.MOVE);
                ic.SetInputValue(InputCode.HorizontalMoveValue, -1);

                break;
            case 2:
                //右移
                targetPos += transform.right;
                Change(BEHAVIOUR.MOVE);
                ic.SetInputValue(InputCode.HorizontalMoveValue, 1);

                break;
        }
        if (behaviour!=0)
        {
            transform.DOMove(targetPos, 2).SetEase(Ease.Linear).OnComplete(() => { 
                Change(BEHAVIOUR.IDLE);
                DOVirtual.DelayedCall(2, () => { ChangeAIState(AISTATE.IDLE); });
            });
        }
        else
        {
            DOVirtual.DelayedCall(3, () => { ChangeAIState(AISTATE.IDLE); });
        }

    }
    /// <summary>
    /// 返回博弈位置
    /// </summary>
    public override void ReturnToEngagementPos()
    {
        if (!lockTarget)
        {
            CatchLockTarget(null);
            return;
        }
        if (lockTarget.Judge(STATE.DEAD))
        {
            ResetAIBehaviour();
        }
        Vector3 dir = transform.position - GetTargetPos();
        Vector3 targetPos = GetTargetPos() + dir.normalized * engagementRange;//撤回目标点位置
        float dis = Vector3.Distance(transform.position, targetPos);//自身与目标距离
        if (dis<=1)
        {
            ResetAIBehaviour();
        }
        else
        {
            transform.LookAt(GetTargetPos());
            Change(BEHAVIOUR.MOVE);
            ChangeAIState(AISTATE.RETURN);
            ic.SetInputValue(InputCode.VerticalMoveValue, Vector3.Dot(transform.forward, (targetPos - transform.position).normalized) >= 0 ? 2 : -2);
            transform.DOMove(targetPos, dis / 2).SetEase(Ease.Linear).OnComplete(()=> 
            {
                ResetAIBehaviour();
            });
        }

    }
    /// <summary>
    /// 重置AI行为
    /// </summary>
    protected void ResetAIBehaviour(bool attackAtOnce=false)
    {
        nextAttackTime =attackAtOnce?Time.time+0.2f : Time.time + attackCD;
        ChangeAIState(AISTATE.IDLE);
        RecoverFreeState();
    }
    /// <summary>
    /// 被弹反的逻辑
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="hitPos">伤害来源</param>
    public override void KnockBack(int damage, Vector3 hitPos)
    {
        Vector3 backWardDir = -transform.forward.normalized;
        Vector3 targetPos = transform.position + backWardDir * (damage / 10);
        meshAgent.isStopped = true;
        ChangeAIState(AISTATE.KNOCKBACK);
        transform.DOMove(targetPos, 0.5f).SetEase(Ease.OutCubic).
            OnComplete(()=> { ResetAIBehaviour(); });

    }
    /// <summary>
    /// 停止博弈中的随机走向动画
    /// </summary>
    protected virtual void StopRandomBehaviour()
    {
        meshAgent.isStopped = false;
        DOTween.Kill(transform);//删除博弈状态中的所有Tween动画

    }
    /// <summary>
    /// 改变AI状态
    /// </summary>
    /// <param name="state">改变后的状态</param>
    public void ChangeAIState(AISTATE state)
    {
        lastState = currentState;
        currentState = state;
    }

    public override void TakeDamage(int damage, BaseCtrl bc)
    {
        base.TakeDamage(damage, bc);
        if (hpSlider)
        {
            if (currentHP<=0)
            {
                hpSlider.gameObject.SetActive(false);
            }
            else
            {
                hpSlider.gameObject.SetActive(true);
            }
            hpSlider.ChangeHPValue(currentHP / (float)maxHP);
        }
    }

    protected override void Die()
    {
        masterBC = null;
        meshAgent.isStopped = true;
        GetComponent<Collider>().enabled = false;
        GameManager.Instance.ChangeGameState(GAMESTATE.NORMAL);
        base.Die();
        AfterDie();
    }

    protected virtual void AfterDie()
    {
        GameManager.Instance.PlayerGetEXP(exp);
        DOVirtual.DelayedCall(5, () => { gameObject.SetActive(false); });
    }
    /// <summary>
    /// 随机决定攻击次数
    /// </summary>
    protected virtual void RandomAttackCount()
    {
        attackCount = Random.Range(0, 4);
    }

    public override void EnterOrExitBattle(bool enter, BaseCtrl bc)
    {
        base.EnterOrExitBattle(enter, bc);
    }

    protected override void PerformEnterOrExitBattleEnvironment(bool enter, BaseCtrl bc)
    {
        if (enter)
        {
            GameManager.Instance.PlaySkeletonSound();
        }
    }

    public GameObject wakeEffectGo;

    public void WakeUp(BaseCtrl masterBc)
    {
        masterBC = masterBc;
        isWaking = true;
        LadyWhiteBone lwb = masterBc as LadyWhiteBone;
        if (lwb!=null)
        {
            lwb.serventList.Add(this);
        }
        wakeEffectGo.SetActive(true);
    }

    public void WakeUpComplete()
    {
        wakeEffectGo.SetActive(false);
        meshAgent.enabled = true;
        if (lockTarget)
        {
            Change(STATE.BATTLE);
        }
        else
        {
            Change(STATE.NORMAL);
        }
        
        SetNewPatrolPoint();
        isWaking = false;

    }

}

public enum AISTATE
{
      IDLE,
      PATROL,//巡逻
      CHASE,//追逐
      ENGAGE,//博弈
      ATTACKCHASE,//攻击追逐
      ATTACK,
      RETURN,//返回
      KNOCKBACK,//被击退
      DEAD
}

