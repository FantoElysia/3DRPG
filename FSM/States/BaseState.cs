using UnityEngine;

public abstract class BaseState 
{
    protected Animator animator;
    private STATE state;
    public BaseState(Animator animator,STATE state)
    {
        this.animator = animator;
        this.state = state;
    }
     

    public STATE GetStateType()
    {
        return state;
    }

    public void SetStateType(STATE state)
    {
        this.state = state;
    }

    public abstract void InitState();
    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();

}

public enum STATE
{
    NORMAL,
    BATTLE,
    CHARGE,//蓄力 2
    POISONED,//中毒 
    SPECTER,//幽魂 4
    DEFLECT,//挡开 
    //锁定移动，掉血
    UNSTOPPABLE,//霸体 6
    //锁定移动，不掉血
    FROZEN,//被定身  
    PARRIED,//被弹反 8
    CHARMED,//被魅惑
    PARRY,//弹反 10
    INVINCIBLE,//无敌

    WAKEUP,
    DEAD
}
