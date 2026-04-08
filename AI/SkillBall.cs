using DG.Tweening;
using UnityEngine;

public class SkillBall : MonoBehaviour
{
    private int damage;
    private float moveSpeed;
    private BaseCtrl owner;
    private BaseCtrl target;
    public bool isArrow;
    private bool isStopping;
    public bool follow;
    public GameObject skillBallModel;
    public GameObject effectGo;
    private bool isAIBall;
    private BaseCtrl followBC;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!follow)
        {
            Destroy(gameObject, 15);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isStopping|| GameManager.Instance.currentGameState == GAMESTATE.PAUSE)
        {
            return;
        }
        if (owner&&owner.Judge(STATE.DEAD))
        {
            Defeated();
        }
        if (follow)
        {
            transform.GetComponent<Rigidbody>().AddForce((target.transform.position - transform.position).normalized * 8, ForceMode.Force);
        }
        else
        {
            transform.Translate(transform.forward * moveSpeed * Time.deltaTime, Space.World);
        }
        if (followBC!=null&&followBC.Judge(STATE.DEAD))
        {
            Destroy(gameObject);
        }
    }
    /// <summary>
    /// 初始化技能球
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="speed">移动速度</param>
    /// <param name="bc">创建者</param>
    public void InitBall(int damage,float speed,BaseCtrl bc,bool needntLook=false)
    {
        this.damage = damage;
        moveSpeed = speed;
        owner = bc;
        target = owner.GetLockTarget();
        isAIBall = owner.IsAI();
        followBC = null;
        if (!needntLook)
        {
            transform.LookAt(target.transform);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isAIBall)
        {
            if (other.CompareTag("Player"))
            {
                BaseCtrl targetBc = other.GetComponent<BaseCtrl>();
                if (targetBc!=null&&!targetBc.Compare(STATE.INVINCIBLE))
                {
                    if (!targetBc.Judge(STATE.DEFLECT))
                    {
                        targetBc.TakeDamage(damage, owner);
                        if (isArrow)
                        {
                            isStopping = true;
                            transform.SetParent(targetBc.transform);
                            followBC = targetBc;
                            transform.position += transform.forward * 0.25f;
                            effectGo.SetActive(false);
                            GetComponent<Collider>().enabled = false;
                        }
                        else
                        {
                            //Destroy(gameObject);
                            DestroyBall();
                        }
                    }
                    else if (targetBc.Judge(STATE.DEFLECT)||targetBc.Judge(STATE.PARRY))
                    {
                        Defeated();
                    }
                }


            }
        }
        else
        {
            if (other.CompareTag("Enemy"))
            {
                BaseCtrl targetBc = other.GetComponent<BaseCtrl>();
                if (targetBc != owner&&!targetBc.Compare(STATE.PARRY))
                {
                    targetBc.TakeDamage(damage, owner);
                }

            }
        }
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            BaseCtrl targetBc = collision.gameObject.GetComponent<BaseCtrl>();
            if (targetBc!=null&&targetBc != owner)
            {
                targetBc.TakeDamage(damage, owner);
                if (isArrow)
                {
                    isStopping = true;
                    transform.SetParent(targetBc.transform);
                    transform.position += transform.forward * 0.25f;
                    effectGo.SetActive(false);
                }
                else
                {
                    //Destroy(gameObject);
                    DestroyBall();
                }
            }

        }
    }
    /// <summary>
    /// 摧毁自身飞行物
    /// </summary>
    public void DestroyBall()
    {
        if (effectGo)
        {
            skillBallModel.SetActive(false);
            effectGo.SetActive(true);
        }
        isStopping = true;
        GetComponent<Collider>().enabled = false;
        followBC = null;
    }
    /// <summary>
    /// 被击落
    /// </summary>
    public void Defeated()
    {
        if (isArrow)
        {
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
        }
        if (effectGo)
        {
            effectGo.SetActive(false);
        }
        isStopping = true;
        GetComponent<Collider>().enabled = false;
        followBC = null;
        DOVirtual.DelayedCall(1.5f, () => { Destroy(gameObject); });
    }

}
