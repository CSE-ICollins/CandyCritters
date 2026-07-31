using UnityEngine;

public class GummyColorRandomizer : MonoBehaviour
{
    [Header("Mesh Reference")]
    [SerializeField] private Renderer dragonRenderer;

    [Header("Gummy Saturation & Brightness")]
    [Range(0f, 1f)] [SerializeField] private float minSaturation = 0.7f;
    [Range(0f, 1f)] [SerializeField] private float maxSaturation = 1.0f;
    [Range(0f, 1f)] [SerializeField] private float minValue = 0.8f;
    [Range(0f, 1f)] [SerializeField] private float maxValue = 1.0f;

    private void Awake()
    {
        ApplyRandomGummyColor();
    }

    public void ApplyRandomGummyColor()
    {
        if (dragonRenderer == null)
        {
            dragonRenderer = GetComponentInChildren<Renderer>();
        }

        if (dragonRenderer == null) return;

        
        Color randomGummyColor = Random.ColorHSV(
            0f, 1f,                  
            minSaturation, maxSaturation, 
            minValue, maxValue       
        );

        
        Material mat = dragonRenderer.material;

        
        if (mat.HasProperty("_BaseColor")) 
        {
            
            mat.SetColor("_BaseColor", randomGummyColor);
        }
        else if (mat.HasProperty("_Color")) 
        {
            
            mat.SetColor("_Color", randomGummyColor);
        }

        
        if (mat.HasProperty("_EmissionColor") && mat.IsKeywordEnabled("_EMISSION"))
        {
            mat.SetColor("_EmissionColor", randomGummyColor * 0.3f);
        }
    }
}