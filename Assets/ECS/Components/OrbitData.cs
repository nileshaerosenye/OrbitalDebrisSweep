using Unity.Entities;

public struct OrbitData : IComponentData
{
    public float Radius;
    public float Speed;
    public float Angle;
}