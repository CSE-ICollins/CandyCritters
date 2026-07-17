using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Effects/4-Color Rainbow Gradient")]
public class UIGradient : BaseMeshEffect
{
    [Header("Rainbow Color Strip")]
    [Tooltip("Click this to configure your 4-color custom candy rainbow sequence!")]
    [SerializeField] private Gradient rainbowGradient;

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        int count = vh.currentVertCount;
        if (count == 0) return;

        // If the gradient hasn't been set up yet, provide a colorful fallback sequence
        if (rainbowGradient == null || rainbowGradient.colorKeys.Length <= 1)
        {
            rainbowGradient = new Gradient();
            rainbowGradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(Color.magenta, 0.0f), 
                    new GradientColorKey(Color.red, 0.33f), 
                    new GradientColorKey(Color.yellow, 0.66f), 
                    new GradientColorKey(Color.cyan, 1.0f) 
                },
                new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(1.0f, 1.0f) }
            );
        }

        UIVertex vertex = new UIVertex();
        
        float minX = float.MaxValue;
        float maxX = float.MinValue;

        // Step 1: Find horizontal bounds
        for (int i = 0; i < count; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);
            if (vertex.position.x < minX) minX = vertex.position.x;
            if (vertex.position.x > maxX) maxX = vertex.position.x;
        }

        float width = maxX - minX;

        // Step 2: Sample the 4-color gradient mathematically along the width
        for (int i = 0; i < count; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);
            
            // Where does this specific vertex point live from 0.0 (left edge) to 1.0 (right edge)?
            float normalizedX = (vertex.position.x - minX) / (width == 0 ? 1f : width);
            
            // Sample the exact color from your custom inspector sequence
            vertex.color = rainbowGradient.Evaluate(normalizedX);

            vh.SetUIVertex(vertex, i);
        }
    }
}