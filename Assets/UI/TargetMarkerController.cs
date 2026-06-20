using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class TargetMarkerController : MonoBehaviour
{
    Renderer markerRenderer;

    void Start()
    {
        markerRenderer =
            GetComponent<Renderer>();
        markerRenderer.enabled = false;
    }

    void Update()
    {

        //Debug.Log("Marker Update");

        if (DebrisTracker.SelectedEntity ==
            Entity.Null)
        {
            markerRenderer.enabled = false;
            return;
        }

        var world =
            World.DefaultGameObjectInjectionWorld;

        var em =
            world.EntityManager;

        if (!em.Exists(
            DebrisTracker.SelectedEntity))
        {
            markerRenderer.enabled = false;
            return;
        }

        var transformData =
            em.GetComponentData<LocalTransform>(
                DebrisTracker.SelectedEntity);

        markerRenderer.enabled = true;

        transform.position =
            (Vector3)transformData.Position +
            Vector3.up * 2f;
    }
}