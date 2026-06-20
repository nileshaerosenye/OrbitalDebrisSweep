using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct OrbitSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (
            var (orbit, transform)
            in SystemAPI.Query<
                RefRW<OrbitData>,
                RefRW<LocalTransform>>()
            .WithNone<MagnetizedTag>())
        {
            orbit.ValueRW.Angle +=
                orbit.ValueRO.Speed * dt;

            float x =
                math.cos(orbit.ValueRO.Angle) *
                orbit.ValueRO.Radius;

            float z =
                math.sin(orbit.ValueRO.Angle) *
                orbit.ValueRO.Radius;

            transform.ValueRW.Position =
                new float3(x, 0, z);
        }
    }
}