using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 3인칭 카메라 컨트롤러
/// 마우스로 플레이어 주변을 회전하며 볼 수 있게 함
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("타겟 설정")]
    [Tooltip("카메라가 따라갈 플레이어")]
    [SerializeField] private Transform target;

    [Header("카메라 거리")]
    [Tooltip("플레이어로부터의 거리")]
    [SerializeField] private float distance = 10f;

    [Tooltip("플레이어 위 오프셋 (높이)")]
    [SerializeField] private float height = 5f;

    [Header("회전 설정")]
    [Tooltip("마우스 감도 (좌우)")]
    [SerializeField] private float mouseSensitivityX = 3f;

    [Tooltip("마우스 감도 (상하)")]
    [SerializeField] private float mouseSensitivityY = 3f;

    [Tooltip("상하 회전 제한 (최소 각도)")]
    [SerializeField] private float minYAngle = -20f;

    [Tooltip("상하 회전 제한 (최대 각도)")]
    [SerializeField] private float maxYAngle = 80f;

    [Header("부드러운 움직임")]
    [Tooltip("카메라 이동 부드러움 정도")]
    [SerializeField] private float smoothSpeed = 10f;

    // 현재 회전 각도
    private float currentX = 0f;
    private float currentY = 20f;

    private void Start()
    {
        // 타겟이 없으면 Player 찾기
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("[Camera] Player를 타겟으로 설정했습니다.");
            }
            else
            {
                Debug.LogError("[Camera] Player를 찾을 수 없습니다! Player 오브젝트에 'Player' 태그를 설정하세요.");
            }
        }

        // 커서 잠금 (옵션)
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // 1. 마우스 입력 받기
        HandleMouseInput();

        // 2. 카메라 위치 계산
        UpdateCameraPosition();
    }

    /// <summary>
    /// 마우스 입력 처리
    /// </summary>
    private void HandleMouseInput()
    {
        // 마우스 우클릭 중일 때만 회전 (선택사항)
        // if (Input.GetMouseButton(1))  // 우클릭
        // {
        //     float mouseX = Input.GetAxis("Mouse X") * mouseSensitivityX;
        //     float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivityY;
        // }

        // 항상 회전 (기본)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivityX;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivityY;

        // 좌우 회전 (Y축, 무제한)
        currentX += mouseX;

        // 상하 회전 (X축, 제한 있음)
        currentY -= mouseY;
        currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);
    }

    /// <summary>
    /// 카메라 위치 및 회전 업데이트
    /// </summary>
    private void UpdateCameraPosition()
    {
        // 1. 타겟 위치 (플레이어 위치 + 높이 오프셋)
        Vector3 targetPosition = target.position + Vector3.up * height;

        // 2. 회전 쿼터니언 생성
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        // 3. 카메라가 있어야 할 위치 계산
        // 타겟 뒤쪽으로 distance만큼 떨어진 위치
        Vector3 desiredPosition = targetPosition - (rotation * Vector3.forward * distance);

        // 4. 부드럽게 이동
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 5. 카메라가 타겟을 바라보게
        transform.LookAt(targetPosition);
    }

    // ===============================
    // 디버그용 기즈모
    // ===============================
    private void OnDrawGizmosSelected()
    {
        if (target == null) return;

        // 타겟 위치
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(target.position + Vector3.up * height, 0.5f);

        // 카메라 거리
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(target.position + Vector3.up * height, transform.position);
    }
}
