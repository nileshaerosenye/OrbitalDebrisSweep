using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct TargetMagnetSystem : ISystem
{
    public static float3 ShipPosition;

    public void OnUpdate(ref SystemState state)
    {
        var entity = DebrisTracker.SelectedEntity;

        if (entity == Entity.Null)
            return;

        if (!state.EntityManager.Exists(entity))
            return;

        var transform =
            state.EntityManager.GetComponentData<LocalTransform>(entity);

        float3 toShip =
            ShipPosition - transform.Position;

        float distance =
            math.length(toShip);

        if (distance < 0.001f)
            return;

        float3 dir =
            toShip / distance;

        // STRONG VACUUM FORCE
        float strength = math.clamp(80f / (distance * distance), 10f, 200f);

        transform.Position +=
            dir * strength * SystemAPI.Time.DeltaTime;

        state.EntityManager.SetComponentData(entity, transform);

        // Optional auto-collect
        if (distance < 1.5f)
        {
            state.EntityManager.DestroyEntity(entity);
            DebrisSelectionHelper.SelectNearest(ShipPosition);
            CollectionManager.Instance.Collect();
        }
    }
}