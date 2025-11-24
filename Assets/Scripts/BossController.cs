using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    public int maxHealth = 50;  // 최대 체력
    private int Health;

    public float moveSpeed = 2f;  // 이동 속도
    public float leftLimit = -3.5f;  // 좌측 한계
    public float rightLimit = 3.5f;  // 우측 한계

    public GameObject bulletPrefab;      // 총알 프리팹
    public Transform bulletSpawn1;       // 첫 번째 총구 위치
    public Transform bulletSpawn2;       // 두 번째 총구 위치
    public float fireRate = 1.5f;        // 총알 발사 간격(초)

    public GameObject LaserPrefab;      // 레이저 빔 프리팹
    public Transform LaserPoint;         // 레이저 발사 위치
    public float LaserInterval = 8f;    // 8초 주기
    private bool isLaser = false; // 보스가 레이저 발사중인지

    private bool movingRight = true;
    private float nextFireTime = 0f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private bool canAttack = false; // 공격 시작 가능 여부

    void Start()
    {
        Health = maxHealth;  // 초기 체력 설정
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        // 5초 후 공격 시작
        StartCoroutine(StartAttackAfterDelay(5f));

        // 레이저 소환 코루틴 시작하되, canAttack이 true일 때만 발사
        StartCoroutine(SpawnLaserRoutine());
    }

    void Update()
    {
        if (!isLaser && canAttack)
        {
            Move();

            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }
    private void Move()
    {
        float step = moveSpeed * Time.deltaTime;

        if (movingRight)
        {
            transform.position += Vector3.right * step;
            if (transform.position.x >= rightLimit)
                movingRight = false;
        }
        else
        {
            transform.position += Vector3.left * step;
            if (transform.position.x <= leftLimit)
                movingRight = true;
        }
    }
    private void Shoot()
    {
        if (bulletSpawn1 != null)
            Instantiate(bulletPrefab, bulletSpawn1.position, bulletSpawn1.rotation);

        if (bulletSpawn2 != null)
            Instantiate(bulletPrefab, bulletSpawn2.position, bulletSpawn2.rotation);
    }

    // 보스가 데미지를 받을 때 호출되는 함수
    public void BossTakeDamage(int damage = 1)
    {
        Health -= damage;
        Debug.Log("보스 체력: " + Health);

        // 피격 효과 시작
        StartCoroutine(HitEffect());

        if (Health <= 0)
        {
            Die();
        }
    }

    private IEnumerator HitEffect()
    {
        // 색상을 어둡게 (예: 10% 어둡게)
        spriteRenderer.color = originalColor * 0.9f;

        // 0.1초간 유지
        yield return new WaitForSeconds(0.1f);

        // 원래 색으로 복구
        spriteRenderer.color = originalColor;
    }

    private IEnumerator StartAttackAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        canAttack = true;
    }

    private IEnumerator SpawnLaserRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(LaserInterval);

            if (!canAttack)
                continue;

            isLaser = true;               // 레이저 발사 시작

            // 레이저 빔 생성
            GameObject Laser = Instantiate(LaserPrefab, LaserPoint.position, LaserPoint.rotation);

            // 필요하면 laser 오브젝트의 애니메이션 자동 실행됨

            // 일정 시간 후 자동 제거 (2.5초 후)
            Destroy(Laser, 2.5f);

            // 레이저 지속 시간만큼 대기 후 isLaser false
            yield return new WaitForSeconds(2.5f);

            isLaser = false;              // 레이저 발사 종료
        }
    }

    private void Die()
    {
        Debug.Log("보스 사망!");
        // 사망 시 연출, 점수 증가, 씬 전환 등 처리
        Destroy(gameObject);
    }
}