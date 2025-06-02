using System.Collections;
using System.Collections.Generic;

using Inventory; // 假设你的Inventory命名空间是Inventory
using UnityEngine;

// This Will Auto Add Character Controller To Gameobject If It's Not Already Applied:
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))] // 新增：确保游戏对象有Animator组件
public class PlayerController : MonoBehaviour
{
    // Camera:
    public Camera playerCam;

    // Movement Settings:
    public float walkSpeed = 3f;
    public float runSpeed = 5f;
    public float creepSpeed = 1f; // 静步/蹲伏速度
    public float jumpPower = 0f;
    public float gravity = 10f;

    // Camera Settings:
    public GameObject RotateGameObject;
    public float lookSpeed = 2f;
    public float lookXLimit = 75f;
    public float cameraRotationSmooth = 5f;

    [Header("脚步声面板")]
    public GameObject soundTrigger;
    // public AudioClip[] woodFootstepSounds;
    // public AudioClip[] tileFootstepSounds;
    // public AudioClip[] carpetFootstepSounds;
    // public Transform footstepAudioPosition;
    // public AudioSource audioSource;

    private bool isWalking = false;
    private bool isFootstepCoroutineRunning = false;
    // private AudioClip[] currentFootstepSounds;

    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;
    float rotationY = 0;

    // Camera Zoom Settings:

    // Can The Player Move?:
    private bool canMove = true;
    private bool canRotate = true;
    private bool canZoom = true;

    CharacterController characterController;


    public enum THROW_STATE { NONE, CHARGING, THROWING }
    [Header("投射面板")]
    public int ZoomFOV = 35;
    public int initialFOV;
    public float cameraZoomSmooth = 1;

    public THROW_STATE throwState = THROW_STATE.NONE;
    public Transform throwPosition;
    public float throwForceFactor = 0.2f;

    private bool isZoomed = false;

    public Animator targetAnimator; // 公开的Animator引用，用于在Inspector中指定
    private Animator animator;

    void Awake()
    {
        // 尝试获取Animator组件
        if (targetAnimator != null)
        {
            // 如果在Inspector中指定了，就使用它
            animator = targetAnimator;
        }
        else
        {
            // 否则，尝试在当前游戏对象及其子对象中查找第一个Animator组件
            animator = GetComponentInChildren<Animator>();
            if (animator != null)
            {
                Debug.LogWarning("PlayerAnimationDriver: targetAnimator 未在 Inspector 中指定。已在子对象中找到 Animator: " + animator.name + "。建议将目标 Animator 直接拖拽到 'Target Animator' 字段以提高明确性。");
            }
        }

        // 检查是否成功获取到Animator
        if (animator == null)
        {
            Debug.LogError("PlayerAnimationDriver: 未找到Animator组件！请确保已在 Inspector 中指定 'Target Animator'，或 Animator 存在于此游戏对象或其任何子对象上。本脚本将无法运行。");
            enabled = false; // 禁用此脚本，防止NullReferenceException
        }
    }

    void Start()
    {
        // Ensure We Are Using The Character Controller Component:
        characterController = GetComponent<CharacterController>();
     

        // Lock And Hide Cursor:
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Initialize current footstep sounds to wood sounds by default
        // currentFootstepSounds = woodFootstepSounds;
        soundTrigger.SetActive(false);

        // 如果 RotateGameObject 未指定，默认为当前游戏对象
        if (RotateGameObject == null)
            RotateGameObject = gameObject;
    }

