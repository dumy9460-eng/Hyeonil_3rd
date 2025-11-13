using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Header("아이템 데이터")]
    [Tooltip("이 아이템의 데이터 (ScriptableObject)")]
    public ItemData itemData;

    [Header("회전 효과 (Optional)")]
    [Tooltip("아이템이 회전하는 속도")]
    public float rotationSpeed = 50f;

    private void Update()
    {
        // 아이템 회전 (시각적 효과)
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 플레이어가 범위 내 진입했을 때 (Trigger)
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        // 플레이어인지 확인
        if (other.CompareTag("Player"))
        {
            // 플레이어의 Inventory 가져오기
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();

            if (inventory != null && itemData != null)
            {
                // 아이템 획득
                inventory.AddItem(itemData);

                Debug.Log($"아이템 획득: {itemData.itemName}");

                // 아이템 오브젝트 제거
                Destroy(gameObject);
            }
        }
    }
}
