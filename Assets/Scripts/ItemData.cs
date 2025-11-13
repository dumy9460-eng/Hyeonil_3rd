using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// 아이템 데이터를 저장하는 ScriptableObject
/// Assets 폴더에서 우클릭으로 생성 가능
[CreateAssetMenu(fileName = "NewItem", menuName = "ScriptableObjects/ItemData", order = 1)]
public class ItemData : ScriptableObject
{
    [Header("아이템 기본 정보")]
    [Tooltip("아이템 이름")]
    public string itemName = "아이템";

    [TextArea(3, 5)]
    [Tooltip("아이템 설명")]
    public string itemDescription = "이 아이템은...";

    [Header("아이템 효과")]
    [Tooltip("아이템 타입")]
    public ItemType itemType = ItemType.SpeedBoost;

    [Tooltip("효과 지속 시간 (초)")]
    public float effectDuration = 5f;

    [Tooltip("효과 강도 (배율)")]
    public float effectPower = 2f;
}

public enum ItemType
{
    SpeedBoost,      // 이동 속도 증가
    JumpBoost,       // 점프력 증가
    HealthRestore    // 체력 회복
}

