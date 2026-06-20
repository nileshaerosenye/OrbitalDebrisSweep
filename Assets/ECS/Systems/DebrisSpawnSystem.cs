using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct DebrisSpawnSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var ecb =
            new EntityCommandBuffer(
                Unity.Collections.Allocator.Temp);

        foreach (var spawner in
                 SystemAPI.Query<RefRO<DebrisSpawner>>())
        {
            for (int i = 0; i < spawner.ValueRO.Count; i++)
            {
                Entity debris =
                    ecb.Instantiate(
                        spawner.ValueRO.Prefab);

                float radius =
                    UnityEngine.Random.Range(
                        8f,
                        20f);

                float speed =
                    UnityEngine.Random.Range(
                        0.2f,
                        1.5f);

                float angle =
                    UnityEngine.Random.Range(
                        0,
                        6.28f);

                ecb.SetComponent(
                    debris,
                    LocalTransform.FromPosition(
                        float3.zero));

                ecb.SetComponent(
                    debris,
                    new OrbitData
                    {
                        Radius = radius,
                        Speed = speed,
                        Angle = angle
                    });

                ecb.AddComponent(
                    debris,
                    new DebrisInfo
                    {
                        Id = i
                    });

                ecb.AddComponent(
                    debris,
                    new DebrisHealth
                    {
                        Value = 100f
                    });


            }

            ecb.DestroyEntity(
                SystemAPI.GetSingletonEntity<DebrisSpawner>());
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}