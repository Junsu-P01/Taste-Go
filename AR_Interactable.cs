using UnityEngine;
using UnityEngine.UI;

public enum CharacterID
{
    Noodle,   // 면
    Sauce,    // 장
    Perilla,  // 깻잎
    Squid     // 오징어
}

[RequireComponent(typeof(Collider))]
public class AR_Interactable : MonoBehaviour
{
    [Header("캐릭터 정보")]
    public CharacterID characterID;    
    public string characterName = "기본 캐릭터";
    public Sprite characterIcon;

    [Header("포획 팝업 프리팹")]
    public GameObject capturePopupPrefab;

    private bool isCollected = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
            TryCatch();
    }

    void TryCatch()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, 8f))
        {
            if (hit.collider.gameObject == this.gameObject)
                Collect();
        }
    }

    public void Collect()
    {
        if (isCollected) return;
        isCollected = true;

        Debug.Log($"[AR_INTERACT] ▶ 포획됨: {characterName}");

        // 인벤토리 등록
        Inventory_Manager.Instance?.AddCharacter(characterName, characterIcon);

        // PlayerPrefs 플래그 저장 (교환권 조건)
        switch (characterID)
        {
            case CharacterID.Noodle: PlayerPrefs.SetInt("NOODLE_COLLECTED", 1); break;
            case CharacterID.Sauce: PlayerPrefs.SetInt("SAUCE_COLLECTED", 1); break;
            case CharacterID.Perilla: PlayerPrefs.SetInt("PERILLA_COLLECTED", 1); break;
            case CharacterID.Squid: PlayerPrefs.SetInt("SQUID_COLLECTED", 1); break;
        }
        PlayerPrefs.Save();

        // 팝업
        ShowCapturePopup();

        // 캐릭터 삭제
        Destroy(gameObject);
    }

    void ShowCapturePopup()
    {
        if (!capturePopupPrefab) return;

        Canvas canvas = FindObjectOfType<Canvas>();
        if (!canvas) return;

        GameObject popup = Instantiate(capturePopupPrefab, canvas.transform);

        string msg = $"{characterName} 포획 성공!";
        var tmp = popup.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (tmp) tmp.text = msg;

        Destroy(popup, 1.5f);
    }
}
