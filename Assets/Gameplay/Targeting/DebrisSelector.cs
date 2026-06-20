using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;
using UnityEngine;

public class DebrisSelector : MonoBehaviour
{

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            DebrisSelectionHelper.SelectNearest(
                transform.position,
                transform.forward);
        }
    }

}