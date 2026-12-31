using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;    // 파란색 Coin 프리팹을 넣을 칸
    public Transform player;         // 플레이어 위치
    public float spawnInterval = 3f; // 3초마다 코인 1개 생성
    public float spawnRange = 6f;    // 플레이어 주변 얼마만큼의 범위 안에 생성할지

    private float timer = 0f;

    void Update()
    {
        if (player == null || coinPrefab == null) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        // 플레이어 주변 랜덤한 위치 계산! (원 안쪽 아무 곳이나)
        Vector2 randomPos = (Vector2)player.position + Random.insideUnitCircle * spawnRange;
        Instantiate(coinPrefab, randomPos, Quaternion.identity);
    }
}