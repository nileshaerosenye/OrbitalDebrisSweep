using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public static class DebrisSelectionHelper
{
    public static void SelectNearest(
        Vector3 playerPosition)
    {
        var world =
            World.DefaultGameObjectInjectionWorld;

        var em =
            world.EntityManager;

        var query =
            em.CreateEntityQuery(
                typeof(DebrisInfo),
                typeof(LocalTransform));

        var entities =
            query.ToEntityArray(
                Allocator.Temp);

        float closestDistance =
            float.MaxValue;

        Entity closestEntity =
            Entity.Null;

        int closestId = -1;

        foreach (var entity in entities)
        {
            var transform =
                em.GetComponentData<LocalTransform>(
                    entity);

            var info =
                em.GetComponentData<DebrisInfo>(
                    entity);

            float distance =
                Vector3.Distance(
                    transform.Position,
                    playerPosition);

            if (distance < closestDistance)
            {
                closestDistance =
                    distance;

                closestEntity =
                    entity;

                closestId =
                    info.Id;
            }
        }

        entities.Dispose();

        DebrisTracker.SelectedEntity =
            closestEntity;

        DebrisTracker.SelectedId =
            closestId;

        DebrisTracker.SelectedDistance =
            closestDistance;

        Debug.Log(
            $"Selected Debris {closestId}");
    }
}