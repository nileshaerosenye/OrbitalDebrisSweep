using Unity.Entities;
using UnityEngine;

public class SalvageLaser : MonoBehaviour
{
    public float damagePerSecond = 50f;

    void Update()
    {
        if (!Input.GetKey(KeyCode.Space))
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

        Entity target =
            DebrisTracker.SelectedEntity;

        if (!em.HasComponent<DebrisHealth>(
            target))
            return;

        DebrisHealth health =
            em.GetComponentData<DebrisHealth>(
                target);

        health.Value -= damagePerSecond * Time.deltaTime;


        // Set debris health and destroy if health <= 0
        em.SetComponentData(
            target,
            health);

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

            DebrisSelectionHelper.SelectNearest(
                    transform.position,
                    transform.forward,
                    destroyedTarget);

            //Debug.Log(
            //    "Debris Destroyed");
        }



        Debug.Log(
            "Hit Debris "
            + DebrisTracker.SelectedId +
            " Health = " +
            health.Value);
    }
}