using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory_Manager : MonoBehaviour
{
    public static Inventory_Manager Instance;

    [Header("UI References")]
    public GameObject inventoryPanel;
    public ScrollRect scrollRect;
    public RectTransform viewport;
    public RectTransform content;
    public Scrollbar verticalScrollbar;
    public Button closeButton;
    public Button characterTab;
    public Button itemTab;
    public GameObject slotPrefab;
    public TMP_Text titleText;

    [Header("Data")]
    public List<Sprite> characterIcons = new();
    public List<string> characterNames = new();

    public List<Sprite> itemIcons = new();

    bool showingCharacter = true;

    void Awake() => Instance = this;

    void Start()
    {
        // 시작할 때는 닫힌 상태
        if (inventoryPanel) inventoryPanel.SetActive(false);

        showingCharacter = true;
        RefreshInventory(true);

        // 버튼 이벤트 연결
        if (closeButton)    closeButton.onClick.AddListener(CloseInventory);
        if (characterTab)   characterTab.onClick.AddListener(() => OnClickCharacterTab());
        if (itemTab)        itemTab.onClick.AddListener(() => OnClickItemTab());
    }

    // 📌 외부에서 호출할 "보관함 열기" 함수
    public void OpenInventory()
    {
        if (!inventoryPanel) return;

        inventoryPanel.SetActive(true);
        RefreshInventory(showingCharacter); // 현재 탭 기준으로 새로고침
    }

    // 📌 닫기 버튼용
    public void CloseInventory()
    {
        if (!inventoryPanel) return;
        inventoryPanel.SetActive(false);
    }

    // 📌 캐릭터 탭 버튼
    public void OnClickCharacterTab()
    {
        showingCharacter = true;
        RefreshInventory(true);
        if (titleText) titleText.text = "캐릭터 보관함";
    }

    // 📌 아이템 탭 버튼
    public void OnClickItemTab()
    {
        showingCharacter = false;
        RefreshInventory(false);
        if (titleText) titleText.text = "아이템 보관함";
    }

    public void RefreshInventory(bool isCharacter)
    {
        showingCharacter = isCharacter;

        if (!content) return;

        foreach (Transform t in content)
            Destroy(t.gameObject);

        StartCoroutine(CreateSlots(isCharacter));
    }

    IEnumerator CreateSlots(bool isCharacter)
    {
        yield return null;

        if (!content || !slotPrefab) yield break;

        if (isCharacter)
        {
            for (int i = 0; i < characterIcons.Count; i++)
            {
                GameObject slot = Instantiate(slotPrefab, content);

                Image img = slot.GetComponentInChildren<Image>();
                TMP_Text txt = slot.GetComponentInChildren<TMP_Text>();

                if (img) img.sprite = characterIcons[i];

                // 혹시 이름 리스트가 더 짧을 수도 있으니 방어 코드
                if (txt)
                {
                    if (i < characterNames.Count) txt.text = characterNames[i];
                    else                          txt.text = "???";
                }
            }
        }
        else
        {
            foreach (var icon in itemIcons)
            {
                GameObject slot = Instantiate(slotPrefab, content);
                Image img = slot.GetComponentInChildren<Image>();
                if (img) img.sprite = icon;
            }
        }
    }

    public void AddCharacter(string name, Sprite icon)
    {
        characterIcons.Add(icon);
        characterNames.Add(name);

        if (showingCharacter)
            RefreshInventory(true);
    }
}
