using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public abstract class BaseCtrl : MonoBehaviour
{
    protected bool _GameManagerReady;
    public float moveSpeed = 5;
    protected float currentMoveSpeed;//当前移动速度
    public int currentHP;//当前HP
    public int maxHP;//HP上限
    private float remainMP;
    protected bool enterBattle;//是否进入了战斗状态
    protected BaseCtrl lockTarget;//锁定的目标
    //protected Animator animator;//当前动画控制器
    protected CharacterFSM fsm;//状态机
    protected InputController ic;//输入控制器
    protected bool canRun;
    protected bool isAI;//是否为AI
    protected int chargeDamage;//蓄力伤害
    [HideInInspector]
    public int attackCount;//攻击次数，用以控制AI连击
    private float freezeTimer;//定身计时器
    private int freezeBreakThreshold;//定身状态下，打破定身所要承受的伤害阈值
    private int damageTakenDuringFreeze;//定身状态下，累计受到的伤害
    public string characterName;//角色名称
    //public BuddhaStatue nextBuddha;


    protected virtual void OnEnable()
    {
        StartCoroutine(OnEnableEnumerator());
    }

    protected virtual IEnumerator OnEnableEnumerator()
    {
        //print("基类协程开启");
        if (!_GameManagerReady)
        {
            while (GameManager.Instance == null)
            {
                yield return null;
            }
            _GameManagerReady = true;
        }

        animators = GetComponentsInChildren<Animator>(true)
            .Where(anim => anim.runtimeAnimatorController != null)
            .ToArray();
        
        currentMoveSpeed = moveSpeed;
        currentHP = maxHP;
        remainMP = 100;
        ic = new InputController();
        ic.InitIC(isAI);
        fsm = new CharacterFSM();
        fsm.InitFSM(animators[0]);
        //if (animators.Length > 1)
        //{
        //    fsm.InitFSM(animators[1]);
        //}
        //else
        //{
        //    fsm.InitFSM(animators[0]);
        //}
        //print("基类协程完成");
    }

    protected Animator[] InitAnimators()
    {
        return GetComponentsInChildren<Animator>(true)
            .Where(anim => anim.runtimeAnimatorController != null)
            .ToArray();
    }

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {
        if (GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            Change(BEHAVIOUR.IDLE);//切换为静止状态

            return;
        }
        if (Judge(STATE.DEAD)||Judge(STATE.WAKEUP))
        {
            return;
        }
        ic.UpdateIC();
        if (Judge(STATE.FROZEN))
        {
            CalculateFreezeTimer();//定身时间计时计算
        }

        if (!Compare(STATE.UNSTOPPABLE))
        {
            HandleMoveMent();//移动
            
            
            /*
             * HandleFling();//格挡
             * HandleDodge();//闪避
             * HandleDrink();//喝药
             */

        }
        if (!Compare(STATE.FROZEN))
        {
            //HandleAttack();//攻击
            //HandleSkills();//技能
        }

        fsm.UpdateFSM();
    }

    /// <summary>
    /// 移动
    /// </summary>
    protected abstract void HandleMoveMent();
    /// <summary>
    /// 攻击
    /// </summary>
    protected abstract void HandleAttack();
    /// <summary>
    /// 处理蓄力攻击
    /// </summary>
    protected virtual void PerformChargeAttack() { }
    /// <summary>
    /// 闪避
    /// </summary>
    protected virtual void HandleDodge(){ }
    /// <summary>
    /// 格挡
    /// </summary>
    protected virtual void HandleFling()
    {

    }
    #region 喝药相关
    protected int recoverValue;
    /// <summary>
    /// 喝药状态处理
    /// </summary>
    protected virtual void HandleDrink()
    {
        //if (GameManager.Instance.IsFox)
        //{
        //    return;
        //}
        //if (ic.GetBIV(InputCode.TakeMedicine)&&GameManager.Instance.LeftValue()>0)
        //{
        //    Change(BEHAVIOUR.DRINK);
        //    recoverValue = Mathf.Min(50, GameManager.Instance.LeftValue());
        //    //更新葫芦剩余量UI
        //    GameManager.Instance.ChangePlayerValue(recoverValue, VALUETYPE.GP);
        //}
    }
    /// <summary>
    /// 喝药后的恢复属性
    /// </summary>
    public void Drink()
    {
        if (recoverValue>0)
        {
            //更新玩家角色当前血量
            GameManager.Instance.ChangePlayerValue(-recoverValue, VALUETYPE.HP);
            currentHP += recoverValue;
        }
    }

    #endregion
    /// <summary>
    /// 技能
    /// </summary>
    protected virtual void HandleSkills()
    {
        if (!lockTarget)
        {
            return;
        }

    }

    public virtual void ReturnToEngagementPos()
    {

    }
    /// <summary>
    /// 被弹反触发
    /// </summary>
    /// <param name="damage">受到的伤害</param>
    /// <param name="hitPos">伤害来源</param>
    public void PerformRefeclt(int damage, Vector3 hitPos)
    {
        if (Compare(STATE.FROZEN))
        {
            return;
        }
        Change(STATE.PARRIED);
        KnockBack(damage, hitPos);
    }
    /// <summary>
    /// 被弹反动作逻辑
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="hitPos">伤害来源对象位置</param>
    public virtual void KnockBack(int damage,Vector3 hitPos)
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
    /// <summary>
    /// 受到伤害逻辑
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="bc">伤害来源</param>
    public virtual void TakeDamage(int damage,BaseCtrl bc)
    {
        if (Compare(STATE.PARRY))
        {
            return;
        }
        //print("进入受击");
        EnterOrExitBattle(true, bc);
        currentHP -= damage;
        if (Judge(STATE.FROZEN))
        {
            //被定身，计算累计伤害
            CalculateFreezeDamage(damage);
        }
        else
        {
            if (!Compare(STATE.UNSTOPPABLE))
            {
                RecoverFreeState();
                
                if (damage >= 20)
                {
                    //print("即将进入Parried状态");
                    KnockBack(damage, bc.transform.position);
                    //print("After KnockBack");
                }
                else
                {
                    Change(BEHAVIOUR.HIT);
                }
            }
        }

        if (currentHP <= 0)
        {
            Die();
        }
    }
    /// <summary>
    /// 死亡逻辑
    /// </summary>
    protected virtual void Die()
    {
        if (Judge(STATE.DEAD))
        {
            return;
        }
        Change(STATE.DEAD);
        DOTween.Kill(transform);
    }
    /// <summary>
    /// 更换角色状态
    /// </summary>
    /// <param name="state">新状态</param>
    /// <param name="arg"></param>
    public void Change(STATE state,int arg=0)
    {
        fsm.Change(state, arg);
    }
    /// <summary>
    /// 更换角色行为状态
    /// </summary>
    /// <param name="behaviour">新行为</param>
    /// <param name="arg"></param>
    public void Change(BEHAVIOUR behaviour,int arg = 0)
    {
        if (fsm.currentBehaviour.GetBehaviourType() == behaviour)
        {
            return;
        }
        fsm.Change(behaviour, arg);
    }
    /// <summary>
    /// 判断当前状态是否为某一状态
    /// </summary>
    /// <param name="state">判断标准</param>
    /// <returns></returns>
    public bool Judge(STATE state)
    {
        return fsm.Judge(state);
    }
    /// <summary>
    /// 判断当前状态的索引是否大于某一状态
    /// </summary>
    /// <param name="state">判断标准状态</param>
    /// <returns></returns>
    public bool Compare(STATE state)
    {
        return fsm.Compare(state);
    }
    /// <summary>
    /// 判断当前行为状态是否为某一行为状态
    /// </summary>
    /// <param name="behaviour">判断标准</param>
    /// <returns></returns>
    public bool Judge(BEHAVIOUR behaviour)
    {
        return fsm.Judge(behaviour);
    }
    /// <summary>
    /// 判断当前行为状态索引是否大于某一行为状态
    /// </summary>
    /// <param name="behaviour">判断标准</param>
    /// <returns></returns>
    public bool Compare(BEHAVIOUR behaviour)
    {
        return fsm.Compare(behaviour);
    }
    /// <summary>
    /// 进入或者退出战斗状态
    /// </summary>
    /// <param name="enter">是否进入战斗</param>
    /// <param name="bc">锁定目标</param>
    public virtual void EnterOrExitBattle(bool enter, BaseCtrl bc)
    {
        if (enterBattle==enter)
        {
            return;
        }
        lockTarget = bc;
        enterBattle = enter;
        if (enter)
        {
            Change(STATE.BATTLE);
        }
        else
        {
            Change(STATE.NORMAL);

        }
        PerformEnterOrExitBattleEnvironment(enter, bc);
    }

    protected virtual void PerformEnterOrExitBattleEnvironment(bool enter, BaseCtrl bc)
    {

    }
    /// <summary>
    /// 魅惑等状态结束后恢复为普通或者战斗状态
    /// </summary>
    public virtual void RecoverFreeState()
    {
        fsm.RecoverFreeState();
    }
    /// <summary>
    /// 定身逻辑
    /// </summary>
    /// <param name="duration">持续时间</param>
    /// <param name="breakThreshold">打破定身伤害阈值（默认无限大）</param>
    public virtual void Freeze(float duration,int breakThreshold=int.MaxValue)
    {
        if (Judge(STATE.DEAD)||Judge(STATE.FROZEN))
        {
            return;
        }
        Change(STATE.FROZEN);
        freezeTimer = duration;
        freezeBreakThreshold = breakThreshold;
        damageTakenDuringFreeze = 0;

    }
    /// <summary>
    /// 解除定身状态
    /// </summary>
    public virtual void UnFreeze()
    {
        if (!Judge(STATE.FROZEN))
        {
            return;
        }
        RecoverFreeState();
    }
    /// <summary>
    /// 计算定身时间
    /// </summary>
    private void CalculateFreezeTimer()
    {
        freezeTimer -= Time.deltaTime;
        if (freezeTimer<=0)
        {
            UnFreeze();
        }
    }
    /// <summary>
    /// 计算定身状态下受到的伤害
    /// </summary>
    /// <param name="damage">伤害值</param>
    private void CalculateFreezeDamage(int damage)
    {
        damageTakenDuringFreeze += damage;
        if (damageTakenDuringFreeze>=freezeBreakThreshold)
        {
            UnFreeze();
        }
    }
    /// <summary>
    /// 使用定身技能
    /// </summary>
    public void PetrificationSpell()
    {
        lockTarget.Freeze(5,50);
    }
    /// <summary>
    /// 冲击
    /// </summary>
    public void Rush()
    {
        Vector3 lookDir = transform.forward;
        Vector3 targetPosition = transform.position + transform.forward * 10;
        float heightDif = 0;
        if (lockTarget)
        {
            heightDif = Mathf.Abs(transform.position.y - lockTarget.transform.position.y);
            lookDir = ((lockTarget.transform.position + new Vector3(0, 1, 0)) - transform.position).normalized;
            if (isAI)
            {
                targetPosition = lockTarget.transform.position - new Vector3(0, 1, 0) + lookDir * 1;
            }
            else
            {
                targetPosition = lockTarget.transform.position + new Vector3(0, 1, 0) + lookDir * 1;
            }

        }
        transform.rotation = Quaternion.LookRotation(lookDir);

        transform.DOMove(targetPosition, 0.2f).SetEase(Ease.OutQuad).OnComplete(()=> {
            if (isAI)
            {
                return;
            }
            RaycastHit groundHit;
            if (Physics.Raycast(transform.position+new Vector3(0,1,0), Vector3.down,out groundHit, 2, LayerMask.GetMask("Ground")))
            {
                transform.position = new Vector3(transform.position.x,groundHit.point.y+1,transform.position.z);
            }
        });

    }
    #region 变身技能相关
    public GameObject[] characterGos;//模型 0.法海 1.狐妖
    public Animator[] animators;//动画控制器 0.法海 1.狐妖
    public GameObject[] changeCharacterGos;//变身的特效显示 0.变为法海 1.变为狐妖
    /// <summary>
    /// 更换角色
    /// </summary>
    public void ChangerCharacter([CallerMemberName] string caller = null)
    {
        if (!GameManager.Instance.IsFox)
        {
            remainMP = GameManager.Instance.GetCurrentMP();
        }
        GameManager.Instance.IsFox = !GameManager.Instance.IsFox;
        if (GameManager.Instance.IsFox)
        {
            GameManager.Instance.ChangePlayerValue(-100, VALUETYPE.MP);
        }
        else
        {
            GameManager.Instance.ChangePlayerValue(VALUETYPE.MP, remainMP);
        }
        for (int i = 0; i < characterGos.Length; i++)
        {
            characterGos[i].SetActive(false);
            changeCharacterGos[i].SetActive(false);
        }
        int index = GameManager.Instance.IsFox ? 1 : 0;
        if (caller!=nameof(OnEnableEnumerator))
        {
            changeCharacterGos[index].SetActive(true);
        }
        characterGos[index].SetActive(true);
        fsm.InitFSM(animators[index]);
        UIManager.Instance.ChangeUI();

        if (enterBattle)
        {
            Change(STATE.BATTLE);
        }
        else
        {
            Change(STATE.NORMAL);
        }


    }
    #endregion
    #region 魅惑状态相关

    public GameObject appearEffeectGo;//魅惑特效
    /// <summary>
    /// 受到魅惑强制移动
    /// </summary>
    /// <param name="durationTime">持续时间</param>
    /// <param name="bc">魅惑来源</param>
    public virtual void PullToward(float durationTime,BaseCtrl bc)
    {
        if (Compare(STATE.CHARMED))
        {
            return;
        }
        appearEffeectGo.SetActive(true);
        EnterOrExitBattle(false, bc);
        lockTarget = bc;
        Change(STATE.CHARMED);
        Vector3 dir = (GetTargetPos() - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(dir);
        DOVirtual.DelayedCall(durationTime, 
            () => 
            {
                EnterOrExitBattle(true, bc);
                appearEffeectGo.SetActive(false);
                RecoverFreeState();
            });
    }
    /// <summary>
    /// 获得自身与锁定目标之间的距离
    /// </summary>
    /// <returns></returns>
    public float GetDistanceBetweenLockTarget()
    {
        return lockTarget == null ? 0 : Vector3.Distance(transform.position, GetTargetPos());
    }

    #endregion
    #region 隐身与瞬移相关
    public SkinnedMeshRenderer disSMR;

    /// <summary>
    /// 隐身
    /// </summary>
    public void Disappear()
    {
        DOTween.To(
            () => disSMR.material.GetFloat("_Cutoff"), 
            value => disSMR.material.SetFloat("_Cutoff", value), 1f, 1f);
    }
    /// <summary>
    /// 瞬移
    /// </summary>
    public void AppearTargetForward()
    {
        transform.position = lockTarget.transform.position + lockTarget.transform.forward * -2f;
        DOTween.To(
            () => disSMR.material.GetFloat("_Cutoff"), 
            value => disSMR.material.SetFloat("_Cutoff", value), 0, 1f);
    }
    #endregion
    #region 打坐相关

    protected BuddhaStatue nearestBuddhaStatue;

    public void SetNearestBuddhaStatue(BuddhaStatue bs)
    {
        nearestBuddhaStatue = bs;
    }
    public virtual void ToMeditatePos(Transform targetPos)
    {
        Change(STATE.INVINCIBLE);
        Change(BEHAVIOUR.MOVETOMEDITATE);
    }

    public void Meditate()
    {
        if (GameManager.Instance.IsFox || animators[0].GetCurrentAnimatorStateInfo(0).IsName("sit"))
        {
            return;
        }
        Change(STATE.INVINCIBLE);
        animators[0].SetTrigger("Sit");
        currentHP = maxHP;
        GameManager.Instance.ChangePlayerValue(-200, VALUETYPE.HP);
        GameManager.Instance.ChangePlayerValue(-200, VALUETYPE.MP);
        GameManager.Instance.ChangePlayerValue(-200, VALUETYPE.EP);
        GameManager.Instance.ChangePlayerValue(-200, VALUETYPE.GP);
        UIManager.Instance.RenewSkillMask();
        //RecoverFreeState();
    }

    public virtual bool CanMeditate()
    {
        return !isAI;
    }

    public virtual void ResetMeditateState()
    {

    }
    #endregion


    #region 属性接口
    /// <summary>
    /// 是否为AI
    /// </summary>
    /// <returns></returns>
    public bool IsAI()
    {
        return isAI;
    }
    /// <summary>
    /// 获取锁定目标对象
    /// </summary>
    /// <returns></returns>
    public BaseCtrl GetLockTarget()
    {
        return lockTarget;
    }
    /// <summary>
    /// 是否处于战斗状态
    /// </summary>
    /// <returns></returns>
    public bool IsBattleState()
    {
        return enterBattle;
    }
    /// <summary>
    /// 获取锁定目标位置
    /// </summary>
    /// <returns></returns>
    public Vector3 GetTargetPos()
    {
        return new Vector3(lockTarget.transform.position.x, transform.position.y, lockTarget.transform.position.z);
    }
    /// <summary>
    /// 获取输入管理器
    /// </summary>
    /// <returns></returns>
    public InputController GetIC()
    {
        return ic;
    }
    /// <summary>
    /// 获得蓄力攻击伤害
    /// </summary>
    /// <returns></returns>
    public int GetChargeDamage()
    {
        return chargeDamage;
    }
    /// <summary>
    /// 获得当前移动速度
    /// </summary>
    /// <returns></returns>
    public float GetCurrentMoveSpeed()
    {
        return currentMoveSpeed;
    }
    /// <summary>
    /// 是否可以奔跑
    /// </summary>
    /// <returns></returns>
    public bool CanRun()
    {
        return canRun;
    }
    #endregion

}

/// <summary>
/// 技能信息结构
/// </summary>
/// 
[Serializable]
public struct SkillInfo
{
    public int skillID;
    public bool unLocked;
    public string skillName;
    public float cd;
    public int cost;
    public string instruction;
}
