using UnityEngine;

public class DroneMove : MonoBehaviour
{
    public Transform Pivot;
    public float OrbintSpeed = 30.0f;

    private void Update()
    {
        transform.RotateAround(Pivot.position, Vector3.up, OrbintSpeed * Time.deltaTime);
    }
}
