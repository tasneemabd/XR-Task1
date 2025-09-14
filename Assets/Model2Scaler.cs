using UnityEngine;
using System.Collections;

public class Model2Scaler : MonoBehaviour
{
    [Header("Shrink Settings")]
    public float shrinkFactor = 0.8f;     // نص الحجم الحالي
    public float shrinkDuration = 0.5f;   // مدة التصغير التدريجي

    // هذه الدالة ستُستدعى من Animation Event
    public void ShrinkToHalf()
    {
        StartCoroutine(ShrinkCoroutine(shrinkFactor, shrinkDuration));
    }

    private IEnumerator ShrinkCoroutine(float targetFactor, float duration)
    {
        Vector3 initialScale = transform.localScale;
        Vector3 finalScale = initialScale * targetFactor;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.localScale = Vector3.Lerp(initialScale, finalScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = finalScale; // تأكيد الحجم النهائي
        Debug.Log("✅ حجم model2 تم تصغيره تدريجيًا للنصف بواسطة Animation Event");
    }
}
