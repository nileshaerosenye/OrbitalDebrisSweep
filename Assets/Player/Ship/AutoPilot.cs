using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

public class AutoPilot : MonoBehaviour
{
    public bool AutoFollow;

    public float followDistance = 3f;

    public float moveSmoothness = 3f;

    public float rotationSpeed = 5f;

    private ShipController shipController;

    void Start()
    {
        shipController =
            GetComponent<ShipController>();
    }


    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F))
        //{

        //    if (shipController != null)
        //    {
        //        shipController.IsAutoPilotActive =
        //            AutoFollow;
        //    }

        //    AutoFollow = !AutoFollow;

        //    Debug.Log(
        //        "Auto Follow: " +
        //        AutoFollow);
        //}

        AutoFollow = true;
        if (!AutoFollow)
            return;

        if (DebrisTracker.SelectedEntity ==
            Entity.Null)
            return;

        var world =
            World.DefaultGameObjectInjectionWorld;

        var em =
            world.EntityManager;

        if (!em.Exists(
            DebrisTracker.SelectedEntity))
            return;

        Entity debris =
            DebrisTracker.SelectedEntity;

        var debrisTransform =
            em.GetComponentData<LocalTransform>(
                debris);

        var orbit =
            em.GetComponentData<OrbitData>(
                debris);

        float angle =
            orbit.Angle;

        float radius =
            orbit.Radius;

        //
        // Tangent direction of orbit
        //
        float3 tangent =
            math.normalize(
                new float3(
                    -math.sin(angle),
                    0,
                    math.cos(angle)));

        //
        // Desired position behind debris
        //
        float3 desiredPosition =
            debrisTransform.Position
            - tangent * followDistance;

        //
        // Smooth movement
        //
        transform.position =
            Vector3.Lerp(
                transform.position,
                desiredPosition,
                moveSmoothness *
                Time.deltaTime);

        //
        // Always look at target
        //
        Vector3 lookDirection =
            debrisTransform.Position
            - (float3)transform.position;

        if (lookDirection.sqrMagnitude >
            0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(
                    lookDirection);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed *
                    Time.deltaTime);
        }
    }
}