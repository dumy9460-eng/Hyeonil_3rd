using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [Header("Jump Pad Settings")]
    [Tooltip("점프대의 힘 (높을수록 높이 튀어오름)")]
    [SerializeField] private float jumpPower = 15f;

    [Tooltip("쿨다운 시간 (초) - 연속 튀어오름 방지")]
    [SerializeField] private float cooldownTime = 0.5f;

    [Header("Visual Feedback (Optional)")]
    [Tooltip("점프 시 색상 변경")]
    [SerializeField] private bool useColorFeedback = true;

    [Tooltip("점프 시 보여줄 색상")]
    [SerializeField] private Color jumpColor = Color.yellow;

    // 내부 변수
    private bool canJump = true;
    private Renderer rend;
    private Color originalColor;

    private void Start()
    {
        // Renderer 가져오기 (색상 변경용)
        rend = GetComponent<Renderer>();
        if (rend != null)
        {
            originalColor = rend.material.color;
        }
    }

    /// <summary>
    /// 충돌 감지 - 플레이어가 점프대에 닿았을 때
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        // 쿨다운 중이면 무시
        if (!canJump)
            return;

        // 충돌한 오브젝트의 Rigidbody 가져오기
        Rigidbody rb = collision.rigidbody;

        // Rigidbody가 없으면 무시 (정적 오브젝트)
        if (rb == null)
            return;

        // 플레이어인지 확인 (Tag 또는 이름으로)
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.name == "Player")
        {
            // 점프 실행
            LaunchPlayer(rb);
        }
    }

    /// <summary>
    /// 플레이어를 위로 발사
    /// </summary>
    private void LaunchPlayer(Rigidbody rb)
    {
        // 기존 Y축 속도 초기화 (이전 낙하 속도 제거)
        Vector3 velocity = rb.velocity;
        velocity.y = 0f;
        rb.velocity = velocity;

        // 위쪽으로 순간적인 힘 가하기 (ForceMode.Impulse)
        rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);

        Debug.Log($"JumpPad: 플레이어 발사! (힘: {jumpPower})");

        // 시각적 피드백
        if (useColorFeedback)
        {
            StartCoroutine(FlashColor());
        }

        // 쿨다운 시작
        StartCoroutine(CooldownRoutine());
    }

    /// <summary>
    /// 쿨다운 코루틴 - 일정 시간 동안 점프 비활성화
    /// </summary>
    private IEnumerator CooldownRoutine()
    {
        canJump = false;
        yield return new WaitForSeconds(cooldownTime);
        canJump = true;
    }

    /// <summary>
    /// 색상 깜빡임 효과 (시각적 피드백)
    /// </summary>
    private IEnumerator FlashColor()
    {
        if (rend != null)
        {
            // 점프 색상으로 변경
            rend.material.color = jumpColor;

            // 0.2초 대기
            yield return new WaitForSeconds(0.2f);

            // 원래 색상으로 복구
            rend.material.color = originalColor;
        }
    }

    /// <summary>
    /// Scene 뷰에서 점프 방향 시각화
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // 점프 방향 화살표
        Gizmos.color = Color.green;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.up * (jumpPower * 0.2f); // 시각화용 스케일

        Gizmos.DrawLine(startPos, endPos);
        Gizmos.DrawSphere(endPos, 0.2f);
    }
}
