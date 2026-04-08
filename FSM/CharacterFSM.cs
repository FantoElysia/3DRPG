using System.Collections.Generic;
using UnityEngine;

public class CharacterFSM
{
    private Dictionary<STATE, BaseState> statesDict;
    public BaseState currentState;
    private BaseState lastState;

    private Dictionary<BEHAVIOUR, BaseBehaviour> behavioursDict;
    public BaseBehaviour currentBehaviour;
    private BaseBehaviour lastBehaviour;

    private Animator animator;

    public void InitFSM(Animator animator)
    {
        this.animator = animator;

        statesDict = new Dictionary<STATE, BaseState>()
        {
            {STATE.BATTLE,new BattleState(animator,STATE.BATTLE) },
            {STATE.NORMAL,new NormalState(animator,STATE.NORMAL) },
            {STATE.CHARGE,new ChargeState(animator,STATE.CHARGE) },
            {STATE.UNSTOPPABLE,new UnstoppedState(animator,STATE.UNSTOPPABLE) },
            {STATE.INVINCIBLE,new InvincbleState(animator,STATE.INVINCIBLE) },
            {STATE.DEAD,new DieState(animator,STATE.DEAD) },
            {STATE.PARRY,new ParryState(animator,STATE.PARRY) },
            {STATE.PARRIED,new ParriedState(animator,STATE.PARRIED) },
            {STATE.FROZEN,new FrozenState(animator,STATE.FROZEN) },
            {STATE.CHARMED,new CharmedState(animator,STATE.CHARMED) },
            {STATE.WAKEUP,new WakeUpState(animator,STATE.WAKEUP) },
            {STATE.DEFLECT,new DeflectState(animator,STATE.DEFLECT) },
        };
        behavioursDict = new Dictionary<BEHAVIOUR, BaseBehaviour>()
        {
            {BEHAVIOUR.IDLE,new IdleBehaviour(animator,BEHAVIOUR.IDLE) },
            {BEHAVIOUR.MOVE,new MoveBehaviour(animator,BEHAVIOUR.MOVE) },
            {BEHAVIOUR.ATTACK,new AttackBehaviour(animator,BEHAVIOUR.ATTACK) },
            {BEHAVIOUR.DODGE,new DodgeBehaviour(animator,BEHAVIOUR.DODGE) },
            {BEHAVIOUR.FLING,new FlingBehaviour(animator,BEHAVIOUR.FLING) },
            {BEHAVIOUR.DRINK,new DrinkBehaviour(animator,BEHAVIOUR.DRINK) },
            {BEHAVIOUR.SKILL,new SkillBehaviour(animator,BEHAVIOUR.SKILL) },
            {BEHAVIOUR.HIT,new HitBehaviour(animator,BEHAVIOUR.HIT) },
            {BEHAVIOUR.MOVETOMEDITATE,new MoveToMeditateBehaviour(animator,BEHAVIOUR.MOVETOMEDITATE) },
            {BEHAVIOUR.HENSHIN,new HenshinBehaviour(animator,BEHAVIOUR.HENSHIN) },
        };

        SetDefaultState();
        SetDefaultBehaviour();
    }


    #region 状态相关
    /// <summary>
    /// 设置默认状态
    /// </summary>
    private void SetDefaultState()
    {
        foreach (var item in statesDict)
        {
            item.Value.InitState();
        }
        currentState = statesDict[STATE.NORMAL];
        currentState.EnterState();
    }
    /// <summary>
    /// 改变当前状态
    /// </summary>
    /// <param name="newStateType">改变后的状态</param>
    /// <param name="arg"></param>
    public void Change(STATE newStateType,int arg=0)
    {
        if (currentState.GetStateType() == STATE.DEAD)
        {
            return;
        }

        if (statesDict.ContainsKey(newStateType))
        {
            BaseState changeState = statesDict[newStateType];
            if (changeState!=currentState)
            {
                currentState.ExitState();
                lastState = currentState;
                currentState = changeState;
                currentState.EnterState();
            }
        }
    }
    /// <summary>
    /// 判断当前状态是否为指定状态
    /// </summary>
    /// <param name="state">判断标准</param>
    /// <returns></returns>
    public bool Judge(STATE state)
    {
        return currentState.GetStateType() == state;
    }
    /// <summary>
    /// 判断当前状态的枚举索引是否大于等于制定状态
    /// </summary>
    /// <param name="state">判断标准</param>
    /// <returns></returns>
    public bool Compare(STATE state)
    {
        return currentState.GetStateType() >= state;
    }

    #endregion

    #region 行为相关
    /// <summary>
    /// 设置默认行为状态
    /// </summary>
    private void SetDefaultBehaviour()
    {
        foreach (var item in behavioursDict)
        {
            item.Value.InitBehaviour();
        }
        currentBehaviour = behavioursDict[BEHAVIOUR.IDLE];
        currentBehaviour.EnterBehaviour();
    }
    /// <summary>
    /// 改变行为状态
    /// </summary>
    /// <param name="newBehaviourType">改变之后的行为状态</param>
    /// <param name="arg"></param>
    public void Change(BEHAVIOUR newBehaviourType,int arg=0)
    {
        if (currentState.GetStateType()==STATE.DEAD||currentBehaviour.GetBehaviourType()==newBehaviourType)
        {
            return;
        }

        if (behavioursDict.ContainsKey(newBehaviourType))
        {
            BaseBehaviour changeBehaviour = behavioursDict[newBehaviourType];
            if (changeBehaviour != currentBehaviour)
            {
                currentBehaviour.ExitBehaviour();
                lastBehaviour = currentBehaviour;
                currentBehaviour = changeBehaviour;
                currentBehaviour.EnterBehaviour(arg);
            }
        }
    }
    /// <summary>
    /// 判断当前行为状态是否为指定状态
    /// </summary>
    /// <param name="behaviour">判断标准</param>
    /// <returns></returns>
    public bool Judge(BEHAVIOUR behaviour)
    {
        return currentBehaviour.GetBehaviourType() == behaviour;
    }
    /// <summary>
    /// 判断当前行为状态的枚举索引是否大于等于制定状态
    /// </summary>
    /// <param name="behaviour">判断标准</param>
    /// <returns></returns>
    public bool Compare(BEHAVIOUR behaviour)
    {
        return currentBehaviour.GetBehaviourType() >= behaviour;
    }


    #endregion

    /// <summary>
    /// 更新FSM状态机
    /// </summary>
    public void UpdateFSM()
    {
        currentState.UpdateState();
        currentBehaviour.UpdateBehaviour();
    }
    /// <summary>
    /// 恢复普通或者战斗状态
    /// </summary>
    public void RecoverFreeState()
    {
        animator.speed = 1;
        if (animator.GetFloat("BattleState")>0)
        {
            Change(STATE.BATTLE);
        }
        else
        {
            Change(STATE.NORMAL);
        }
        Change(BEHAVIOUR.IDLE);
    }

}
