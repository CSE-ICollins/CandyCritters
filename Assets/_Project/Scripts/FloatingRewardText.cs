using UnityEngine;
using TMPro;

public class FloatingRewardText : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private TMP_Text textMesh; 

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 1.0f; 

    [Header("Timing Settings")]
    [Tooltip("How long the text stays 100% solid before starting to fade")]
    [SerializeField] private float holdDuration = 1.0f; 

    [Tooltip("How long the fade-out takes after the hold duration ends")]
    [SerializeField] private float fadeDuration = 0.8f;

    private float timer = 0f;

    private void Awake()
    {
        
        if (textMesh == null)
        {
            textMesh = GetComponentInChildren<TMP_Text>();
        }
    }

    public void Setup(int amount)
    {
        if (textMesh != null)
        {
            textMesh.text = $"+{amount}";
        }
    }

    private void Update()
    {
        
        transform.position += Vector3.up * (moveSpeed * Time.deltaTime);

        
        timer += Time.deltaTime;

        
        if (textMesh != null && timer > holdDuration)
        {
            float fadeProgress = (timer - holdDuration) / fadeDuration;
            
            
            Color currentColor = textMesh.color;
            currentColor.a = Mathf.Lerp(1f, 0f, fadeProgress); 
            
            textMesh.color = currentColor;
        }

        
        if (timer >= (holdDuration + fadeDuration))
        {
            Destroy(gameObject);
        }
    }
}