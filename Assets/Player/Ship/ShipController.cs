using UnityEngine;

public class ShipController : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float rotateSpeed = 80f;
    public bool IsAutoPilotActive;

    void Update()
    {

        if (IsAutoPilotActive)
            return;


        float forward = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");

        transform.Rotate(
            0,
            turn * rotateSpeed * Time.deltaTime,
            0);

        transform.position +=
            transform.forward *
            forward *
            moveSpeed *
            Time.deltaTime;
    }
}