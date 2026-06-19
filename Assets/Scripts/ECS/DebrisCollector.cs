using Unity.Entities;
using UnityEngine;

public class DebrisCollector : MonoBehaviour
{
    public float collectDistance = 5f;

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E))
            return;

        if (DebrisTracker.SelectedEntity ==
            Entity.Null)
            return;

        if (DebrisTracker.SelectedDistance >
            collectDistance)
            return;

        var world =
            World.DefaultGameObjectInjectionWorld;

        world.EntityManager.DestroyEntity(
            DebrisTracker.SelectedEntity);

        CollectionManager.Instance.Collect();

        DebrisSelectionHelper.SelectNearest(
            transform.position);

        Debug.Log("Debris collected");
    }
}