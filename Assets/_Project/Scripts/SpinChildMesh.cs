using UnityEngine;

public class SpinChildMesh : MonoBehaviour
{
    [SerializeField] private Vector3 spinAxis = Vector3.forward; // Roll forward like a bowling ball
    [SerializeField] private float spinSpeed = 360f; // Degrees per second

    private void Update()
    {
        // Rotating the child transform directly bypasses Rigidbody physics locks
        transform.Rotate(spinAxis * spinSpeed * Time.deltaTime, Space.Self);
    }
}