using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public GameObject bulletPrefab;  // 총알 프리팹
    public Transform bulletSpawn;    // 총알 발사 위치
    public float fireRate = 0.5f;    // 총알 발사 간격
    public float moveSpeed = 5f;  // 이동 속도

    private float nextFireTime = 0f;  // 다음 발사 시간
    private Rigidbody2D rb;  // Rigidbody2D 컴포넌트

    // 화면 경계
    private float screenWidth;
    private float screenHeight;

    public int maxLives = 3;     // 최대 목숨 수
    private int life;    // 현재 목숨 수
    public float invincibleDuration = 2f;  // 무적 시간 (초)
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    private bool isRespawning = false;  // 리스폰 중 여부

    void Start()
    {
        // Rigidbody2D 컴포넌트 가져오기
        rb = GetComponent<Rigidbody2D>();

        // 미끄러짐을 살짝 줄이기 위한 drag 설정 (0보다 작은 값을 설정)
        rb.drag = 1f;  // 속도 감소 정도 설정 (미끄러짐을 줄이기 위한 설정)
        rb.angularDrag = 1f;  // 회전 미끄러짐 방지

        // 화면 크기 구하기
        screenWidth = Camera.main.orthographicSize * Camera.main.aspect; // 화면 가로
        screenHeight = Camera.main.orthographicSize;  // 화면 세로

        life = maxLives;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // WASD 입력에 따라 이동
        float horizontal = Input.GetAxis("Horizontal");  // 좌우 이동
        float vertical = Input.GetAxis("Vertical");      // 상하 이동

        // 이동 벡터 계산
        Vector2 movement = new Vector2(horizontal, vertical) * moveSpeed;

        // Rigidbody2D에 적용하여 플레이어 이동 (속도 적용)
        rb.velocity = new Vector2(movement.x, movement.y);

        // 플레이어가 화면 밖으로 나가지 않도록 위치 제한
        ClampPlayerPosition();

        // Enter 키를 눌렀을 때 총알 발사
        if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) && Time.time > nextFireTime && !isRespawning)
        {
            nextFireTime = Time.time + fireRate;  // 다음 발사 시간 설정
            Shoot();  // 총알 발사 함수 호출
        }
    }

    // 플레이어가 피해를 입었을 때 호출하는 함수
    public void TakeDamage(int damage)
    {
        if (isInvincible)
            return;  // 무적 상태면 피해를 입지 않음

        life -= damage;
        GameManager.Instance.UpdateLifeUI(life);
        Debug.Log("남은 목숨: " + life);

        if (life <= 0)
        {
            Die();  // 목숨이 0이면 게임 오버 처리
        }
        else
        {
            // 데미지를 입으면 리스폰 처리
            StartCoroutine(Respawn());
        }
    }

    private IEnumerator Respawn()
    {
        isRespawning = true;

        spriteRenderer.enabled = false;
        GetComponent<Collider2D>().enabled = false;
        rb.velocity = Vector2.zero;
        Debug.Log("비활성화");

        yield return new WaitForSeconds(2f);  // 2초 대기

        // 리스폰 위치로 이동 및 상태 초기화
        transform.position = new Vector3(0, -8, 0); // 리스폰 위치 (0,0,0)
        Debug.Log("플레이어 리스폰 위치로 이동");

        spriteRenderer.enabled = true;
        GetComponent<Collider2D>().enabled = true;
        isRespawning = false;  // 리스폰 종료
        Debug.Log("활성화");

        isInvincible = true;      // 무적 상태 시작
        Debug.Log("무적 상태 시작");
        StartCoroutine(InvincibleCoroutine());  // 무적 상태에서 깜빡임 효과 적용
    }

    private IEnumerator InvincibleCoroutine()
    {
        float elapsed = 0f;
        float blinkInterval = 0.3f;  // 깜빡임 주기 (0.3초)

        while (elapsed < invincibleDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;  // 켜고 끄기 반복
            yield return new WaitForSeconds(blinkInterval);    // 일정 시간 대기
            elapsed += blinkInterval;
        }

        spriteRenderer.enabled = true;  // 깜빡임 끝나면 정상적으로 보이도록 켜기
        isInvincible = false;  // 무적 상태 종료
        Debug.Log("무적 상태 종료");
    }

    private void Die()
    {
        // 게임 오버 처리
        SceneManager.LoadScene("Over");  // 게임 오버 씬으로 이동
        Debug.Log("게임 오버!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 적 총알과 충돌 시 처리
        if (other.CompareTag("Enemy") || other.CompareTag("EnemyBullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);  // 적 총알 파괴
        }
        
        // 보스와 충돌 시 처리
        if (other.CompareTag("Boss"))
        {
            TakeDamage(1);
            BossController boss = other.GetComponent<BossController>();
            if (boss != null)
            {
                boss.BossTakeDamage(1);  // 데미지 1 전달
            }
        }
    }

    // 총알 발사 함수
    void Shoot()
    {
        Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);  // 총알 발사
    }

    // 화면 내 특정 영역으로 플레이어 위치 제한
    private void ClampPlayerPosition()
    {
        // 플레이어의 현재 위치
        Vector3 playerPos = rb.position;

        // 원하는 영역의 좌표 값을 사용하여 제한 (예: xMin, xMax, yMin, yMax)
        float xMin = -6f; // x축 최소값
        float xMax = 6f;  // x축 최대값
        float yMin = -9f; // y축 최소값
        float yMax = 9f;  // y축 최대값

        // 플레이어의 위치를 지정된 영역 내로 제한
        playerPos.x = Mathf.Clamp(playerPos.x, xMin, xMax);
        playerPos.y = Mathf.Clamp(playerPos.y, yMin, yMax);

        // 위치 업데이트
        rb.position = playerPos;
    }
}