    void Update()
    {
        // --- 现有R键使用物品逻辑 ---
        if (Input.GetKey(KeyCode.R) &&
            InventoryManager.I.GetSelectedItem().usable &&
            Res.I.menuState == MenuState.CLOSED)
        {
            InventoryManager.I.UseSelectedItem();
        }
        // 获取原始输入轴
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // --- 移动输入和速度计算 (保留原有逻辑) ---
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        // 判断是否有移动输入 (使用阈值防止摇杆轻微漂移)
        bool inputHasMovement = new Vector2(horizontalInput, verticalInput).magnitude > 0.1f;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        bool isCreeping = Input.GetKey(KeyCode.LeftControl); // 对应静步或蹲伏

       animator.SetBool("isWalking", false); // 默认关闭，按需开启
        animator.SetBool("isCreeping", false); // 默认关闭，按需开启
        animator.SetBool("isRunning", false);  // 默认关闭，按需开启
       
        float currentMoveSpeed=0 ; // 当前帧的实际移动速度

        if(inputHasMovement)
        {
            currentMoveSpeed = walkSpeed;
            animator.SetBool("isWalking", true);
        }
        if (isCreeping&&inputHasMovement)     // 蹲伏优先级最高
        {
            currentMoveSpeed = creepSpeed;
            animator.SetBool("isCreeping", true);
        }

        if (isRunning&&inputHasMovement && !isCreeping)
        {
            currentMoveSpeed = runSpeed;
            animator.SetBool("isRunning", true);
        }
            

        float curSpeedX = canMove ? currentMoveSpeed * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? currentMoveSpeed * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        // --- 跳跃逻辑 ---
        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpPower;
            animator.SetTrigger("Jump");
            animator.SetBool("isGrounded", false);
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }
        else
        {
            animator.SetBool("isGrounded", true);
        }

        characterController.Move(moveDirection * Time.deltaTime);

        // --- 相机和角色旋转逻辑 (保留原有逻辑) ---
        if (canRotate)
        {
            // 上下旋转 (影响相机局部旋转)
            rotationX -= Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            Quaternion targetRotationX = Quaternion.Euler(rotationX, 0, 0);
            playerCam.transform.localRotation = Quaternion.Slerp(playerCam.transform.localRotation, targetRotationX, Time.deltaTime * cameraRotationSmooth);

            // 左右旋转 (影响角色本体的旋转)
            rotationY += Input.GetAxis("Mouse X") * lookSpeed;
            Quaternion targetRotationY = Quaternion.Euler(RotateGameObject.transform.localEulerAngles.x, rotationY, RotateGameObject.transform.localEulerAngles.z);
            RotateGameObject.transform.localRotation = Quaternion.Slerp(RotateGameObject.transform.localRotation, targetRotationY, Time.deltaTime * cameraRotationSmooth);
        }

        // --- 相机缩放和投掷逻辑 (保留原有逻辑) ---
        if (canZoom && Input.GetMouseButtonDown(1))
        {
            isZoomed = true;

            throwState = THROW_STATE.CHARGING;
            Res.I.Toolbar.SetActive(false);

            if (InventoryManager.I.GetSelectedItem().itemName == "粑粑")
                AudioManager.I.bgs_play(SoundBgs.baba_charging);
        }

        if (Input.GetMouseButtonUp(1))
        {
            isZoomed = false;

            throwState = (throwState == THROW_STATE.CHARGING) ? THROW_STATE.THROWING : THROW_STATE.NONE;
            Res.I.Toolbar.SetActive(true);
        }

