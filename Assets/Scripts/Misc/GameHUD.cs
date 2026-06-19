using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance;

    public TextMeshProUGUI collectedText;
    public TextMeshProUGUI targetText;

    int collectedCount;

    void Awake()
    {
        Instance = this;
    }

    public void AddCollection()
    {
        collectedCount++;

        collectedText.text =
            "Collected: " + collectedCount;
    }

    void Update()
    {
        targetText.text =
            $"Target: {DebrisTracker.SelectedId}\n" +
            $"Distance: {DebrisTracker.SelectedDistance:F1}";
    }

    public void SetCollectedCount(int count)
    {
        collectedText.text =
            $"Collected: {count}";
    }


}