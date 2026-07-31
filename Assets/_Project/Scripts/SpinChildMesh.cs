using UnityEngine;

public class SpinChildMesh : MonoBehaviour
{
    [SerializeField] private Vector3 spinAxis = Vector3.forward;
    [SerializeField] private float spinSpeed = 360f; 

    private void Update()
    {
        
        transform.Rotate(spinAxis * spinSpeed * Time.deltaTime, Space.Self);
    }
}