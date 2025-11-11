using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("UI References")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Text healthText; 

    private void Start()
    {
        // 시작 시 최대 체력으로 초기화
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    private void Update()
    {
        // 테스트용: 키보드 입력으로 체력 증감
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10f);
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            Heal(10f);
        }
    }

    // 체력 감소
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }

        Debug.Log($"Damage Taken! Current Health: {currentHealth}");
    }

    // 체력 회복
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();

        Debug.Log($"Healed! Current Health: {currentHealth}");
    }

    // UI 업데이트
    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{currentHealth} / {maxHealth}";
        }
    }

    // 사망 처리
    private void Die()
    {
        Debug.Log("Player Died!");
        // 나중에 게임 오버 처리 추가
    }

    // 외부에서 현재 체력 확인용
    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
}
