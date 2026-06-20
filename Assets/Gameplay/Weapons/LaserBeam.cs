using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    public Transform laserOrigin;

    private LineRenderer line;

    void Start()
    {
        line =
            gameObject.AddComponent<
                LineRenderer>();

        line.positionCount = 2;

        line.enabled = false;

        line.startWidth = 0.15f;
        line.endWidth = 0.05f;

        line.useWorldSpace = true;

        line.material = new Material( Shader.Find("Sprites/Default"));
    }

    void Update()
    {
        if (DebrisTracker.SelectedEntity ==
            Entity.Null)
        {
            line.enabled = false;
            return;
        }

        if (!Input.GetKey(KeyCode.Space))
        {
            line.enabled = false;
            return;
        }

        var world =
            World.DefaultGameObjectInjectionWorld;

        if (world == null)
            return;

        var em =
            world.EntityManager;

        if (!em.Exists(
            DebrisTracker.SelectedEntity))
        {
            line.enabled = false;
            return;
        }

        var debrisTransform =
            em.GetComponentData<LocalTransform>(
                DebrisTracker.SelectedEntity);

        Vector3 targetPosition =
            debrisTransform.Position;

        line.enabled = true;

        line.SetPosition(
            0,
            laserOrigin.position);

        line.SetPosition(
            1,
            targetPosition);
    }
}