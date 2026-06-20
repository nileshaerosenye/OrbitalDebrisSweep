using UnityEngine;

public class ShipTracker : MonoBehaviour
{
    void Update()
    {
        TargetMagnetSystem.ShipPosition =
            transform.position;
    }
}