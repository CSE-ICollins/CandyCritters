using UnityEngine;

public class CritterHealth : MonoBehaviour
{
    [Header("Death Effects")]
    [SerializeField] private GameObject confettiExplosionPrefab;
    [SerializeField] private Transform effectSpawnPoint; 

    public void Die()
{
    Debug.Log("CRITTER DIED!");
    if (confettiExplosionPrefab != null)
    {
        Vector3 spawnPos = (effectSpawnPoint != null) ? effectSpawnPoint.position : transform.position;
        
        
        GameObject confettiInstance = Instantiate(confettiExplosionPrefab, spawnPos, Quaternion.identity);

        
        Animator anim = confettiInstance.GetComponent<Animator>();
        if (anim != null)
        {
            
            anim.Play(0, -1, 0f); 
        }

        
        Destroy(confettiInstance, 2.0f);
    }

    Destroy(gameObject);
}
}