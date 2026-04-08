using DG.Tweening;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class AnimEventCtrl : MonoBehaviour
{

    private BaseCtrl bc;
    private Animator animator;

    private SkinnedMeshRenderer smr;
    public Material[] shadowGhostM;

    public AudioClip walkSound;
    private Tween moveToTargetTween;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bc = GetComponentInParent<BaseCtrl>();
        animator = GetComponent<Animator>();
        if (animator==null)
        {
            Debug.Log("animator is Null");
        }
        smr = GetComponentInChildren<SkinnedMeshRenderer>();
    }
    private void Update()
    {
        UpdateBeam();
        UpdateTrace();
        if (moveToTargetTween !=null&&moveToTargetTween.IsPlaying())
        {
            if (bc.GetLockTarget() == null || bc.GetLockTarget().Judge(STATE.DEAD))
            {
                animator.speed = 1;
                moveToTargetTween.Kill();
            }
        }
    }

    private void OnAnimatorMove()
    {
        if (animator==null)
        {
            print("animator is Null");
        }
        if (!animator.GetCurrentAnimatorStateInfo(0).IsTag("NeedntUpdate"))
        {
            bc.transform.position += animator.deltaPosition;
            bc.transform.rotation *= animator.deltaRotation;
        }

    }

    private void JudgeOnAnimStart()
    {
        //if (bc.GetLockTarget()!=null&&bc.GetLockTarget().Judge(STATE.DEAD))
        //{
        //    bc.ReturnToEngagementPos();
        //}
    }
    /// <summary>
    /// AI攻击伤害逻辑
    /// </summary>
    /// <param name="ae"></param>
    private void PerformAIAttack(AnimationEvent ae)
    {
        if (GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        //脚男死亡自爆
        if ((bc as MeleeAICtrl) && bc.Judge(STATE.DEAD))
        {
            //print("Explosion");
            PlayerController bcTarget = Physics.OverlapSphere(bc.transform.position, ae.floatParameter).Select(col => col.GetComponent<PlayerController>()).FirstOrDefault(player => player != null);
            if (bcTarget != null)
            {
                //print("Explosion Complete");
                bcTarget.TakeDamage(ae.intParameter, bc);
                return;
            }

        }
        //
        if (bc.GetLockTarget()!=null
            && Vector3.Distance(transform.position, bc.GetLockTarget().transform.position) <= ae.floatParameter)
        {
            if (bc.GetLockTarget().Judge(STATE.PARRY))
            {
                if (ae.intParameter<=30)
                {
                    bc.PerformRefeclt(ae.intParameter, transform.position);
                }
            }
            else
            {
                bc.GetLockTarget().TakeDamage(ae.intParameter, bc);

            }

        }
        //PlayerController target = Physics.OverlapSphere(bc.transform.position, ae.floatParameter).Where(col => col.GetComponent<PlayerController>() != null).FirstOrDefault().GetComponent<PlayerController>();
    }
    /// <summary>
    /// 生成爆炸特效
    /// </summary>
    /// <param name="ae"></param>
    private void CreateExplosionEffect(AnimationEvent ae)
    {
        Instantiate(ae.objectReferenceParameter, bc.transform.position, Quaternion.identity);
        Destroy(bc.gameObject);
    }
    /// <summary>
    /// 返回至博弈状态，或者继续连击（AI）
    /// </summary>
    private void ReturnToEngagementPos()
    {
        if (GameManager.Instance.currentGameState == GAMESTATE.PAUSE)
        {
            return;
        }
        if (bc.IsAI())
        {
            //if (bc.GetLockTarget().Judge(STATE.DEAD))
            //{
            //    bc.ReturnToEngagementPos();
            //}
            bc.attackCount--;
            if (bc.attackCount < 0|| bc.GetLockTarget()==null || bc.GetLockTarget().Judge(STATE.DEAD))
            {
                //剩余攻击次数不足，返回博弈状态
                bc.ReturnToEngagementPos();
            }
            else
            {
                //存在剩余攻击次数，继续连击
                bc.Change(BEHAVIOUR.ATTACK);
                bc.Change(STATE.UNSTOPPABLE);
            }
        }
        else
        {
            bc.RecoverFreeState();
        }
        

    }
    /// <summary>
    /// 玩家角色攻击伤害逻辑
    /// </summary>
    /// <param name="ae"></param>
    private void PerformAttack(AnimationEvent ae)
    {
        if (GameManager.Instance.currentGameState == GAMESTATE.PAUSE)
        {
            return;
        }
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, ae.floatParameter);
        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i].CompareTag("Enemy"))
            {
                BaseCtrl hitTarget = hitColliders[i].GetComponent<BaseCtrl>();
                if (hitTarget != null && !hitTarget.Judge(STATE.DEAD)
                    && Vector3.Dot(transform.forward, 
                    (hitTarget.transform.position - transform.position).normalized) >= 0)
                {
                    int damageValue = ae.stringParameter == "true" ? bc.GetChargeDamage() : ae.intParameter;
                    if (GameManager.Instance.GetPlayerPlus())
                    {
                        damageValue *= 2;
                    }
                    GameManager.Instance.ShakeCamera(damageValue);
                    GameManager.Instance.StopFrame();
                    hitTarget.TakeDamage(damageValue,bc);
                }
            }
            else if (hitColliders[i].CompareTag("Head"))
            {
                hitColliders[i].GetComponent<SkillBall>().DestroyBall();
            }
        }
    }
    /// <summary>
    /// 产生技能魔法球
    /// </summary>
    /// <param name="ae"></param>
    private void CreateSkillBall(AnimationEvent ae)
    {
        Vector3 bcLookDir = bc.GetLockTarget() ? (bc.GetTargetPos() - bc.transform.position) : bc.transform.forward;
        
        bc.transform.rotation = Quaternion.LookRotation(bcLookDir.normalized);
        Instantiate(ae.objectReferenceParameter,
            bc.transform.position + new Vector3(0, 1, 0), 
            Quaternion.identity)
            .GetComponent<SkillBall>().InitBall(ae.intParameter,ae.floatParameter,bc);
    }
    /// <summary>
    /// 使用定身技能
    /// </summary>
    private void PetrificationSpell()
    {
        bc.PetrificationSpell();
    }



    private bool startBeamSkill;//是否开始发射光线
    public Transform beamStart;//光线起始点
    public Vector3 beamImpact;//光线末尾
    public LineRenderer beamLR;

    private void StartOrEndBeam(int show)
    {
        bc.transform.LookAt(bc.GetTargetPos());
        startBeamSkill = System.Convert.ToBoolean(show);//将形参show转为bool值
    }

    private void UpdateBeam()
    {
        if (startBeamSkill)
        {
            if (bc.CompareTag("Player"))
            {
                //beamImpact = bc.GetLockTarget().transform;
                beamImpact = bc.GetTargetPos();
                beamLR.SetPosition(0, beamStart.position);
                beamLR.SetPosition(1, beamImpact);
                beamLR.sharedMaterial.mainTextureOffset -= new Vector2(Time.deltaTime * 48, 0);
            }
            else
            {
                beamImpact = bc.GetTargetPos();
                beamLR.SetPosition(0, beamStart.position);
                beamLR.SetPosition(1, beamImpact);
                beamLR.sharedMaterial.mainTextureOffset -= new Vector2(Time.deltaTime * 48, 0);
            }

        }
    }

    private void ChangeState(int state)
    {
        bc.Change((STATE)state);
    }
    /// <summary>
    /// 喝药后更新角色属性
    /// </summary>
    private void Drink()
    {
        bc.Drink();
    }
    private Vector3 initAngle;
    /// <summary>
    /// 位置上升
    /// </summary>
    private void FlyUp()
    {
        bc.Change(STATE.INVINCIBLE);
        initAngle = bc.transform.eulerAngles;
        //initAngle = transform.localEulerAngles;
        //print("上升"+initAngle);
        bc.transform.DOMoveY(bc.transform.position.y + 5, 1).SetEase(Ease.OutQuad);
    }
    /// <summary>
    /// 位置下降
    /// </summary>
    private void Land()
    {
        //print("下降" + initAngle);
        bc.transform.DORotate(initAngle, 0.2f).OnComplete(() =>
        {
            //print("下降后" + transform.localEulerAngles);
            bc.transform.DOMoveY(bc.transform.position.y - 5, 1).SetEase(Ease.OutQuad);
        });
        
    }
    /// <summary>
    /// 召唤龙
    /// </summary>
    /// <param name="ae"></param>
    private void CallDragon(AnimationEvent ae)
    {
        bc.transform.LookAt(bc.GetLockTarget().transform);
        Instantiate(ae.objectReferenceParameter, bc.transform.position, bc.transform.rotation)
            .GetComponent<LongEffecct>().MoveToTarget(bc.GetLockTarget().transform.position);
    }
    /// <summary>
    /// 大威天龙技能伤害判定
    /// </summary>
    /// <param name="ae"></param>
    private void DaWeiTianLong(AnimationEvent ae)
    {
        Collider[] hitColliders = Physics.OverlapSphere(bc.GetLockTarget().transform.position, ae.floatParameter);
        foreach (var item in hitColliders)
        {
            if (item.CompareTag("Enemy"))
            {
                int damageValue = ae.intParameter;
                BaseCtrl hitTarget = item.GetComponent<BaseCtrl>();
                GameManager.Instance.ShakeCamera(ae.intParameter);
                GameManager.Instance.StopFrame();
                if (GameManager.Instance.GetPlayerPlus())
                {
                    damageValue *= 2;
                }
                hitTarget.TakeDamage(damageValue, bc);
            }
        }

    }
    /// <summary>
    /// 变身技能使用
    /// </summary>
    private void ChangeCharacter()
    {
        bc.ChangerCharacter();
    }
    /// <summary>
    /// 魅惑技能
    /// </summary>
    /// <param name="ae"></param>
    private void Charm(AnimationEvent ae)
    {
        bc.transform.LookAt(bc.GetTargetPos());
        bc.GetLockTarget().PullToward(ae.floatParameter,bc);
    }
    /// <summary>
    /// 冲击
    /// </summary>
    private void Rush()
    {
        bc.Rush();
    }
    /// <summary>
    /// 发射骨针
    /// </summary>
    /// <param name="ae"></param>
    private void CreateFiveSkillBall(AnimationEvent ae)
    {
        for (int i = 0; i < 13; i++)
        {
            Instantiate(ae.objectReferenceParameter, transform.position + new Vector3(0, 1, 0),
                Quaternion.Euler(
                    transform.eulerAngles.x,
                    transform.eulerAngles.y - 90 + i * 15,
                    transform.eulerAngles.z))
                .GetComponent<SkillBall>().InitBall(ae.intParameter, ae.floatParameter, bc, true);
        }
    }
    /// <summary>
    /// 隐身
    /// </summary>
    private void Disapear()
    {
        bc.Disappear();
    }
    /// <summary>
    /// 瞬移
    /// </summary>
    private void AppearTargetForward()
    {
        bc.transform.LookAt(bc.GetTargetPos());
        bc.AppearTargetForward();
    }
    /// <summary>
    /// 召唤骷髅怪
    /// </summary>
    /// <param name="ae"></param>
    private void CallSkeletons(AnimationEvent ae)
    {
        Vector3 initCallPos = bc.GetTargetPos() + new Vector3(Random.Range(-4,5), 7, Random.Range(-4,5));
        Vector3 finalCallPos = initCallPos;
        RaycastHit hit;
        Ray callJudgeRay = new Ray(initCallPos, Vector3.down);
        if (Physics.Raycast(callJudgeRay,out hit,10f,LayerMask.GetMask("Ground")))
        {
            finalCallPos = hit.point;
        }
        else
        {
            finalCallPos = initCallPos + new Vector3(0, -7, 0);
        }
        
        Instantiate(ae.objectReferenceParameter,finalCallPos,
            Quaternion.identity).GetComponent<AIController>().WakeUp(bc);
    }
    /// <summary>
    /// 完成苏醒
    /// </summary>
    private void EndWake()
    {
        AIController aiCtrl = bc as AIController;
        if (aiCtrl)
        {
            aiCtrl.WakeUpComplete();
        }
    }
    /// <summary>
    /// 生成残影效果
    /// </summary>
    /// <param name="ae"></param>
    private void SpawGhostShadow(AnimationEvent ae)
    {
        if (!GameManager.Instance.IsFox)
        {
            Mesh shadowBakeMesh = new Mesh();
            smr.BakeMesh(shadowBakeMesh);
            Vector3 angle = bc.transform.eulerAngles;
            angle.x -= 90;
            Instantiate(ae.objectReferenceParameter, transform.position + new Vector3(0, -0.4f, 0), Quaternion.Euler(angle))
                .GetComponent<GhostShadow>().
                Initialize(GameManager.Instance.GetPlayerPlus()?shadowGhostM[1]:shadowGhostM[0], shadowBakeMesh);

        }
    }
    /// <summary>
    /// 播放走路音效
    /// </summary>
    private void PlayWalkSound()
    {
        if (walkSound)
        {
            GameManager.Instance.PlayWalkSound(walkSound);
        }
    }

    private void PlayerHenshin()
    {
        if (bc as PlayerController)
        {
            animator.speed = 0;
            (bc as PlayerController).CompleteHenshin();
        }
    }

    private void LookToTarget()
    {
        if (bc.GetLockTarget())
        {
            bc.transform.rotation = Quaternion.LookRotation((bc.GetTargetPos() - bc.transform.position).normalized);
        }
    }

    private void MonsterJumpUp(AnimationEvent ae)
    {
        bc.Change(STATE.INVINCIBLE);
        bc.transform.DOMoveY(ae.floatParameter, 0.2f);
    }

    private void MonsterJumpDown(AnimationEvent ae)
    {
        bc.transform.DOMoveY(-ae.floatParameter, 0.2f);
    }

    private void MoveToTarget()
    {
        if (bc.GetLockTarget()==null||bc.GetLockTarget().Judge(STATE.DEAD))
        {
            return;
        }
        animator.speed = 0;
        Vector3 targetDir = (bc.transform.position - bc.GetTargetPos()).normalized;
        moveToTargetTween = bc.transform.DOMove(bc.GetTargetPos()+targetDir*0.7f, 0.5f).SetEase(Ease.OutQuart)
            .OnComplete(()=> { animator.speed = 1; });
    }
    /// <summary>
    /// 击打地面
    /// </summary>
    public Transform groundHitTrans;
    public AudioClip hitGroundClip;
    private void CreateGroundHitEffect(AnimationEvent ae)
    {
        GameManager.Instance.PlaySound(hitGroundClip);
        Instantiate(ae.objectReferenceParameter, groundHitTrans.position, Quaternion.identity);
    }

    public AudioClip testClip;
    private void PlayTestClip()
    {
        GameManager.Instance.PlaySound(testClip);
    }

    public GameObject foxHenshinEffect;
    private void CreateFoxHenshinEffect()
    {
        Instantiate(foxHenshinEffect, transform.position+new Vector3(0,2,0), Quaternion.identity);
    }

    #region 石头怪旋风踢相关
    public bool isTraceTarget;
    private Vector3 traceDir;
    private void SetIsTrace(AnimationEvent ae)
    {
        isTraceTarget = ae.intParameter == 1;
        if (bc.GetLockTarget())
        {
            traceDir = isTraceTarget ? (bc.GetTargetPos() - bc.transform.position).normalized : bc.transform.forward;

        }
        else
        {
            traceDir = bc.transform.forward;
        }

    }
    private void UpdateTrace()
    {
        if (isTraceTarget)
        {
            float speed = bc.GetLockTarget() ? 10 : 8;
            bc.transform.Translate(traceDir * speed * Time.deltaTime, Space.World);
            
        }
    }
    #endregion

}
