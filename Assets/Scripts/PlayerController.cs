using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded;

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

    private void Move()
    {
        // 입력값을 3D 이동 벡터로 변환
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);

        // ForceMode.Force 사용 (지속적인 힘)
        rb.AddForce(movement * moveSpeed, ForceMode.Force);

        // 최대 속도 제한 (선택사항)
        Vector3 horizontalVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (horizontalVelocity.magnitude > moveSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * moveSpeed;
            rb.velocity = new Vector3(horizontalVelocity.x, rb.velocity.y, horizontalVelocity.z);
        }
    }

    private void CheckGround()
    {
        // Raycast나 OverlapSphere로 지면 체크
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        }
    }

    // Input System 콜백 함수
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        // 버튼을 눌렀을 때만 (떼는 순간 말고)
        if (context.performed && isGrounded)
        {
            // ForceMode.Impulse 사용 (순간적인 힘)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // 디버그용 - 지면 체크 영역 시각화
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
