using UnityEngine;
using System.Collections;

public class BodyToMuscleTransition : MonoBehaviour
{
    [Header("References")]
    public SkinnedMeshRenderer bodyRenderer;   // Mesh تبع الشخص
    public SkinnedMeshRenderer muscleRenderer; // Mesh تبع العضلة

    [Header("Fade Settings")]
    public float fadeDuration = 2f; // وقت التلاشي بالثواني

    private void Start()
    {
        // حضّر الماتيريالز بحيث تدعم الشفافية
        SetupMaterials(bodyRenderer);
        SetupMaterials(muscleRenderer);







        // نخفي العضلة بالبداية
        SetAlpha(muscleRenderer, 0f);
        muscleRenderer.gameObject.SetActive(true);
    }

    // تستدعيها من Animation Event بعد انتهاء رفع اليد
    public void StartTransition()
    {

        Debug.Log("✅ Animation Event Triggered! goooooooooool");

        StartCoroutine(FadeOutBodyAndRevealMuscle());
    }

    private IEnumerator FadeOutBodyAndRevealMuscle()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            // الشخص يتلاشى
            SetAlpha(bodyRenderer, Mathf.Lerp(1f, 0f, t));
            // العضلة تظهر
            SetAlpha(muscleRenderer, Mathf.Lerp(0f, 1f, t));

            yield return null;
        }

        // تأكد من النتيجة النهائية
        SetAlpha(bodyRenderer, 0f);
        SetAlpha(muscleRenderer, 1f);
    }

    private void SetAlpha(SkinnedMeshRenderer rend, float alpha)
    {
        if (rend == null) return;

        foreach (Material mat in rend.materials)
        {
            if (mat.HasProperty("_Color"))
            {
                Color c = mat.color;
                c.a = alpha;
                mat.color = c;
            }
        }
    }

    private void SetupMaterials(SkinnedMeshRenderer rend)
    {
        if (rend == null) return;

        foreach (Material mat in rend.materials)
        {
            // خلّي الماتيريال يشتغل بنمط Fade (يدعم الشفافية)
            mat.SetFloat("_Mode", 2); // 2 = Fade
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }
}
