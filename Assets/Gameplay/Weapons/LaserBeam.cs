using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    public Transform laserOrigin;

    private LineRenderer line;

    private float laserTimer;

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
    }

    void Update()
    {
        //
        // Hide beam after timer expires
        //
        if (line.enabled)
        {
            laserTimer -=
                Time.deltaTime;

            if (laserTimer <= 0f)
            {
                line.enabled = false;
            }
        }

        //
        // Fire visual only once
        //
        if (!Input.GetKeyDown(
                KeyCode.Space))
            return;

        FireLaserVisual();
    }

    void FireLaserVisual()
    {
        if (DebrisTracker.SelectedEntity ==
            Entity.Null)
            return;

        var world =
            World.DefaultGameObjectInjectionWorld;

        if (world == null)
            return;

        var em =
            world.EntityManager;

        if (!em.Exists(
                DebrisTracker.SelectedEntity))
            return;

        var debrisTransform =
            em.GetComponentData<
                LocalTransform>(
                DebrisTracker.SelectedEntity);

        Vector3 targetPosition =
            debrisTransform.Position;

        line.SetPosition(
            0,
            laserOrigin.position);

        line.SetPosition(
            1,
            targetPosition);

        line.enabled = true;

        laserTimer = 0.05f;
    }
}