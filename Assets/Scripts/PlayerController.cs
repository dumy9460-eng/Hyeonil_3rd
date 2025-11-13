using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;  // PlayerInventory에서 접근 가능하도록 public
    public float jumpForce = 5f;  // PlayerInventory에서 접근 가능하도록 public
    [Header("Camera Reference")]
    [SerializeField] private Transform cameraTransform;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 3f;  // 상호작용 범위
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private Text objectInfoText;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private InteractableObject currentInteractable;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
            if (cameraTransform == null)
            {
                Debug.LogError("PlayerController: Main Camera를 찾을 수 없습니다!");
            }
        }

        // ObjectInfoText 초기 비활성화
        if (objectInfoText != null)
        {
            objectInfoText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("PlayerController: objectInfoText가 할당되지 않았습니다!");
        }
    }

    private void FixedUpdate()
    {
        // 이동 처리
        Move();

        // 지면 체크
        CheckGround();
    }

    private void Update()
    {
        CheckLookAtObject();
    }

    /// <summary>
    /// 플레이어 주변의 Interactable 오브젝트 감지 (거리 기반)
    /// </summary>
    private void CheckLookAtObject()
    {
        // 카메라가 없으면 실행 안 함
        if (cameraTransform == null)
            return;

        // 1. 화면 정중앙 좌표 계산
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);

        // 1.5 화면 중앙에서 월드 공간으로 Ray 생성  //트러블슈팅: 이전에는 중앙에서 생성안했기에 Ray가 플레이어만 맞추는 현상
        Ray ray = Camera.main.ScreenPointToRay(screenCenter);
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * interactionRange, Color.red);

        // 2. Raycast 실행
        if (Physics.Raycast(ray, out hit, interactionRange, interactableLayer))
        {
            Debug.Log($"[Raycast] 맞은 오브젝트: {hit.collider.name}");

            // 3. 맞은 오브젝트에서 InteractableObject 컴포넌트 찾기
            InteractableObject interactable = hit.collider.GetComponent<InteractableObject>();

            // 4. 새로운 오브젝트를 바라보는 경우
            if (interactable != null && interactable != currentInteractable)
            {
                // 이전 오브젝트 처리
                if (currentInteractable != null)
                {
                    currentInteractable.OnLookAway();
                }

                // 새 오브젝트 처리
                currentInteractable = interactable;
                currentInteractable.OnLookAt();
                ShowObjectInfo(currentInteractable);

                Debug.Log($"[Raycast] 바라보는 오브젝트: {currentInteractable.GetObjectName()}");
            }
        }
        else
        {
            // 5. 아무것도 안 맞았을 때 (하늘이나 먼 곳을 바라봄)
            if (currentInteractable != null)
            {
                currentInteractable.OnLookAway();
                HideObjectInfo();
                currentInteractable = null;
            }
        }
    }

    // UI 표시 메서드
    private void ShowObjectInfo(InteractableObject interactable)
    {
        if (objectInfoText != null)
        {
            objectInfoText.text = interactable.GetObjectName() + "\n" + interactable.GetObjectDescription();
            objectInfoText.gameObject.SetActive(true);
        }
    }

    // UI 숨김 메서드
    private void HideObjectInfo()
    {
        if (objectInfoText != null)
        {
            objectInfoText.text = "";
            objectInfoText.gameObject.SetActive(false);
        }
    }

    private void Move()
    {
        Vector3 movement; // 변수 선언을 맨 위로!

        // 카메라가 없으면 기존 방식 사용
        if (cameraTransform == null)
        {
            movement = new Vector3(moveInput.x, 0f, moveInput.y);
            rb.AddForce(movement * moveSpeed, ForceMode.Force);
            return;
        }

        // 1. 카메라의 전방/우측 방향 가져오기
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        // 2. Y축 성분 제거 (수평 이동만)
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        // 3. 정규화 (방향만 남기고 크기 1로)
        cameraForward.Normalize();
        cameraRight.Normalize();

        // 4. 입력을 카메라 기준으로 변환
        movement = (cameraForward * moveInput.y) + (cameraRight * moveInput.x);

        // 5. 힘 적용 (ForceMode.Force)
        rb.AddForce(movement * moveSpeed, ForceMode.Force);

        // 6. 최대 속도 제한
        Vector3 horizontalVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (horizontalVelocity.magnitude > moveSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * moveSpeed;
            rb.velocity = new Vector3(horizontalVelocity.x, rb.velocity.y, horizontalVelocity.z);
        }
    }

    private void CheckGround()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        }
    }

    // Input System이 자동으로 호출하는 메서드들
    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (isGrounded)
        {
            // ForceMode.Impulse 사용 (순간적인 힘)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // 지면 체크
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        // Raycast 시각화 (Scene 뷰에서 확인 가능)
        if (cameraTransform != null && Application.isPlaying)
        {
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
            Ray ray = Camera.main.ScreenPointToRay(screenCenter);

            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(ray.origin, ray.direction * interactionRange);
        }
    }
}
