using UnityEngine;

public class CollectionManager : MonoBehaviour
{
    public static CollectionManager Instance;

    public int CollectedCount;

    void Awake()
    {
        Instance = this;
    }

    public void Collect()
    {
        CollectedCount++;

        GameHUD.Instance.SetCollectedCount(
            CollectedCount);
    }
}