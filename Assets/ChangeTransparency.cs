using UnityEngine;

public class ChangeTransparency : MonoBehaviour
{
    public GameObject targetMyofibril; // اسحب عليه الـ Myofibril من Inspector
    public float alpha = 0.9f; // قيمة الشفافية

    void Start()
    {
        Renderer rend = targetMyofibril.GetComponent<Renderer>();
        if (rend != null)
        {
            // ننسخ الماتيريال عشان ما يتغير على الباقي
            rend.material = new Material(rend.material);

            Color col = rend.material.color;
            col.a = alpha; // نغير الشفافية
            rend.material.color = col;

            // نتأكد إن الشيدر بيدعم Transparent
            rend.material.SetFloat("_Mode", 3);
            rend.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            rend.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            rend.material.SetInt("_ZWrite", 0);
            rend.material.DisableKeyword("_ALPHATEST_ON");
            rend.material.EnableKeyword("_ALPHABLEND_ON");
            rend.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            rend.material.renderQueue = 3000;
        }
    }
}