        if (isZoomed)
        {
            playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, ZoomFOV, Time.deltaTime * cameraZoomSmooth);
        }
        else
        {
            // 在这里投射当前物体
            if (throwState == THROW_STATE.THROWING)
            {
                throwState = THROW_STATE.NONE;
                Item itemInSlot = InventoryManager.I.GetSelectedItem();

                if (itemInSlot.itemName == "粑粑")
                    AudioManager.I.bgs_play(SoundBgs.baba_shooting);

                if (itemInSlot.throwable && InventoryManager.I.UseSelectedItem())
                {
                    GameObject throwObject = Instantiate(itemInSlot.throwPrefab,
                        throwPosition.position, throwPosition.rotation);
                    Rigidbody rb = throwObject.GetComponent<Rigidbody>();
                    float throwForce = throwForceFactor * (initialFOV - playerCam.fieldOfView);
                    rb.AddForce(throwPosition.forward * throwForce, ForceMode.Impulse);
                    // Debug.Log("投射");
                }
            }

            if (canZoom)
                playerCam.fieldOfView = Mathf.Lerp(
                    playerCam.fieldOfView, initialFOV, Time.deltaTime * cameraZoomSmooth * 2);
        }

        // --- 脚步声逻辑 (保留原有逻辑，新增动画参数更新) ---
        // 获取实际的水平和垂直输入强度
        float horizontalInputMagnitude = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).magnitude;

       
        if (horizontalInputMagnitude > 0.1f) // 如果有移动输入
        {
            if (!isWalking && !isFootstepCoroutineRunning)
            {
                isWalking = true;
                animator.SetBool("isWalking", true);
                // StartCoroutine(PlayFootstepSounds(1.3f / (isRunning ? runSpeed : walkSpeed)));
            }

            // 开启脚步声检测 (与奔跑状态相关联)
            soundTrigger.SetActive(isRunning);
        }
        else // 没有移动输入
        {
            isWalking = false;
            // 关闭脚步声检测
            soundTrigger.SetActive(false);
        }
    }

        // Play footstep sounds with a delay based on movement speed
    // IEnumerator PlayFootstepSounds(float footstepDelay)
    // {
    //     isFootstepCoroutineRunning = true;
    //
    //     while (isWalking)
    //     {
    //         if (currentFootstepSounds.Length > 0)
    //         {
    //             int randomIndex = Random.Range(0, currentFootstepSounds.Length);
    //             audioSource.transform.position = footstepAudioPosition.position;
    //             audioSource.clip = currentFootstepSounds[randomIndex];
    //             audioSource.Play();
    //             yield return new WaitForSeconds(footstepDelay);
    //         }
    //         else
    //         {
    //             yield break;
    //         }
    //     }
    //
    //     isFootstepCoroutineRunning = false;
    // }

    // Detect ground surface and set the current footstep sounds array accordingly
    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Wood"))
    //     {
    //         currentFootstepSounds = woodFootstepSounds;
    //     }
    //     else if (other.CompareTag("Tile"))
    //     {
    //         currentFootstepSounds = tileFootstepSounds;
    //     }
    //     else if (other.CompareTag("Carpet"))
    //     {
    //         currentFootstepSounds = carpetFootstepSounds;
    //     }
    // }

    // // 用于碰撞检测，characterController只能检测Move时的碰撞
    // void OnControllerColliderHit(ControllerColliderHit hit) 
    // {
    //     // Debug.Log("撞到了：" + hit.collider.name);
    //     if (hit.gameObject.name == "狱卒")
    //     {
    //         Debug.Log("玩家碰上狱卒！");
    //         hit.collider.SendMessage("OnHitByPlayer", SendMessageOptions.DontRequireReceiver);
    //     }
    // }

    // 用于死掉
    public void Die()
    {
        Debug.Log("你，死了~");
        TimeManager.I.SkipToEndOfDay();
        Teleport();
    }
    // 用于传送
    public void Teleport(Transform target = null)
    {
        if (target is null)
            target = Res.I.playerResetTransform;

        Teleport(target.position, target.rotation);
    }
    public void Teleport(Vector3 position, Quaternion rotation)
    {
        characterController.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        characterController.enabled = true;
    }

    public void ChangePosture(Camera newCamera, Transform newParent = null, GameObject newPosture = null)
    {
        playerCam.enabled = false;
        playerCam = newCamera;
        playerCam.enabled = true;

        transform.SetParent(newParent);
        characterController.enabled = false;
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        playerCam.transform.localRotation = Quaternion.identity; // 重置相机相对于身体的局部旋转
        rotationX = 0f;
        characterController.enabled = true;

        if (newPosture == null)
            newPosture = gameObject;
        RotateGameObject = newPosture;
    }
    public void SleepMode(Transform parent)
    {
        transform.SetParent(parent);
        characterController.enabled = false;
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        playerCam.transform.localRotation = Quaternion.identity; // 重置相机相对于身体的局部旋转
        rotationX = 0f;
        characterController.enabled = true;
    }
    public void SetRotationObject(GameObject target)
    {
        RotateGameObject = target;
    }
    // 切换摄像机
    public void SetCamera(Camera newCamera)
    {
        playerCam = newCamera;
    }
    // 用于调整是否可移动，可转视角，可投掷
    public void LockAll()
    {
        canMove = false;
        canRotate = false;
        canZoom = false;
    }
    public void UnlockAll()
    {
        canMove = true;
        canRotate = true;
        canZoom = true;
    }
    public void LockMove()
    {
        canMove = false;
    }
    public void UnlockMove()
    {
        canMove = true;
    }
    public void LockRotate()
    {
        canRotate = false;
    }
    public void UnlockRotate()
    {
        canRotate = true;
    }
    public void LockZoom()
    {
        canZoom = false;
    }
    public void UnlockZoom()
    {
        canZoom = true;
    }
}