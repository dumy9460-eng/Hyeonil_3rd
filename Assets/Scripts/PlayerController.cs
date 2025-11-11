using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Raycast Settings")]  // ← 새로 추가!
    [SerializeField] private float raycastDistance = 5f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private Text objectInfoText;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private InteractableObject currentLookingObject;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // 이동 처리
        Move();

        // 지면 체크
        CheckGround();
    }

    private void Update()  // ← Update 메서드 추가!
    {
        PerformRaycast();
    }

    private void PerformRaycast()
    {
        // 카메라 중앙에서 Ray 발사
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        // Raycast 수행
        if (Physics.Raycast(ray, out hit, raycastDistance, interactableLayer))
        {
            // 조사 가능한 오브젝트인지 확인
            InteractableObject interactable = hit.collider.GetComponent<InteractableObject>();

            if (interactable != null)
            {
                // 새로운 오브젝트를 바라보기 시작했을 때
                if (currentLookingObject != interactable)
                {
                    if (currentLookingObject != null)
                    {
                        currentLookingObject.OnLookAway();
                    }

                    currentLookingObject = interactable;
                    currentLookingObject.OnLookAt();
                }

                // UI에 정보 표시
                if (objectInfoText != null)
                {
                    objectInfoText.text = currentLookingObject.GetObjectName() + "\n" +
                                         currentLookingObject.GetObjectDescription();
                }

                // 디버그용
                Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.green);
            }
        }
        else
        {
            // 아무것도 바라보지 않을 때
            if (currentLookingObject != null)
            {
                currentLookingObject.OnLookAway();
                currentLookingObject = null;
            }

            // UI 텍스트 지우기
            if (objectInfoText != null)
            {
                objectInfoText.text = "";
            }

            // 디버그용
            Debug.DrawRay(ray.origin, ray.direction * raycastDistance, Color.red);
        }
    }

    private void Move()
    {
        // 입력값을 3D 이동 벡터로 변환
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);

        // ForceMode.Force 사용 (지속적인 힘)
        rb.AddForce(movement * moveSpeed, ForceMode.Force);

        // 최대 속도 제한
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
    // Behavior가 "Send Messages"일 때 작동!

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        Debug.Log($"Move Input: {moveInput}");  // 디버그용
    }

    private void OnJump(InputValue value)
    {
        if (isGrounded)
        {
            // ForceMode.Impulse 사용 (순간적인 힘)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            Debug.Log("Jump!");  // 디버그용
        }
    }

    // 디버그용 - 지면 체크 영역 시각화
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
