using System.Collections;
using UnityEngine;

public class EnemyGunSpawner : MonoBehaviour
{
    public GameObject enemy_GunPrefab;  // 적 프리팹
    public float spawnInterval = 3f;  // 기본 적 생성 간격 (3초)
    public float shortInterval = 0.5f;  // 빠른 적 생성 간격 (0.5초)

    // 5초, 2초 뒤에 적을 생성하는 함수
    private void Start()
    {
        // 적 생성 순서를 설정하는 코루틴 시작
        StartCoroutine(SpawnEnemies());
    }

    // 5초, 2초 간격으로 적을 생성하는 코루틴
    private IEnumerator SpawnEnemies()
    {
        // 1단계: 슈터형 적 생성 X
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기

        // 2단계: 3번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions( new Vector2(0, 11));
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기

        // 3단계: 1, 3번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(-4, 11), new Vector2(0, 11));
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기

        // 4단계: 3, 5번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(0, 11), new Vector2(4, 11));
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기

        // 5단계: 1, 3, 5번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(-4, 11), new Vector2(0, 11), new Vector2(4, 11));
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기

        // 6단계: 1, 3, 5번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(-4, 11), new Vector2(0, 11), new Vector2(4, 11));
        yield return new WaitForSeconds(shortInterval);  // 0.5초 대기

        // 7단계: 2, 4번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(-2, 11), new Vector2(2, 11));
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기

        // 8단계: 4, 5번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(2, 11), new Vector2(4, 11));
        yield return new WaitForSeconds(shortInterval);  // 0.5초 대기

        // 9단계: 2, 3번 자리에 슈터형 적 생성
        SpawnEnemiesAtPositions(new Vector2(-2, 11), new Vector2(0, 11));
        yield return new WaitForSeconds(spawnInterval);  // 3초 대기
    }

    // 지정된 위치에 적을 생성하는 함수
    private void SpawnEnemiesAtPositions(params Vector2[] spawnPositions)
    {
        foreach (Vector2 position in spawnPositions)
        {
            Instantiate(enemy_GunPrefab, position, Quaternion.identity);  // 적 생성
        }
    }
}