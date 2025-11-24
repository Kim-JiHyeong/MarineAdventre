using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;        // 보스 프리팹
    public Vector3 spawnPosition = new Vector3(0f, 12f, 0f);  // 보스 소환 좌표
    public Vector3 targetPosition = new Vector3(0f, 6.6f, 0f);
    public float delayBossTime = 28f; // 대기 시간
    public float moveDuration = 5f;  // 내려오는 데 걸리는 시간

    void Start()
    {
        StartCoroutine(SpawnBossAfterDelay());
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    IEnumerator SpawnBossAfterDelay()
    {
        yield return new WaitForSeconds(delayBossTime);

        GameObject boss = Instantiate(bossPrefab, spawnPosition, Quaternion.identity);

        // 보스가 목표 위치까지 천천히 내려오게 하는 코루틴 실행
        yield return StartCoroutine(MoveBossDown(boss));
    }

    IEnumerator MoveBossDown(GameObject boss)
    {
        float elapsed = 0f;
        Vector3 startPos = boss.transform.position;

        while (elapsed < moveDuration)
        {
            boss.transform.position = Vector3.Lerp(startPos, targetPosition, elapsed / moveDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        boss.transform.position = targetPosition;
    }
}
