using Unity.Entities;
using UnityEngine;

public class DebrisAuthoring : MonoBehaviour
{
    public float Radius = 10f;
    public float Speed = 1f;
}

public class DebrisAuthoringBaker : Baker<DebrisAuthoring>
{
    public override void Bake(DebrisAuthoring authoring)
    {
        AddComponent(new OrbitData
        {
            Radius = authoring.Radius,
            Speed = authoring.Speed,
            Angle = 0
        });
    }
}