using UnityEngine;
using TMPro;

public class GPS_Debug_UI : MonoBehaviour
{
    public static GPS_Debug_UI Instance;

    public TMP_Text distanceText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateDistance(float dist)
    {
        if (distanceText != null)
            distanceText.text = $"이동거리: {dist:F1} m";
    }
}
