using UnityEngine;
using System.Collections;

public class GPS_Manager : MonoBehaviour
{
    public static GPS_Manager Instance;

    [Header("출현 지역 중심")]
    [Tooltip("기본값은 에디터용, 실제로는 useDynamicCenter가 켜져 있으면 앱 시작 위치로 덮어씌워짐")]
    public float targetLat = 37.7551f;
    public float targetLon = 128.8962f;
    public float radiusMeters = 150f;   // 출현 가능 반경

    [Header("이동 거리 (누적, m)")]
    public float movedDistance = 0f;

    // 내부 상태
    float lastLat;
    float lastLon;
    bool firstUpdate = true;
    bool warned = false;   // 반경 벗어날 때 팝업 1회용

    [Header("테스트 옵션")]
    [Tooltip("ON이면 앱 켰을 때 GPS 최초 위치를 출현 중심으로 사용")]
    public bool useDynamicCenter = true;
    bool centerInitialized = false;

    void Awake()
    {
        Instance = this;
    }

    IEnumerator Start()
    {
        // GPS 꺼져 있으면 바로 종료 (네이티브 권한 요청은 다른 스크립트에서 처리한다고 가정)
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("[GPS] GPS 꺼져 있음.");
            yield break;
        }

        // desiredAccuracyInMeters = 1m, updateDistanceInMeters = 1m
        Input.location.Start(1f, 1f);
        int maxWait = 20;

        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogError("[GPS] GPS 실행 불가");
            yield break;
        }

        Debug.Log("[GPS] GPS 시작됨");
    }

    void Update()
    {
        // GPS 꺼져 있으면 처리 안 함
        if (!Input.location.isEnabledByUser) return;
        if (Input.location.status != LocationServiceStatus.Running) return;

        var data = Input.location.lastData;
        float lat = data.latitude;
        float lon = data.longitude;

        // 지도 UI 연동 (있으면)
        Map_UI.Instance?.UpdatePlayerPosition(lat, lon);

        // 최초 1회 위치 저장 + 동적 중심 설정
        if (firstUpdate)
        {
            lastLat = lat;
            lastLon = lon;

            if (useDynamicCenter && !centerInitialized)
            {
                targetLat = lat;
                targetLon = lon;
                centerInitialized = true;
                Debug.Log($"[GPS] 동적 중심 설정: {targetLat}, {targetLon}");
            }

            firstUpdate = false;
            return;
        }

        // 현재 프레임 이동 거리 계산
        float dist = GetDistance(lastLat, lastLon, lat, lon);
        float accuracy = data.horizontalAccuracy;   // m 단위 (작을수록 좋음)

        // 정확도가 너무 안 좋으면(예: 50m 이상) 이동거리 계산 스킵
        if (accuracy <= 50f)
        {
            // 너무 작은 흔들림/말도 안 되는 튐은 노이즈로 처리
            if (dist > 0.5f && dist < 30f)
            {
                movedDistance += dist;
                GPS_Debug_UI.Instance?.UpdateDistance(movedDistance);
            }
        }

        lastLat = lat;
        lastLon = lon;

        // 출현 반경 체크 (현재 위치 vs 출현 중심)
        float distanceToTarget = GetDistance(lat, lon, targetLat, targetLon);
        bool inside = distanceToTarget <= radiusMeters;

        // 반경 벗어났을 때 1회만 팝업 (원하면 그냥 주석 처리해도 됨)
        if (!inside && warned == false)
        {
            warned = true;
            Popup_UI.Instance?.Show("⚠ 출현 지역을 벗어났습니다!");
        }

        // 다시 들어오면 상태 초기화
        if (inside)
            warned = false;
    }

    // Haversine 거리 계산 (m 단위)
    public float GetDistance(float lat1, float lon1, float lat2, float lon2)
    {
        float R = 6371000f; // 지구 반지름 (m)
        float dLat = Mathf.Deg2Rad * (lat2 - lat1);
        float dLon = Mathf.Deg2Rad * (lon2 - lon1);

        float a =
            Mathf.Sin(dLat / 2) * Mathf.Sin(dLat / 2) +
            Mathf.Cos(Mathf.Deg2Rad * lat1) *
            Mathf.Cos(Mathf.Deg2Rad * lat2) *
            Mathf.Sin(dLon / 2) * Mathf.Sin(dLon / 2);

        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));

        return R * c;
    }
}
