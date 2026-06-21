using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public static class DebrisSelectionHelper
{
    public static void SelectNearest(
            Vector3 playerPosition,
            Vector3 playerForward = default,
            Entity entityToIgnore = default)

    {

        bool useForwardFiltering = playerForward != Vector3.zero;


        var world =
            World.DefaultGameObjectInjectionWorld;

        if (world == null)
            return;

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

        int closestId =
            -1;

        //
        // PASS 1:
        // Find debris in front
        //
        foreach (var entity in entities)
        {
            if (entity == entityToIgnore)
                continue;

            if (!em.Exists(entity))
                continue;

            var transformData =
                em.GetComponentData<LocalTransform>(
                    entity);

            Vector3 directionToDebris =
                (
                    (Vector3)transformData.Position
                    - playerPosition
                ).normalized;

            float dot =
                Vector3.Dot(
                    playerForward,
                    directionToDebris);

            //
            // Ignore debris behind ship
            //
            if (useForwardFiltering)
            {
                if (dot < 0.3f)
                    continue;
            }

            float distance =
                Vector3.Distance(
                    playerPosition,
                    transformData.Position);

            if (distance < closestDistance)
            {
                closestDistance =
                    distance;

                closestEntity =
                    entity;

                closestId =
                    em.GetComponentData<DebrisInfo>(
                        entity).Id;
            }
        }

        //
        // PASS 2:
        // Fallback if nothing in front
        //
        if (closestEntity == Entity.Null)
        {
            foreach (var entity in entities)
            {
                if (entity == entityToIgnore)
                    continue;

                if (!em.Exists(entity))
                    continue;

                var transformData =
                    em.GetComponentData<LocalTransform>(
                        entity);

                float distance =
                    Vector3.Distance(
                        playerPosition,
                        transformData.Position);

                if (distance < closestDistance)
                {
                    closestDistance =
                        distance;

                    closestEntity =
                        entity;

                    closestId =
                        em.GetComponentData<DebrisInfo>(
                            entity).Id;
                }
            }
        }

        entities.Dispose();

        DebrisTracker.SelectedEntity =
            closestEntity;

        DebrisTracker.SelectedId =
            closestId;

        DebrisTracker.SelectedDistance =
            closestDistance;

        DebrisTracker.HasTarget =
            closestEntity != Entity.Null;


        if (closestEntity != Entity.Null)
        {
            Debug.Log(
                $"Auto-selected Debris {closestId}");
        }
        else
        {
            Debug.Log(
                "No debris remaining");
        }
    }
}