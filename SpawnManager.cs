using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;

    [Header("자동 스폰 설정")]
    public float spawnDelay = 10f; // 게임 시작 후 10초 후 자동 1회 스폰

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(AutoSpawn());
    }

    IEnumerator AutoSpawn()
    {
        // Spawner 준비 대기
        yield return new WaitUntil(() => AR_Character_Spawner.Instance != null);
        yield return new WaitUntil(() => AR_Character_Spawner.Instance.IsReady);

        // 10초 딜레이 후 스폰
        yield return new WaitForSeconds(spawnDelay);

        TrySpawn();
    }

    void TrySpawn()
    {
        AR_Character_Spawner.Instance.SpawnRandom();
        Debug.Log("[SpawnManager] 스폰 요청 완료");
    }
}
