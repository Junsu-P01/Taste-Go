using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class AR_TouchHandler : MonoBehaviour
{
    [Header("카메라 설정")]
    public Camera arCamera;              // 비워두면 Camera.main 자동 사용

    [Header("Raycast 설정")]
    public float maxDistance = 200f;     // 캐릭터까지 충분히 도달하게
    public bool showDebugRay = true;

    private List<GraphicRaycaster> uiRaycasters = new();

    void Awake()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        uiRaycasters.AddRange(FindObjectsOfType<GraphicRaycaster>(true));

        Debug.Log($"[AR_TOUCH] ▶ Camera: {(arCamera ? arCamera.name : "None")}");
    }

    void Update()
    {
        // 💻 에디터용 마우스 입력
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            TryHandle(Mouse.current.position.ReadValue());

        // 📱 모바일 터치 입력
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            TryHandle(Touchscreen.current.primaryTouch.position.ReadValue());
    }

    void TryHandle(Vector2 screenPos)
    {
        // UI 위 터치면 무시
        if (IsPointerOverUI(screenPos))
        {
            Debug.Log("[AR_TOUCH] ▶ UI가 가려서 3D 터치 무시");
            return;
        }

        if (!arCamera) return;

        Ray ray = arCamera.ScreenPointToRay(screenPos);

        if (showDebugRay)
        {
            Debug.DrawRay(ray.origin, ray.direction * 10f, Color.red, 0.5f);
            Debug.Log($"[AR_TOUCH] ▶ Ray Origin: {ray.origin}, Dir: {ray.direction}");
        }

        // 🔥 레이어 마스크 없이 전부 다 맞춰봄
        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            maxDistance,
            ~0,                        // 모든 레이어 허용
            QueryTriggerInteraction.Collide
        );

        if (hits.Length == 0)
        {
            Debug.Log("[AR_TOUCH] ▶ MISS (아예 아무 Collider도 안 맞음)");
            return;
        }

        // 거리 순으로 정렬 (가장 가까운 것부터)
        hits = hits.OrderBy(h => h.distance).ToArray();

        // 🔍 가장 가까운 AR_Interactable 찾기
        AR_Interactable target = null;
        RaycastHit targetHit = default;

        foreach (var hit in hits)
        {
            Debug.Log($"[AR_TOUCH] ▶ RAW HIT: {hit.transform.name}, layer={hit.transform.gameObject.layer}, dist={hit.distance:F2}");

            // 1️⃣ 상위에서 찾기
            var interact = hit.transform.GetComponentInParent<AR_Interactable>();

            // 2️⃣ 그래도 없으면 루트에서 한 번 더
            if (interact == null)
                interact = hit.transform.root.GetComponent<AR_Interactable>();

            if (interact != null)
            {
                target = interact;
                targetHit = hit;
                break;
            }
        }

        if (target != null)
        {
            Debug.Log($"[AR_TOUCH] ▶ HIT 확정: {targetHit.transform.name} → {target.name}");
            target.Collect();
        }
        else
        {
            Debug.LogWarning("[AR_TOUCH] ▶ Collider는 맞았지만 AR_Interactable이 붙은 오브젝트를 찾지 못함");
        }
    }

    bool IsPointerOverUI(Vector2 screenPos)
    {
        if (EventSystem.current == null) return false;

        var eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPos
        };

        var results = new List<RaycastResult>();

        foreach (var gr in uiRaycasters)
        {
            if (!gr || !gr.isActiveAndEnabled) continue;

            results.Clear();
            gr.Raycast(eventData, results);

            if (results.Count > 0)
            {
                var top = results[0];
                Debug.Log($"[AR_TOUCH] ▶ UI Block: {top.gameObject.name} (Canvas:{gr.gameObject.name})");
                return true;
            }
        }

        return false;
    }
}
