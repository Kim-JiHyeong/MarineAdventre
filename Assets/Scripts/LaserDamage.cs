using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserDamage : MonoBehaviour
{
    public int damage = 1;
    public float damageDelay = 0.8f;
    public float activeDuration = 1f;         // 콜라이더 활성 유지 시간

    private Collider2D laserCollider;

    private void Start()
    {
        laserCollider = GetComponent<Collider2D>();
        laserCollider.enabled = false;  // 처음에는 비활성화

        // 0.7초 뒤에 콜라이더 활성화
        Invoke(nameof(EnableCollider), damageDelay);
    }

    void EnableCollider()
    {
        laserCollider.enabled = true;

        // 활성화 유지 시간 후 비활성화 호출
        Invoke(nameof(DisableCollider), activeDuration);
    }

    void DisableCollider()
    {
        laserCollider.enabled = false;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>()?.TakeDamage(damage);
        }
    }
}
