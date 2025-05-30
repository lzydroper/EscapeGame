using System.Collections;
using System.Collections.Generic;
using Inventory;
using UnityEngine;

// 复制的别人的脚本
// This Will Auto Add Character Controller To Gameobject If It's Not Already Applied:
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Camera:
    public Camera playerCam;

    // Movement Settings:
    public float walkSpeed = 3f;
    public float runSpeed = 5f;
    public float creepSpeed = 1f;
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

        RotateGameObject = gameObject;
    }

    void Update()
    {
        // 按下R键尝试使用当前物品
        if (Input.GetKey(KeyCode.R) &&
            InventoryManager.I.GetSelectedItem().usable &&
            Res.I.menuState == MenuState.CLOSED)
        {
            InventoryManager.I.UseSelectedItem();
        }
        
        // Walking/Running In Action:
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        bool isCreeping = Input.GetKey(KeyCode.LeftControl);

        float moveSpeed = walkSpeed;
        if (isCreeping)     // 蹲伏优先级最高
            moveSpeed = creepSpeed;
        else if (isRunning)
            moveSpeed = runSpeed;

        float curSpeedX = canMove ? moveSpeed * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? moveSpeed * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        // Jumping In Action:
        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpPower;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }
        
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        // Camera Movement In Action:
        if (canRotate)
        {
            // 上下
            rotationX -= Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            Quaternion targetRotationX = Quaternion.Euler(rotationX, 0, 0);
            playerCam.transform.localRotation = Quaternion.Slerp(playerCam.transform.localRotation, targetRotationX, Time.deltaTime * cameraRotationSmooth);

            rotationY += Input.GetAxis("Mouse X") * lookSpeed;
            Quaternion targetRotationY = Quaternion.Euler(RotateGameObject.transform.localEulerAngles.x, rotationY, RotateGameObject.transform.localEulerAngles.z);
            RotateGameObject.transform.localRotation = Quaternion.Slerp(RotateGameObject.transform.localRotation, targetRotationY, Time.deltaTime * cameraRotationSmooth);
        }

        // Zooming In Action:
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

        // Play footstep sounds when walking
        if (curSpeedX != 0f || curSpeedY != 0f)
        {
            if (!isWalking && !isFootstepCoroutineRunning)
            {
                isWalking = true;
                // StartCoroutine(PlayFootstepSounds(1.3f / (isRunning ? runSpeed : walkSpeed)));
            }
            
            // 开启脚步声检测
            soundTrigger.SetActive(isRunning);
        }
        else if (curSpeedX == 0f && curSpeedY == 0f)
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
        canZoom = false;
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
