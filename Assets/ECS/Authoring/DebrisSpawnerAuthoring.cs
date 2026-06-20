using Unity.Entities;
using UnityEngine;

public class DebrisSpawnerAuthoring : MonoBehaviour
{
    public GameObject DebrisPrefab;
    public int Count = 1000;
}

public struct DebrisSpawner : IComponentData
{
    public Entity Prefab;
    public int Count;
}

public class DebrisSpawnerBaker : Baker<DebrisSpawnerAuthoring>
{
    public override void Bake(DebrisSpawnerAuthoring authoring)
    {
        AddComponent(new DebrisSpawner
        {
            Prefab = GetEntity(
                authoring.DebrisPrefab,
                TransformUsageFlags.Dynamic),

            Count = authoring.Count
        });
    }
}