using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;   // 아까 만든 Enemy 프리팹 틀을 넣을 칸
    public Transform player;         // 플레이어 위치 (주변에서 스폰하려고!)
    public float spawnInterval = 2f; // 몇 초마다 적을 생성할지 (2초마다 1마리)
    public float spawnRadius = 8f;   // 플레이어로부터 얼마나 떨어진 곳에서 나올지

    private float timer = 0f;

    void Update()
    {
        if (player == null || enemyPrefab == null) return;

        timer += Time.deltaTime; // 시간 누적!

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f; // 타이머 초기화
        }
    }

    void SpawnEnemy()
    {
        // 플레이어를 중심으로 반지름 spawnRadius 원 테두리 위의 랜덤한 좌표 계산!
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector2 spawnPosition = (Vector2)player.position + randomDirection * spawnRadius;

        // 프리팹 틀로 적을 생성!
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}