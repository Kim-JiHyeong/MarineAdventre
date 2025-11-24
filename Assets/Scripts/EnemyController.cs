using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public enum EnemyType { Simple, Shooter }  // 적의 유형을 구분
    public EnemyType enemyType;  // 적의 유형 선택

    // 점수값 (Inspector에서 조절 가능)
    public int scoreValue;

    public float moveSpeed = 5f;  // 적의 이동 속도
    public GameObject bulletPrefab;  // 적의 총알 프리팹
    public Transform bulletSpawn;    // 총알 발사 위치
    public float fireRate = 2f;    // 총알 발사 간격 (초)

    private float nextFireTime = 0f;  // 다음 발사 시간
    private Rigidbody2D rb;  // Rigidbody2D 컴포넌트

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (enemyType == EnemyType.Simple)
        {
            rb.velocity = Vector2.down * moveSpeed;  // 간단한 내려오는 우주선
        }
        else if (enemyType == EnemyType.Shooter)
        {
            rb.velocity = Vector2.down * moveSpeed;  // 슈터형 적도 아래로 이동하게 설정
            StartCoroutine(ShootRoutine());  // 총을 쏘는 우주선
        }

        switch (enemyType)
        {
            case EnemyType.Simple:
                scoreValue = 1;
                break;
            case EnemyType.Shooter:
                scoreValue = 2;
                break;
        }
    }

    private IEnumerator ShootRoutine()
    {
        while (true)
        {
            if (Time.time > nextFireTime)
            {
                nextFireTime = Time.time + fireRate;  // 다음 발사 시간 설정
                Shoot();  // 총알 발사
            }
            yield return null;  // 한 프레임 대기
        }
    }

    void Shoot()
    {
        if (bulletSpawn != null)
        {
            Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);  // 총알 발사
        }
        else
        {
            Debug.LogError("Bullet Spawn Transform not assigned in the Inspector!");
        }
    }

    public void Die()
    {
        // 점수 추가
        GameManager.Instance.AddScore(scoreValue);

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            // 총알과 충돌 시 적을 파괴하고 총알도 파괴
            Die();
            Destroy(other.gameObject);  // 총알 파괴
        }
    }

    private void Update()
    {
        // 화면 밖으로 나가면 삭제 (Y축 하단으로 이동)
        if (transform.position.y < -15f)  // 화면 아래로 벗어났을 때
        {
            Destroy(gameObject);  // 적 삭제
        }
    }
}

