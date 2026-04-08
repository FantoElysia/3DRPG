using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : BaseCtrl
{

    private CharacterController controller;
    private PlayerInput playerInput;
 
    public float turnSpeed = 10;
    private Camera mainCamera;
    private int heavyAttackBaseDamage = 25;
    private int maxHeavyAttackDamage = 50;
    private float chargeTimer = 0;
    public float dodgeCD = 0.5f;
    private float lastDodgeTime;
    public float viewRadius;

    protected float verticalVelocity = 0;//垂直方向速度
    public float gravity = -9.8f;//模拟重力加速度


    private Vector3 defaultDirection;//角色默认朝向
    private Vector2 inputDir;

    public GameObject maskGo;
    public GameObject henshinEffectGo;
    public Material henSinM;//变身材质
    private bool equipHat;
    private bool equipMask;
    private int currentHatID;
    private int currentMaskID;
    private int currentWenponID;
    public GameObject[] equipments;
    private SkinnedMeshRenderer smr;

    public STATE currentState;


    protected override void OnEnable()
    {
        //maxHP = 1000;
        maxHP = 300;
        base.OnEnable();
    }

    protected override IEnumerator OnEnableEnumerator()
    {
        //print("子类协程开始");
        yield return base.OnEnableEnumerator();
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        mainCamera = Camera.main;
        ChangerCharacter();
        transform.position = GameManager.Instance.playerInitPos;
        if (GameManager.Instance.GetPlayerIsFirstGame())
        {
            transform.rotation = Quaternion.Euler(GameManager.Instance.playerInitRot);
        }
        GameManager.Instance.SetPlayerInputActionAsset(playerInput.actions);
        smr = GetComponentInChildren<SkinnedMeshRenderer>();
        if (GameManager.Instance.GetPlayerPlus())
        {
            ChangeToPlusMaterial();
        }
        GameManager.Instance.ResetPlayerValue();
        
        //print("子类协程完成");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        
        base.Start();

    }

    // Update is called once per frame
    protected override void Update()
    {

        if (smr==null)
        {
            return;
        }
        ApplyGravity();
        base.Update();
        HandleLockOn();
        if (!GameManager.Instance.IsFox)
        {
            GameManager.Instance.ChangePlayerValue(-0.5f*Time.deltaTime, VALUETYPE.MP);
            //HandleHenshin();
        }
        currentState = fsm.currentState.GetStateType();
    }

    /// <summary>
    /// 移动处理
    /// </summary>
    protected override void HandleMoveMent()
    {
        if (Compare(STATE.UNSTOPPABLE)||smr==null)
        {
            return;
        }

        //inputDir = playerInput.actions["Move"].ReadValue<Vector2>();
        inputDir = playerInput.actions.actionMaps[0].FindAction("Move").ReadValue<Vector2>();

        //float verticalInput = ic.GetFIV(InputCode.VerticalMoveValue);
        //float horizontalInput = ic.GetFIV(InputCode.HorizontalMoveValue);
        //Vector3 inputDirection = new Vector3(horizontalInput, 0, verticalInput);

        //冲刺跑逻辑处理
        bool leftShiftKeyPressState = 
            (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed)
            ||(Gamepad.current != null && Gamepad.current.leftStickButton.isPressed);
        if (leftShiftKeyPressState && GameManager.Instance.GetCurrentEP() >= 10)
        {
            canRun = true;
            currentMoveSpeed = moveSpeed * 1.8f;
            GameManager.Instance.ChangePlayerValue(15 * Time.deltaTime, VALUETYPE.EP);
        }
        else if (leftShiftKeyPressState)
        {
            canRun = false;
            currentMoveSpeed = moveSpeed;
        }
        else
        {
            //如果没有按下冲刺键，恢复正常移动速度
            canRun = false;
            currentMoveSpeed = moveSpeed;
            GameManager.Instance.ChangePlayerValue(-5 * Time.deltaTime, VALUETYPE.EP);
        }
        
        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 moveDir = mainCamera.transform.forward * inputDir.y + mainCamera.transform.right * inputDir.x;
            moveDir.y = 0;
            moveDir.Normalize();
            defaultDirection = moveDir;
            Quaternion targetRotation;
            if (enterBattle)
            {
                targetRotation = Quaternion.LookRotation(mainCamera.transform.forward);
            }
            else
            {
                targetRotation = Quaternion.LookRotation(moveDir);
            }

            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            controller.Move(moveDir * currentMoveSpeed * Time.deltaTime);
            Change(BEHAVIOUR.MOVE);
        }
        else
        {
            GameManager.Instance.StopWalkSound();
            Change(BEHAVIOUR.IDLE);
        }
    }

    public void UpdateRushState()
    {

    }

    private void ApplyGravity()
    {
        if (controller.isGrounded)
        {
            verticalVelocity = 0;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(new Vector3(0, verticalVelocity, 0));
        }
    }
    /// <summary>
    /// 普通攻击输入监听
    /// </summary>
    /// <param name="context"></param>
    public void ListenNormalAttackInput(InputAction.CallbackContext context)
    {
        if (smr == null || Compare(STATE.FROZEN))
        {
            return;
        }
        if (context.phase==InputActionPhase.Performed)
        {
            HandleNormalAttack();
        }
    }
    /// <summary>
    /// 普通攻击
    /// </summary>
    private void HandleNormalAttack()
    {
        if (GameManager.Instance.IsFox)
        {
            if (GameManager.Instance.GetCurrentMP() <= 0)
            {
                ChangerCharacter();
            }
            Change(BEHAVIOUR.ATTACK);
            Change(STATE.UNSTOPPABLE);
            GameManager.Instance.ChangePlayerValue(GameManager.Instance.GetSkillInfo(5).cost, VALUETYPE.MP);
        }
        else
        {
            Change(BEHAVIOUR.ATTACK);
            Change(STATE.UNSTOPPABLE);
        }
    }


    public void ListenChargeAttackInput(InputAction.CallbackContext context)
    {
        if (smr == null || Compare(STATE.FROZEN) || Compare(BEHAVIOUR.MOVETOMEDITATE))
        {
            return;
        }
        switch (context.phase)
        {
            case InputActionPhase.Disabled:
                break;
            case InputActionPhase.Waiting:
                break;
            case InputActionPhase.Started:
                HandleChargeAttackStarted();
                break;
            case InputActionPhase.Performed:
                HandleChargeAttackStayed();
                break;
            case InputActionPhase.Canceled:
                HandleChargeAttackReseted();
                break;
            default:
                break;
        }
    }

    private void HandleChargeAttackStarted()
    {
        if (GameManager.Instance.IsFox)
        {
            chargeTimer = 0;
            Change(BEHAVIOUR.SKILL, 2);
            Change(STATE.INVINCIBLE);
            GameManager.Instance.ChangePlayerValue(GameManager.Instance.GetSkillInfo(6).cost, VALUETYPE.MP);

        }
        else
        {
            chargeTimer = 0;
            Change(STATE.CHARGE);
            chargeDamage = heavyAttackBaseDamage;
        }
    }

    private void HandleChargeAttackStayed()
    {
        if (Judge(STATE.CHARGE))
        {
            chargeTimer += Time.deltaTime;
            GameManager.Instance.ChangePlayerValue(50 * Time.deltaTime, VALUETYPE.CP);
        }
        else
        {
            chargeTimer = 0;
            GameManager.Instance.ChangePlayerValue(-100, VALUETYPE.CP);
        }
    }

    private void HandleChargeAttackReseted()
    {
        if (Judge(STATE.CHARGE))
        {
            GameManager.Instance.ChangePlayerValue(0, VALUETYPE.CP);
            PerformChargeAttack();
        }
    }

    protected override void HandleAttack()
    {
        if (GameManager.Instance.IsFox)
        {
            if (GameManager.Instance.GetCurrentMP()<=0)
            {
                ChangerCharacter();
            }
            if (ic.GetBIV(InputCode.AttackState))
            {
                Change(BEHAVIOUR.ATTACK);
                Change(STATE.UNSTOPPABLE);
                GameManager.Instance.ChangePlayerValue(GameManager.Instance.GetSkillInfo(5).cost, VALUETYPE.MP);
            }

            if (ic.GetBIV(InputCode.AttackStartHeavyState))
            {
                chargeTimer = 0;
                Change(BEHAVIOUR.SKILL, 1);
                Change(STATE.INVINCIBLE);
                GameManager.Instance.ChangePlayerValue(GameManager.Instance.GetSkillInfo(6).cost, VALUETYPE.MP);
            }
        }
        else
        {
            //fahai  State
            if (ic.GetBIV(InputCode.AttackState))
            {
                Change(BEHAVIOUR.ATTACK);
                Change(STATE.UNSTOPPABLE);

            }

            if (ic.GetBIV(InputCode.AttackStartHeavyState))
            {
                chargeTimer = 0;
                Change(STATE.CHARGE);
                chargeDamage = heavyAttackBaseDamage;
            }
            if (ic.GetBIV(InputCode.AttackHeavyState))
            {
                if (Judge(STATE.CHARGE))
                {
                    chargeTimer += Time.deltaTime;
                    GameManager.Instance.ChangePlayerValue(50 * Time.deltaTime, VALUETYPE.CP);
                }
                else
                {
                    chargeTimer = 0;
                    GameManager.Instance.ChangePlayerValue(-100, VALUETYPE.CP);
                }
                
            }
            if (ic.GetBIV(InputCode.AttackResetHeavyState))
            {
                if (Judge(STATE.CHARGE))
                {
                    GameManager.Instance.ChangePlayerValue(0, VALUETYPE.CP);
                    PerformChargeAttack();
                }

            }
        }
        

    }

    protected override void PerformChargeAttack()
    {
        float chargeDuration = Mathf.Min(chargeTimer, 6);
        float damagePercentage = chargeDuration / 6;
        chargeDamage = Mathf.RoundToInt(heavyAttackBaseDamage + (maxHeavyAttackDamage - heavyAttackBaseDamage) * damagePercentage);
        
        Change(BEHAVIOUR.ATTACK, 1);
        if (damagePercentage >= 0.6f)
        {
            Change(STATE.INVINCIBLE);
        }
        else
        {
            Change(STATE.UNSTOPPABLE);
        }
        
    }


    public void ListenSkill_1Input(InputAction.CallbackContext context)
    {
        if (smr == null 
            || !UIManager.Instance.CanUseSkill(1) 
            || Compare(STATE.FROZEN))
        {
            return;
        }
        if (context.phase==InputActionPhase.Performed)
        {
            PlayerHandleSkills(1);
        }

    }

    public void ListenSkill_2Input(InputAction.CallbackContext context)
    {
        if (smr == null
            ||!UIManager.Instance.CanUseSkill(2)
            || Compare(STATE.FROZEN))
        {
            return;
        }
        if (context.phase == InputActionPhase.Performed)
        {
            PlayerHandleSkills(2);
        }
    }

    public void ListenSkill_3Input(InputAction.CallbackContext context)
    {
        if (smr == null
            ||!UIManager.Instance.CanUseSkill(3)
            || Compare(STATE.FROZEN))
        {
            return;
        }
        if (context.phase == InputActionPhase.Performed)
        {
            PlayerHandleSkills(3);
        }
    }

    public void ListenSkill_4Input(InputAction.CallbackContext context)
    {
        if (smr == null
            ||GameManager.Instance.IsFox
            ||!UIManager.Instance.CanUseSkill(4)
            || Compare(STATE.FROZEN))
        {
            return;
        }
        if (context.phase == InputActionPhase.Performed)
        {
            PlayerHandleSkills(4);
        }
    }

    private void PlayerHandleSkills(int skillIndex)
    {
        //此前技能可否释放状态已判断

        if (skillIndex>1&&skillIndex<4)
        {
            if (skillIndex == 3)
            {
                if (GameManager.Instance.IsFox)
                {
                    ChangerCharacter();
                    return;
                }
            }
            //二技能与三技能不需要锁定目标
            UseSkills(skillIndex);
        }
        else
        {
            //一技能与四技能需要锁定目标
            if (lockTarget)
            {
                //存在目标
                transform.LookAt(GetTargetPos());
                UseSkills(skillIndex);
            }
            else
            {
                //不存在目标
                lockTarget = GetNewestEnemy();
                if (lockTarget)
                {
                    transform.LookAt(GetTargetPos());
                    UseSkills(skillIndex);
                }
                else
                {
                    return;
                }
            }
        }
        
    }

    protected override void HandleSkills()
    {
        for (int i = 0; i < 4; i++)
        {
            if (ic.GetBIV(InputCode.SpellState[i]))
            {
                //变身
                //当前处于狐狸状态并且按下变身技能
                if (GameManager.Instance.IsFox && i == 2)
                {
                    //变回法海
                    ChangerCharacter();
                    break;
                }
                //除了变身技能外的其他技能,处于不能使用状态 或者 处于狐狸状态(不能释放其他技能)
                else if (!UIManager.Instance.CanUseSkill(i+1)||GameManager.Instance.IsFox)
                {
                    return;
                }

                //当前存在锁定目标
                if (lockTarget)
                {
                    transform.LookAt(GetTargetPos());
                    UseSkills(i);
                }
                //当前没有锁定目标
                else
                {
                    if (i>0&&i<3)
                    {
                        UseSkills(i);
                    }
                    else
                    {
                        lockTarget = GetNewestEnemy();
                        if (lockTarget==null)
                        {
                            return;
                        }
                        else
                        {
                            transform.LookAt(GetTargetPos());
                            UseSkills(i);
                        }
                    }

                }
            }
        }
    }

    private void UseSkills(int index)
    {
        Change(BEHAVIOUR.SKILL, index);
        Change(STATE.INVINCIBLE);
        GameManager.Instance.ChangePlayerValue(GameManager.Instance.GetSkillInfo(index).cost, VALUETYPE.MP);
        UIManager.Instance.ResetSkillMask(index);
    }
    /// <summary>
    /// 闪避输入监听
    /// </summary>
    /// <param name="context"></param>
    public void ListenDodgeInput(InputAction.CallbackContext context)
    {
        if (smr == null)
        {
            return;
        }
        HandleDodge();
    }
    /// <summary>
    /// 闪避
    /// </summary>
    protected override void HandleDodge()
    {
        if (Compare(STATE.UNSTOPPABLE)||Time.time-lastDodgeTime<dodgeCD||GameManager.Instance.IsFox)
        {
            return;
        }
        Change(BEHAVIOUR.DODGE);
        Change(STATE.INVINCIBLE);
        Vector3 dodgeDirection;
        
        //Vector3 inputDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        if (inputDir.magnitude > 0)
        {
            dodgeDirection = mainCamera.transform.forward * inputDir.y + mainCamera.transform.right * inputDir.x;
        }
        else
        {
            //dodgeDirection = mainCameraTrans.forward;
            dodgeDirection = defaultDirection;
        }
        dodgeDirection.y = 0;
        dodgeDirection.Normalize();
        Vector3 dodgeTargetPosition = transform.position + 3 * dodgeDirection;
        transform.DOLocalMove(dodgeTargetPosition, 0.3f).SetEase(Ease.InQuad).
            OnComplete(() => { lastDodgeTime = Time.time; });

        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Change(BEHAVIOUR.DODGE);
        //    Change(STATE.INVINCIBLE);
        //    Vector3 dodgeDirection;
        //    Vector3 inputDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        //    if (inputDirection.magnitude>0)
        //    {
        //        dodgeDirection = mainCamera.transform.forward * inputDirection.z + mainCamera.transform.right * inputDirection.x;
        //    }
        //    else
        //    {
        //        //dodgeDirection = mainCameraTrans.forward;
        //        dodgeDirection = defaultDirection;
        //    }
        //    dodgeDirection.y = 0;
        //    dodgeDirection.Normalize();
        //    Vector3 dodgeTargetPosition = transform.position + 3 * dodgeDirection;
        //    transform.DOLocalMove(dodgeTargetPosition, 0.3f).SetEase(Ease.InQuad).
        //        OnComplete(() => { lastDodgeTime = Time.time; });

        //}

    }
    /// <summary>
    /// 监听格挡输入控制
    /// </summary>
    /// <param name="context"></param>
    public void ListenFlingInput(InputAction.CallbackContext context)
    {
        if (smr == null)
        {
            return;
        }
        if (context.phase == InputActionPhase.Performed)
        {
            HandleFling();
        }
        
    }
    /// <summary>
    /// 格挡
    /// </summary>
    protected override void HandleFling()
    {
        if (GameManager.Instance.IsFox||Compare(STATE.UNSTOPPABLE))
        {
            return;
        }
        Change(STATE.DEFLECT);
        Change(BEHAVIOUR.FLING);
    }
    /// <summary>
    /// 喝药输入监听
    /// </summary>
    /// <param name="context"></param>
    public void ListenDrinkInput(InputAction.CallbackContext context)
    {
        if (smr == null)
        {
            return;
        }
        if (context.phase == InputActionPhase.Performed)
        {
            HandleDrink();
        }
    }
    /// <summary>
    /// 喝药
    /// </summary>
    protected override void HandleDrink()
    {
        if (GameManager.Instance.IsFox||Compare(STATE.UNSTOPPABLE))
        {
            return;
        }
        if (GameManager.Instance.LeftValue() > 0)
        {
            Change(BEHAVIOUR.DRINK);
            recoverValue = Mathf.Min(50, GameManager.Instance.LeftValue());
            //更新葫芦剩余量UI
            GameManager.Instance.ChangePlayerValue(recoverValue, VALUETYPE.GP);
        }

    }
    /// <summary>
    /// 锁定目标按键输入监听
    /// </summary>
    /// <param name="context"></param>
    public void ListenLockOnInput(InputAction.CallbackContext context)
    {
        if (smr == null)
        {
            return;
        }
        if (context.phase==InputActionPhase.Performed)
        {
            if (enterBattle)
            {
                EnterOrExitBattle(false, null);
            }
            else
            {
                lockTarget = GetNewestEnemy();
                EnterOrExitBattle(lockTarget != null, lockTarget);
            }
        }
    }

    private void HandleLockOn()
    {
        if (enterBattle)
        {
            if (lockTarget.Judge(STATE.DEAD))
            {
                EnterOrExitBattle(false, null);
            }
        }

    }
    /// <summary>
    /// 获取到距离最近的敌方单位
    /// </summary>
    /// <returns></returns>
    private BaseCtrl GetNewestEnemy()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, viewRadius);
        Transform nearestEnemy = null;
        float minDis = float.MaxValue;
        foreach (var item in colliders)
        {
            if (item.CompareTag("Enemy"))
            {
                Transform enemy = item.transform;
                Vector3 screenPos = mainCamera.WorldToScreenPoint(enemy.position);
                float distance = Vector3.Distance(screenPos, new Vector3(Screen.width / 2, Screen.height / 2));
                if (screenPos.z>0
                    &&screenPos.x>=0&&screenPos.x<=Screen.width
                    &&screenPos.y>=0&&screenPos.y<=Screen.height)
                {
                    if (distance < minDis)
                    {
                        minDis = distance;
                        nearestEnemy = enemy;
                    }
                }

            }
        }
        return nearestEnemy != null ? nearestEnemy.GetComponent<BaseCtrl>() : null;

    }

    public override void TakeDamage(int damage, BaseCtrl bc)
    {

        base.TakeDamage(damage, bc);
        if (Compare(STATE.PARRY))
        {
            return;
        }
        if (GameManager.Instance.IsFox)
        {
            currentHP += damage;
            GameManager.Instance.ChangePlayerValue(damage, VALUETYPE.MP);
        }
        else
        {
            GameManager.Instance.ChangePlayerValue(damage, VALUETYPE.HP);
        }
    }

    protected override void Die()
    {
        base.Die();
        EnterOrExitBattle(false, null);
        //UIManager.Instance.ShowMask();
        //StartCoroutine(ReloadScene());
        DOVirtual.DelayedCall(3, () =>
        {
            GameManager.Instance.SaveDataInGame();
            GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);

            UIManager.Instance.ShowMask(2f, true);
            GameManager.Instance.LoadGame();
            DOVirtual.DelayedCall(1f, () =>
            {
                
                GameManager.Instance.IsFox = true;//设置狐妖属性，防止再次调用OnEnable的变身异常效果
                OnEnable();
                GameManager.Instance.RecoverGameState();
            });
        });


    }

    IEnumerator ReloadScene()
    {
        yield return null;
        //AsyncOperation ao = SceneManager.LoadSceneAsync(0);
        //ao.allowSceneActivation = false;
        ////UIManager.Instance.ShowMask();
        ////yield return new WaitForSecondsRealtime(2f);
        //while (ao.progress<0.9f)
        //{
        //    yield return null;
        //}
        //yield return new WaitForSecondsRealtime(0.5f);
        //UIManager.Instance.ShowMask(0,true);
        ////UIManager.Instance.HideMask();
        ////yield return new WaitForSecondsRealtime(1.5f);
        //ao.allowSceneActivation = true;
    }

    public override void RecoverFreeState()
    {
        ResetMeditateState();
        base.RecoverFreeState();
    }

    private bool canMeditate = false;
    //public BuddhaStatue nearestBuddhaStatue;

    /// <summary>
    /// 打坐输入监听
    /// </summary>
    /// <param name="context"></param>
    public void ListenMeditateInput(InputAction.CallbackContext context)
    {
        if (smr == null)
        {
            return;
        }
        if (context.phase==InputActionPhase.Performed&&nearestBuddhaStatue!=null)
        {
            canMeditate = true;
        }
    }

    public override bool CanMeditate()
    {
        return base.CanMeditate()
            && !GameManager.Instance.IsFox 
            && GameManager.Instance.currentGameState == GAMESTATE.NORMAL
            && canMeditate;
    }

    public override void ToMeditatePos(Transform targetPos)
    {
        base.ToMeditatePos(targetPos);
        targetPos.position = new Vector3(targetPos.position.x, transform.position.y, targetPos.position.z);
        transform.DOMove(targetPos.position, Vector3.Distance(targetPos.position, transform.position) / moveSpeed)
            .OnComplete(()=> { Meditate(); });
    }
    /// <summary>
    /// 重置可否打坐状态
    /// </summary>
    public override void ResetMeditateState()
    {
        canMeditate = false;
    }
    /// <summary>
    /// 变身输入监听
    /// </summary>
    /// <param name="context"></param>
    public void ListenHenshinInput(InputAction.CallbackContext context)
    {
        if (smr == null
            || Compare(STATE.FROZEN)
            || GameManager.Instance.currentGameState!=GAMESTATE.NORMAL)
        {
            return;
        }
        if (context.phase==InputActionPhase.Performed)
        {
            HandleHenshin();
        }
    }
    /// <summary>
    /// 变身
    /// </summary>
    public void HandleHenshin()
    {
        if (GameManager.Instance.GetPlayerPlus()||GameManager.Instance.IsFox)
        {
            return;
        }
        if (GameManager.Instance.playerLevel>=5&&!GameManager.Instance.IsFox)
        {
            if (equipHat)
            {
                UnloadEquipment(currentHatID);
            }
            if (equipMask)
            {
                UnloadEquipment(currentMaskID);
            }
            
            Change(BEHAVIOUR.HENSHIN);
            Change(STATE.INVINCIBLE); 
        }
    }


    public void CompleteHenshin()
    {
        //henshinEffectGo.SetActive(true);

        ChangeToPlusMaterial();
        GameManager.Instance.SetPlayerPlus(true);

    }

    private void ChangeToPlusMaterial()
    {
        smr.material = henSinM;
        maskGo.SetActive(true);
        equipMask = true;
    }

    public void RecoverFromHenshin()
    {
        RecoverFreeState();
    }

    public void HandleOpenMap()
    {
        if (ic.GetBIV(InputCode.OpenMap))
        {
            UIManager.Instance.ShowOrHideMap();
        }
    }

    public void StartPlayStory()
    {
        Change(STATE.INVINCIBLE);
        Change(BEHAVIOUR.MOVE);
        ic.SetInputValue(InputCode.RushState, false);
        
        ic.SetInputValue(InputCode.VerticalMoveValue, 0.5f);
        DOVirtual.DelayedCall(0.5f, () => 
        { 
            ic.SetInputValue(InputCode.VerticalMoveValue, 0);
            Change(BEHAVIOUR.IDLE);
        });
    }

    public void OnStopStory()
    {
        RecoverFreeState();
    }
    /// <summary>
    /// 穿上装备
    /// </summary>
    /// <param name="equipmentID">装备ID</param>
    public void Equip(int equipmentID)
    {
        if ((equipmentID<=2&&GameManager.Instance.GetPlayerPlus())||!GameManager.Instance.JudgePlayerBagHasItem(equipmentID)||enterBattle)
        {
            return;
        }
        else if (!GameManager.Instance.GetPlayerPlus()&& GameManager.Instance.JudgePlayerBagHasItem(equipmentID))
        {
            switch (equipmentID)
            {
                case 1:
                    if (equipHat)
                    {
                        UnloadEquipment(currentHatID);
                    }
                    currentHatID = equipmentID;
                    equipments[currentHatID - 1].SetActive(true);
                    equipHat = true;
                    break;
                case 2:
                    if (equipMask)
                    {
                        UnloadEquipment(currentMaskID);
                    }
                    currentMaskID = equipmentID;
                    equipments[currentMaskID - 1].SetActive(true);
                    equipMask = true;
                    break;
            }
            //GameManager.Instance.GetEquipmentWithID(equipmentID).isEquip = true;
            GameManager.Instance.SetEquipmentStateInBag(equipmentID, true);
        }


    }
    /// <summary>
    /// 卸下装备
    /// </summary>
    /// <param name="equipmentID">装备ID</param>
    public void UnloadEquipment(int equipmentID)
    {
        if (!GameManager.Instance.JudgePlayerBagHasItem(equipmentID)||enterBattle)
        {
            return;
        }
        equipments[equipmentID - 1].SetActive(false);

        switch (equipmentID)
        {
            case 1:
                equipHat = false;
                break;
            case 2:
                equipMask = false;
                break;

        }
        //GameManager.Instance.GetEquipmentWithID(equipmentID).isEquip = false;
        GameManager.Instance.SetEquipmentStateInBag(equipmentID, false);

    }
    /// <summary>
    /// 玩家丢失装备物品
    /// </summary>
    /// <param name="id">丢失装备ID</param>
    public void LostEquipment(int id)
    {
        equipments[id - 1].SetActive(false);

        switch (id)
        {
            case 1:
                equipHat = false;
                break;
            case 2:
                equipMask = false;
                break;

        }
        GameManager.Instance.SetEquipmentStateInBag(id, false);

        Equipment e = GameManager.Instance.GetEquipmentFromBag(id);
        GameManager.Instance.PlayerLostEquipment(e, 1);
    }

    

}
