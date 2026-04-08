using UnityEngine;

public abstract class BaseBehaviour 
{
    protected Animator animator;
    private BEHAVIOUR behaviour;

    public BaseBehaviour(Animator animator,BEHAVIOUR behaviour)
    {
        this.animator = animator;
        this.behaviour = behaviour;
    }

    public BEHAVIOUR GetBehaviourType()
    {
        return behaviour;
    }

    public abstract void InitBehaviour();
    public abstract void EnterBehaviour(int arg=0);
    public abstract void UpdateBehaviour();
    public abstract void ExitBehaviour();
}

public enum BEHAVIOUR
{
    IDLE,
    MOVE,
    DODGE,
    ATTACK,
    HIT,
    SKILL,
    FLING,
    DRINK,
    MOVETOMEDITATE,
    HENSHIN,
    DIE
}
