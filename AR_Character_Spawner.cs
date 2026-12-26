using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using System.Collections.Generic;

public class AR_Character_Spawner : MonoBehaviour
{
    public static AR_Character_Spawner Instance;

    [Header("Addressables Label")]
    public string groupLabel = "Character";

    [Header("스폰 설정")]
    public bool editorTestMode = true;    // 에디터에서는 프리팹의 원래 위치 사용
    public Camera arCamera;

    private List<string> allAddresses = new();
    public bool IsReady { get; private set; } = false;

    private int characterLayerIndex;

    void Awake()
    {
        Instance = this;

        // Character 레이어 찾기
        characterLayerIndex = LayerMask.NameToLayer("Character");
        if (characterLayerIndex < 0)
            Debug.LogError("[Spawner] 'Character' 레이어가 존재하지 않습니다. Project Settings > Tags and Layers 에서 추가하세요.");
    }

    void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        LoadAllCharacterAddresses();
    }

    void LoadAllCharacterAddresses()
    {
        Addressables.LoadResourceLocationsAsync(groupLabel).Completed += OnAddressesLoaded;
    }

    void OnAddressesLoaded(AsyncOperationHandle<IList<IResourceLocation>> handle)
    {
        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("[Spawner] Addressable Location 로딩 실패");
            return;
        }

        foreach (var loc in handle.Result)
            allAddresses.Add(loc.PrimaryKey);

        IsReady = true;
        Debug.Log($"[Spawner] {allAddresses.Count}개 캐릭터 주소 로드 완료");
    }

    // 외부에서 스폰 요청 시 호출
    public void SpawnRandom()
    {
        if (!IsReady)
        {
            Debug.LogWarning("[Spawner] Addressables 로딩 미완료");
            return;
        }

        if (allAddresses.Count == 0)
        {
            Debug.LogWarning("[Spawner] 캐릭터 주소 없음");
            return;
        }

        string addr = allAddresses[Random.Range(0, allAddresses.Count)];
        SpawnCharacter(addr);
    }

    // 실제 생성 처리
    void SpawnCharacter(string address)
    {
        Addressables.LoadAssetAsync<GameObject>(address).Completed += handle =>
        {
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[Spawner] 프리팹 로드 실패 : {address}");
                return;
            }

            GameObject prefab = handle.Result;

            Vector3 pos;
            Quaternion rot;

            // ● 에디터 → 프리팹 Z=100 그대로 시각화 테스트
            if (Application.isEditor && editorTestMode)
            {
                pos = prefab.transform.position;
                rot = prefab.transform.rotation;
            }
            else
            {
                // ● 실제 빌드 → AR 카메라 앞 2m
                if (arCamera == null) arCamera = Camera.main;
                pos = arCamera.transform.position + arCamera.transform.forward * 2f;
                rot = Quaternion.LookRotation(-arCamera.transform.forward);
            }

            GameObject clone = Instantiate(prefab, pos, rot);

            // ● 생성된 캐릭터 전체를 Character 레이어로 설정 (자식 포함)
            SetLayerRecursively(clone, characterLayerIndex);

            Debug.Log($"[Spawner] 스폰 완료 : {clone.name} / 레이어:{characterLayerIndex} / pos:{pos}");
        };
    }

    // 자식 포함 모든 레이어 설정 함수
    void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }
}
