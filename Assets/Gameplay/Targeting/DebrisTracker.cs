using Unity.Entities;

public static class DebrisTracker
{
    public static Entity SelectedEntity;

    public static int SelectedId = -1;

    public static float SelectedDistance;

    public static bool HasTarget;

    public static bool TargetLocked = false;

}