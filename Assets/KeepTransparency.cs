using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class HalfTransparent : MonoBehaviour
{
    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();

        Material mat = new Material(renderer.material);
        renderer.material = mat;

        Color c = mat.color;
        c.a = 0.5f; 
        mat.color = c;

        mat.SetFloat("_Mode", 3); // Transparent
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }
}
