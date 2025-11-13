using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    [Header("인벤토리")]
    [Tooltip("보유 중인 아이템 목록")]
    public List<ItemData> items = new List<ItemData>();

    [Header("UI (Optional)")]
    [Tooltip("아이템 정보 표시 텍스트")]
    public Text itemInfoText;

    // 컴포넌트 참조
    private PlayerController playerController;
    private HealthManager healthManager;

    // 원래 값 저장 (효과 종료 후 복구용)
    private float originalMoveSpeed;
    private float originalJumpForce;

    // 현재 활성화된 효과
    private Coroutine currentEffectCoroutine;

    private void Start()
    {
        // 컴포넌트 가져오기
        playerController = GetComponent<PlayerController>();
        healthManager = GetComponent<HealthManager>();

        // 원래 값 저장
        if (playerController != null)
        {
            originalMoveSpeed = playerController.moveSpeed;
            originalJumpForce = playerController.jumpForce;
        }

        // UI 초기화
        if (itemInfoText != null)
        {
            itemInfoText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        // 숫자 키로 아이템 사용
        if (Input.GetKeyDown(KeyCode.Alpha1) && items.Count > 0)
        {
            UseItem(0); // 첫 번째 아이템 사용
        }
    }

    /// 아이템 획득
    public void AddItem(ItemData itemData)
    {
        items.Add(itemData);
        Debug.Log($"[Inventory] {itemData.itemName} 획득! (보유: {items.Count}개)");

        ShowItemNotification(itemData);
    }

    /// 아이템 사용
    public void UseItem(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            Debug.LogWarning("사용할 아이템이 없습니다!");
            return;
        }

        ItemData item = items[index];

        // 아이템 타입에 따른 효과 적용
        switch (item.itemType)
        {
            case ItemType.SpeedBoost:
                ApplySpeedBoost(item);
                break;

            case ItemType.JumpBoost:
                ApplyJumpBoost(item);
                break;

            case ItemType.HealthRestore:
                ApplyHealthRestore(item);
                break;
        }

        // 아이템 사용 후 제거
        items.RemoveAt(index);
        Debug.Log($"[Inventory] {item.itemName} 사용! (남은 아이템: {items.Count}개)");
    }

    /// 속도 부스트 효과 (Coroutine 사용)
    private void ApplySpeedBoost(ItemData item)
    {
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController를 찾을 수 없습니다!");
            return;
        }

        // 이전 효과가 있으면 중지
        if (currentEffectCoroutine != null)
        {
            StopCoroutine(currentEffectCoroutine);
            ResetPlayerStats();
        }

        // 새 효과 시작
        currentEffectCoroutine = StartCoroutine(SpeedBoostCoroutine(item));
    }

    /// 속도 부스트 코루틴
    private IEnumerator SpeedBoostCoroutine(ItemData item)
    {
        Debug.Log($"속도 부스트 시작! ({item.effectDuration}초 동안 {item.effectPower}배)");

        // 속도 증가
        playerController.moveSpeed = originalMoveSpeed * item.effectPower;

        // UI 표시
        if (itemInfoText != null)
        {
            itemInfoText.text = $"속도 부스트!\n({item.effectDuration:F1}초)";
            itemInfoText.gameObject.SetActive(true);
        }

        // 지속 시간 대기
        float elapsedTime = 0f;
        while (elapsedTime < item.effectDuration)
        {
            elapsedTime += Time.deltaTime;

            // UI 업데이트 (남은 시간)
            if (itemInfoText != null)
            {
                float remainingTime = item.effectDuration - elapsedTime;
                itemInfoText.text = $" 속도 부스트!\n({remainingTime:F1}초)";
            }

            yield return null;
        }

        // 효과 종료
        ResetPlayerStats();
        Debug.Log("속도 부스트 종료!");

        // UI 숨김
        if (itemInfoText != null)
        {
            itemInfoText.gameObject.SetActive(false);
        }

        currentEffectCoroutine = null;
    }

    /// 점프력 부스트 효과 (Coroutine 사용)
    private void ApplyJumpBoost(ItemData item)
    {
        if (playerController == null)
        {
            Debug.LogWarning("PlayerController를 찾을 수 없습니다!");
            return;
        }

        // 이전 효과가 있으면 중지
        if (currentEffectCoroutine != null)
        {
            StopCoroutine(currentEffectCoroutine);
            ResetPlayerStats();
        }

        // 새 효과 시작
        currentEffectCoroutine = StartCoroutine(JumpBoostCoroutine(item));
    }

    /// 점프력 부스트 코루틴
    private IEnumerator JumpBoostCoroutine(ItemData item)
    {
        Debug.Log($"점프 부스트 시작! ({item.effectDuration}초 동안 {item.effectPower}배)");

        // 점프력 증가
        playerController.jumpForce = originalJumpForce * item.effectPower;

        // UI 표시
        if (itemInfoText != null)
        {
            itemInfoText.text = $"점프 부스트!\n({item.effectDuration:F1}초)";
            itemInfoText.gameObject.SetActive(true);
        }

        // 지속 시간 대기
        float elapsedTime = 0f;
        while (elapsedTime < item.effectDuration)
        {
            elapsedTime += Time.deltaTime;

            // UI 업데이트
            if (itemInfoText != null)
            {
                float remainingTime = item.effectDuration - elapsedTime;
                itemInfoText.text = $"점프 부스트!\n({remainingTime:F1}초)";
            }

            yield return null;
        }

        // 효과 종료
        ResetPlayerStats();
        Debug.Log("점프 부스트 종료!");

        // UI 숨김
        if (itemInfoText != null)
        {
            itemInfoText.gameObject.SetActive(false);
        }

        currentEffectCoroutine = null;
    }

    /// 체력 회복 (즉시 효과)
    private void ApplyHealthRestore(ItemData item)
    {
        if (healthManager == null)
        {
            Debug.LogWarning("HealthManager를 찾을 수 없습니다!");
            return;
        }

        // 체력 회복
        float healAmount = item.effectPower * 10f; // effectPower를 회복량으로 사용
        healthManager.Heal(healAmount);

        Debug.Log($"체력 {healAmount} 회복!");
    }

    /// 플레이어 스탯 원래대로 복구
    private void ResetPlayerStats()
    {
        if (playerController != null)
        {
            playerController.moveSpeed = originalMoveSpeed;
            playerController.jumpForce = originalJumpForce;
        }
    }

    /// 아이템 획득 알림 표시
    private void ShowItemNotification(ItemData itemData)
    {
        if (itemInfoText != null)
        {
            StartCoroutine(ShowNotificationCoroutine($"{itemData.itemName} 획득!\n(1키로 사용)"));
        }
    }

    /// 알림 표시 코루틴
    private IEnumerator ShowNotificationCoroutine(string message)
    {
        itemInfoText.text = message;
        itemInfoText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        itemInfoText.gameObject.SetActive(false);
    }
}
