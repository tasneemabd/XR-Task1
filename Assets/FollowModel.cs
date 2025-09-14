using UnityEngine;

public class FollowModel : MonoBehaviour
{
    [Header("References")]
    public Transform model1; // الموديل الأول

    [Header("Offset Settings")]
    public Vector3 positionOffset = Vector3.zero;
    public Vector3 rotationOffset = Vector3.zero;
    public Vector3 scaleMultiplier = Vector3.one;

    void LateUpdate()
    {
        if (model1 == null) return;

        // نسخ Position مع Offset
        transform.position = model1.position + positionOffset;

        // نسخ Rotation مع Offset
        transform.rotation = model1.rotation * Quaternion.Euler(rotationOffset);

        // نسخ Scale (ممكن تعمل تكبير/تصغير نسبي)
        transform.localScale = Vector3.Scale(model1.localScale, scaleMultiplier);
    }
}
