using Unity.Entities;
using UnityEngine;

public class SalvageLaser : MonoBehaviour
{
    public float damagePerShot = 25f;

    public float targetAcquireDelay = 0.5f;

    public float weaponLockDelay = 0.25f;

    private float nextTargetAcquireTime = -1f;

    private float weaponUnlockTime = 0f;

    private Entity pendingIgnoredEntity;

    void Update()
    {
        //
        // Delayed target acquisition
        //
        if (nextTargetAcquireTime > 0f &&
            Time.time >= nextTargetAcquireTime)
        {
            DebrisSelectionHelper.SelectNearest(
                transform.position,
                transform.forward,
                pendingIgnoredEntity);

            nextTargetAcquireTime = -1f;
        }

        //
        // Weapon temporarily disabled
        //
        if (Time.time < weaponUnlockTime)
            return;

        //
        // Fire weapon
        //
        if (!Input.GetKeyDown(
                KeyCode.Space))
            return;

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

        Entity target =
            DebrisTracker.SelectedEntity;

        if (!em.HasComponent<DebrisHealth>(
                target))
            return;

        DebrisHealth health =
            em.GetComponentData<DebrisHealth>(
                target);

        health.Value -=
            damagePerShot;

        em.SetComponentData(
            target,
            health);

        Debug.Log(
            "Hit Debris "
            + DebrisTracker.SelectedId
            + " Health = "
            + health.Value);

        //
        // Destroy debris
        //
        if (health.Value <= 0)
        {
            Entity destroyedTarget =
                target;

            em.DestroyEntity(
                destroyedTarget);

            CollectionManager.Instance
                .Collect();

            DebrisTracker.SelectedEntity =
                Entity.Null;

            DebrisTracker.SelectedId =
                -1;

            DebrisTracker.SelectedDistance =
                0f;

            pendingIgnoredEntity =
                destroyedTarget;

            nextTargetAcquireTime =
                Time.time +
                targetAcquireDelay;

            weaponUnlockTime =
                Time.time +
                targetAcquireDelay +
                weaponLockDelay;

            Debug.Log(
                "Debris Destroyed");
        }
    }
}