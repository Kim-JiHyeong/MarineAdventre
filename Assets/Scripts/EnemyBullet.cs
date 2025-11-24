using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f; // 총알의 속도

    void Start()
    {
        Destroy(gameObject, 5f); // 일정 시간 후 총알 제거
    }

    void Update()
    {
        // 총알을 아래로 이동
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }
}
