using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Object Information")]
    [SerializeField] private string objectName = "Unknown Object";
    [TextArea(3, 5)]
    [SerializeField] private string objectDescription = "This is an interactable object.";

    // 외부에서 정보를 가져올 수 있도록
    public string GetObjectName()
    {
        return objectName;
    }

    public string GetObjectDescription()
    {
        return objectDescription;
    }

    // 플레이어가 바라볼 때 호출
    public void OnLookAt()
    {
        // 나중에 하이라이트 효과 추가 가능
        Debug.Log("Looking at: " + objectName);
    }

    // 플레이어가 시선을 벗어났을 때
    public void OnLookAway()
    {
        // 하이라이트 효과 제거 가능
    }
}
