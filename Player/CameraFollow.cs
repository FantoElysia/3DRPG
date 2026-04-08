using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public float rotationSpeed = 150;
    private float rotateX;// 当前摄像机的水平旋转角度(转的是y,左右看角度)
    private float rotateY;// 当前摄像机的垂直旋转角度(转的是x,上下看角度)
    public float minRotateY = -1;
    public float maxRotateY = 45;
    public PlayerController pc;
    public float distance=3f;
    public float height = 1.3f;
    public float lockDistance = 3.5f;
    public float lockHeight = 0.75f;
    private InputActionAsset playerInputActionAsset;
    private InputAction viewMoveAction;

    private void Awake()
    {
        CC_PlayerChangeIAA.Instance.RigisterCommand(PlayerInputActionAssetChanged);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //DOTween.Init();
    }

    // Update is called once per frame
    void Update()
    {
            
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.currentGameState == GAMESTATE.PAUSE)
        {
            return;
        }
        if (pc.IsBattleState())
        {
            UpdateLockedCameraPosAndRot();
            UpdateRotationFromCurrentView();
        }
        else
        {
            UpdateCameraPosAndRot();
            HandleInput();
        }
    }

    private void LateUpdate()
    {

    }

    private void OnDestroy()
    {
        CC_PlayerChangeIAA.Instance.UnRigisterCommand(PlayerInputActionAssetChanged);
    }

    private void HandleInput()
    {
        if (playerInputActionAsset==null)
        {
            playerInputActionAsset = GameManager.Instance.GetPlayerInputActionAsset();
        }
        viewMoveAction = playerInputActionAsset.FindActionMap("Player").FindAction("ViewMove");
        float mouseX = viewMoveAction.ReadValue<Vector2>().x;
        float mouseY = viewMoveAction.ReadValue<Vector2>().y;
        if (viewMoveAction.activeControl!=null)
        {
            if (viewMoveAction.activeControl.device is Gamepad)
            {
                rotationSpeed = 150;
            }
            else if (viewMoveAction.activeControl.device is Mouse)
            {
                rotationSpeed = 200;
            }
        }

        rotateX += mouseX * rotationSpeed * Time.deltaTime;
        rotateX = Mathf.Repeat(rotateX, 360);

        rotateY -= mouseY * rotationSpeed * Time.deltaTime;
        rotateY = Mathf.Clamp(rotateY, minRotateY, maxRotateY);
    }

    private void UpdateCameraPosAndRot()
    {
        //将自身的forward向量经过Quaternion.Euler(rotateY,rotateX,0)旋转后得到新向量，旋转后的forward向量就是新向量的方向
        Vector3 direction =Quaternion.Euler(rotateY,rotateX,0)*Vector3.forward;
        Vector3 targetPosition=pc.transform.position-distance*direction;
        targetPosition.y = pc.transform.position.y + height;

        transform.position = Vector3.Lerp(transform.position,targetPosition,20*Time.deltaTime);

        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.Euler(rotateY, rotateX, 0), 10 * Time.deltaTime);
    }

    private void UpdateLockedCameraPosAndRot()
    {
        if (!pc.GetLockTarget())
        {
            return;
        }

        Vector3 directionToTarget = pc.GetTargetPos() - pc.transform.position;
        directionToTarget.Normalize();

        Vector3 cameraPosition = pc.transform.position - directionToTarget * lockDistance;
        cameraPosition.y += lockHeight;

        transform.position = Vector3.Lerp(transform.position, cameraPosition, 10 * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, 
            Quaternion.LookRotation(directionToTarget), 10 * Time.deltaTime);

    }

    private void UpdateRotationFromCurrentView()
    {
        float targetHeight = pc.IsBattleState() ? lockHeight : height;
        Vector3 toPlayer = pc.transform.position + Vector3.up * targetHeight * 2.0f - transform.position;
        rotateX = Mathf.Atan2(toPlayer.x, toPlayer.z) * Mathf.Rad2Deg;
        rotateX = Mathf.Repeat(rotateX, 360);

        rotateY = Mathf.Atan2(toPlayer.y, new Vector2(toPlayer.x,toPlayer.z).magnitude) * Mathf.Rad2Deg;
        rotateY = Mathf.Clamp(rotateY, minRotateY, maxRotateY);
    }

    public void ShakeCamera(int damage)
    {
        if (damage<=20)
        {
            return;
        }

        float shakeStrength = 0.4f;
        float shakeDuration = 0.3f + (damage - 20) * 0.2f;
        int shakeVibrato = damage - 5;
        float shakeRandomness = 60 + (damage - 20) * 2;

        //transform.DOShakePosition(Mathf.Clamp(shakeDuration, 0.3f, 0.5f),
        //    Mathf.Clamp(shakeStrength, 0.4f, 0.6f),
        //    Mathf.Clamp(shakeVibrato, 15, 18),
        //    Mathf.Clamp(shakeRandomness, 60, 65), false, true).SetEase(Ease.OutQuad);
        transform.GetComponent<Camera>().DOShakePosition(Mathf.Clamp(shakeDuration, 0.3f, 0.5f), //持续时间
            Mathf.Clamp(shakeStrength, 0.4f, 0.6f), //抖动强度
            Mathf.Clamp(shakeVibrato, 15, 18), //震动频率
            Mathf.Clamp(shakeRandomness, 60, 65), //震动随机性
            true)//是否淡出
            .SetEase(Ease.OutQuad); // 震动效果

    }

    private void PlayerInputActionAssetChanged()
    {
        playerInputActionAsset = GameManager.Instance.GetPlayerInputActionAsset();
    }

}
