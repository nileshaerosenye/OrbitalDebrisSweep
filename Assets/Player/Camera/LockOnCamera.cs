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

    [Header("Position Smoothing")]
    public float positionSmoothTime = 0.25f;

    [Header("Target Smoothing")]
    public float targetSmoothTime = 0.5f;

    [Header("Rotation")]
    public float rotationSpeed = 2f;

    private Vector3 cameraVelocity;

    private Vector3 smoothedTargetPosition;
    private Vector3 targetVelocity;

    private bool hasTargetPosition;

    void LateUpdate()
    {

        DebrisTracker.TargetLocked = false;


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

            Quaternion desiredRotation =
                Quaternion.LookRotation(
                    ship.position +
                    ship.forward * 20f -
                    transform.position);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    desiredRotation,
                    rotationSpeed *
                    Time.deltaTime);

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
            return;
        }

        //
        // Current target position
        //
        var debrisTransform =
            em.GetComponentData<LocalTransform>(
                DebrisTracker.SelectedEntity);

        Vector3 targetPosition =
            debrisTransform.Position;

        //
        // Initialize once
        //
        if (!hasTargetPosition)
        {
            smoothedTargetPosition =
                targetPosition;

            hasTargetPosition =
                true;
        }

        //
        // Smooth target transitions
        //
        smoothedTargetPosition =
            Vector3.SmoothDamp(
                smoothedTargetPosition,
                targetPosition,
                ref targetVelocity,
                targetSmoothTime);

        //
        // Camera position
        //
        Vector3 shipToTarget =
            (
                smoothedTargetPosition
                - ship.position
            ).normalized;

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
        // Smooth camera rotation
        //
        Quaternion desiredRotation2 =
            Quaternion.LookRotation(
                smoothedTargetPosition
                - transform.position);

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                desiredRotation2,
                rotationSpeed *
                Time.deltaTime);

        Vector3 cameraForward = transform.forward;

        Vector3 directionToTarget =
            (
                smoothedTargetPosition
                - transform.position
            ).normalized;

        float alignment =
            Vector3.Dot(
                cameraForward,
                directionToTarget);

        DebrisTracker.TargetLocked =
            alignment > 0.995f;


    }
}