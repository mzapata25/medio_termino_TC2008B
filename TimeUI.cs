using UnityEngine;
using TMPro;

public class TimeUI : MonoBehaviour
{
    public TextMeshProUGUI timeText;

    private void OnEnable()
    {
        TimeManager.OnSecondChanged += UpdateTime;
    }

    private void OnDisable()
    {
        TimeManager.OnSecondChanged -= UpdateTime;
    }

    private void UpdateTime()
    {
        timeText.text = $"{TimeManager.Second:00}"; 
    }
}
