using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f; // 총알의 속도

    void Start()
    {
        Destroy(gameObject, 5f); // 일정 시간 후 총알 제거
    }

    void Update()
    {
        // 총알을 위로 이동
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 적과 충돌 시
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);  // 적 파괴
            Destroy(gameObject);  // 총알 파괴
        }
        else if (other.CompareTag("Boss"))
        {
            other.GetComponent<BossController>().BossTakeDamage();
            Destroy(gameObject);  // 총알 파괴
        }
    }
}
