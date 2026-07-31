using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 5f;

    [Header("Visual Effects")]
    [SerializeField] private float spinSpeed = 360f;
    [SerializeField] private Vector3 spinAxis = Vector3.forward;

    [Header("Damage Settings")]
    [SerializeField] private float damage = 25f;

    private void Start()
    {
    
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        
        transform.position += transform.forward * speed * Time.deltaTime;

        
        transform.Rotate(spinAxis * spinSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy") || other.CompareTag("Enemy"))
        {
            Debug.Log($"[Projectile] Hit target: {other.name}");

            CrocodileAI croc = other.GetComponentInParent<CrocodileAI>();
            if (croc != null)
            {
                croc.TakeDamage(damage);
            }

            
            Destroy(gameObject);
        }
    }
}