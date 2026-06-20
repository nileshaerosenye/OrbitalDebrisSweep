using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class LockOnCamera : MonoBehaviour
{
    [Header("References")]
    public Transform ship;

    [Header("Camera")]
    public float followDistance = 12f;

    public float height = 3f;

    [Header("Smoothing")]
    public float positionSmoothTime = 0.25f;

    public float targetSmoothSpeed = 3f;

    private Vector3 cameraVelocity;

    private Vector3 smoothedTargetPosition;

    private bool initialized;

    void LateUpdate()
    {
        if (ship == null)
            return;

        //
        // No target selected
        //
        if (DebrisTracker.SelectedEntity ==
            Entity.Null)
        {
            Vector3 freePosition =
                ship.position
                - ship.forward * followDistance
                + Vector3.up * height;

            transform.position =
                Vector3.SmoothDamp(
                    transform.position,
                    freePosition,
                    ref cameraVelocity,
                    positionSmoothTime);

            transform.LookAt(
                ship.position +
                ship.forward * 20f);

            initialized = false;

            return;
        }

        var world =
            World.DefaultGameObjectInjectionWorld;

        var em =
            world.EntityManager;

        if (!em.Exists(
            DebrisTracker.SelectedEntity))
        {
            return;
        }

        //
        // Actual target position
        //
        var debrisTransform =
            em.GetComponentData<LocalTransform>(
                DebrisTracker.SelectedEntity);

        Vector3 targetPosition =
            debrisTransform.Position;

        //
        // First frame after target selection
        //
        if (!initialized)
        {
            smoothedTargetPosition =
                targetPosition;

            initialized = true;
        }

        //
        // Smoothly track target
        //
        smoothedTargetPosition =
            Vector3.Lerp(
                smoothedTargetPosition,
                targetPosition,
                targetSmoothSpeed *
                Time.deltaTime);

        //
        // Direction from ship to target
        //
        Vector3 shipToTarget =
            (smoothedTargetPosition -
             ship.position).normalized;

        //
        // Camera position
        //
        Vector3 desiredPosition =
            smoothedTargetPosition
            - shipToTarget * followDistance
            + Vector3.up * height;

        transform.position =
            Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref cameraVelocity,
                positionSmoothTime);

        //
        // Keep target centered
        //
        transform.LookAt(
            smoothedTargetPosition);
    }
}