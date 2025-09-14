//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;
//using System.Collections;

//[RequireComponent(typeof(XRGrabInteractable))]
//public class GrabBakeMuscle : MonoBehaviour
//{
//    [Header("References")]
//    public GameObject originalMuscle;
//    public Material[] bakedMaterials;
//    public GameObject model1;  
//    public GameObject model2;  

//    [Header("Fade Settings")]
//    public float fadeDuration = 1.0f; 

//    private XRGrabInteractable grabInteractable;

//    private void Awake()
//    {
//        grabInteractable = GetComponent<XRGrabInteractable>();
//        grabInteractable.selectEntered.AddListener(OnGrabOriginal);
//    }

//    private void OnDestroy()
//    {
//        grabInteractable.selectEntered.RemoveListener(OnGrabOriginal);
//    }

//    private void OnGrabOriginal(SelectEnterEventArgs args)
//    {
//        if (originalMuscle == null)
//        {
//            Debug.LogError("❌ Original muscle is not assigned!");
//            return;
//        }

//        SkinnedMeshRenderer smr = originalMuscle.GetComponent<SkinnedMeshRenderer>();
//        if (smr == null)
//        {
//            Debug.LogError("❌ The original muscle does not have a Skinned Mesh Renderer!");
//            return;
//        }

//        if (model1 != null) StartCoroutine(FadeOut(model1));

//        // Bake Mesh
//        Mesh bakedMesh = new Mesh();
//        smr.BakeMesh(bakedMesh);

//        GameObject bakedMuscle = new GameObject(originalMuscle.name + "_Baked");

//        MeshFilter mf = bakedMuscle.AddComponent<MeshFilter>();
//        mf.sharedMesh = bakedMesh;

//        MeshRenderer mr = bakedMuscle.AddComponent<MeshRenderer>();
//        mr.materials = (bakedMaterials != null && bakedMaterials.Length > 0)
//                        ? bakedMaterials
//                        : smr.sharedMaterials;

//        bakedMuscle.transform.SetParent(originalMuscle.transform.parent);
//        bakedMuscle.transform.localPosition = originalMuscle.transform.localPosition;
//        bakedMuscle.transform.localRotation = originalMuscle.transform.localRotation;

//        float shrinkFactor = 0.01f;
//        bakedMuscle.transform.localScale = originalMuscle.transform.localScale * shrinkFactor;

//        MeshCollider collider = bakedMuscle.AddComponent<MeshCollider>();
//        collider.convex = true;

//        Rigidbody rb = bakedMuscle.AddComponent<Rigidbody>();
//        rb.useGravity = true;
//        rb.isKinematic = true;

//        XRGrabInteractable bakedGrab = bakedMuscle.AddComponent<XRGrabInteractable>();

//        bakedGrab.activated.AddListener((ActivateEventArgs evt) =>
//        //{
//        //    if (model2 != null) model2.SetActive(true);
//        //    bakedMuscle.SetActive(false);
//        //});
//        { 
//        if (model2 != null)
//        {
//            model2.SetActive(true);

//            model2.transform.position = bakedMuscle.transform.position;
//            model2.transform.rotation = bakedMuscle.transform.rotation;
//            model2.transform.localScale = bakedMuscle.transform.localScale;

//            Debug.Log("✅ Model2 ظهر بنفس مكان Model1");
//        }

//        bakedMuscle.SetActive(false);
//    });

//        Debug.Log("✅ Muscle baked successfully + Model1 fading out!");
//    }

//    private IEnumerator FadeOut(GameObject target)
//    {
//        if (target == null) yield break;

//        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
//        float elapsed = 0f;

//        Material[][] materials = new Material[renderers.Length][];
//        for (int i = 0; i < renderers.Length; i++)
//        {
//            materials[i] = renderers[i].materials;
//        }

//        while (elapsed < fadeDuration)
//        {
//            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

//            foreach (var mats in materials)
//            {
//                foreach (var mat in mats)
//                {
//                    if (mat.HasProperty("_Color"))
//                    {
//                        Color c = mat.color;
//                        c.a = alpha;
//                        mat.color = c;
//                    }
//                }
//            }

//            elapsed += Time.deltaTime;
//            yield return null;
//        }

//        target.SetActive(false);
//    }
//}
//================================================================12/9 Eidt ============================================

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabBakeMuscle : MonoBehaviour
{
    [Header("References")]
    public GameObject originalMuscle;
    public Material[] bakedMaterials;
    public GameObject model1;
    public GameObject model2;

    [Header("Fade Settings")]
    public float fadeDuration = 1.0f;

    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrabOriginal);
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabOriginal);
    }

    private void OnGrabOriginal(SelectEnterEventArgs args)
    {
        if (originalMuscle == null)
        {
            Debug.LogError(" Original muscle is not assigned!");
            return;
        }

        SkinnedMeshRenderer smr = originalMuscle.GetComponent<SkinnedMeshRenderer>();
        if (smr == null)
        {
            Debug.LogError(" The original muscle does not have a Skinned Mesh Renderer!");
            return;
        }

        if (model1 != null) StartCoroutine(FadeOut(model1));

        // Bake Mesh
        Mesh bakedMesh = new Mesh();
        smr.BakeMesh(bakedMesh);

        GameObject bakedMuscle = new GameObject(originalMuscle.name + "_Baked");

        MeshFilter mf = bakedMuscle.AddComponent<MeshFilter>();
        mf.sharedMesh = bakedMesh;

        MeshRenderer mr = bakedMuscle.AddComponent<MeshRenderer>();
        mr.materials = (bakedMaterials != null && bakedMaterials.Length > 0)
                        ? bakedMaterials
                        : smr.sharedMaterials;

        bakedMuscle.transform.SetParent(originalMuscle.transform.parent);
        bakedMuscle.transform.localPosition = originalMuscle.transform.localPosition;
        bakedMuscle.transform.localRotation = originalMuscle.transform.localRotation;

        float shrinkFactor = 0.01f;
        bakedMuscle.transform.localScale = originalMuscle.transform.localScale * shrinkFactor;

        MeshCollider collider = bakedMuscle.AddComponent<MeshCollider>();
        collider.convex = true;

        Rigidbody rb = bakedMuscle.AddComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = true;

        XRGrabInteractable bakedGrab = bakedMuscle.AddComponent<XRGrabInteractable>();

        bakedGrab.activated.AddListener((ActivateEventArgs evt) =>
        //{
        //    if (model2 != null) model2.SetActive(true);
        //    bakedMuscle.SetActive(false);
        //});
        {
            if (model2 != null)
            {
                model2.SetActive(true);

                model2.transform.position = bakedMuscle.transform.position;
              // model2.transform.rotation = bakedMuscle.transform.rotation;
                model2.transform.localScale = bakedMuscle.transform.localScale;

                Debug.Log(" Model2 and Model1");
            }

            bakedMuscle.SetActive(false);
        });

        Debug.Log(" Muscle baked successfully + Model1 fading out!");
    }

    private IEnumerator FadeOut(GameObject target)
    {
        if (target == null) yield break;

        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        float elapsed = 0f;

        Material[][] materials = new Material[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].materials;
        }

        while (elapsed < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            foreach (var mats in materials)
            {
                foreach (var mat in mats)
                {
                    if (mat.HasProperty("_Color"))
                    {
                        Color c = mat.color;
                        c.a = alpha;
                        mat.color = c;
                    }
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        target.SetActive(false);
    }
}



//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;
//using System.Collections;
//using Unity.XR.CoreUtils;

//[RequireComponent(typeof(XRGrabInteractable))]
//public class GrabBakeMuscle : MonoBehaviour
//{
//    [Header("References")]
//    public GameObject originalMuscle;
//    public Material[] bakedMaterials;
//    public GameObject model1;  // الجسم الكامل
//    public GameObject model2;  // الموديل الثاني
//    public GameObject model3;  // التفاصيل الداخلية / الألياف

//    [Header("XR")]
//    public XROrigin xrOrigin;          // XR Rig (Player)
//    public Transform zoomTarget;       // المكان داخل العضلة للـ Zoom Inside
//    public float zoomDuration = 1.5f;  // مدة حركة Zoom Inside

//    private XRGrabInteractable grabInteractable;

//    private void Awake()
//    {
//        grabInteractable = GetComponent<XRGrabInteractable>();
//        grabInteractable.selectEntered.AddListener(OnGrabOriginal);
//    }

//    private void OnDestroy()
//    {
//        grabInteractable.selectEntered.RemoveListener(OnGrabOriginal);
//    }

//    private void OnGrabOriginal(SelectEnterEventArgs args)
//    {
//        if (originalMuscle == null)
//        {
//            Debug.LogError("❌ Original muscle is not assigned!");
//            return;
//        }

//        SkinnedMeshRenderer smr = originalMuscle.GetComponent<SkinnedMeshRenderer>();
//        if (smr == null)
//        {
//            Debug.LogError("❌ The original muscle does not have a Skinned Mesh Renderer!");
//            return;
//        }

//        originalMuscle.SetActive(false);

//        // Bake النسخة المخبوزة للموديل الأول
//        GameObject bakedMuscle = BakeMeshObject(originalMuscle, smr, bakedMaterials, 0.01f);

//        XRGrabInteractable bakedGrab = bakedMuscle.AddComponent<XRGrabInteractable>();
//        bakedGrab.activated.AddListener((ActivateEventArgs evt) =>
//        {
//            if (model2 != null)
//            {
//                // Bake النسخة المخبوزة للموديل الثاني
//                BakeModel2();
//                model2.SetActive(true);
//            }

//            if (model1 != null) model1.SetActive(false);
//            bakedMuscle.SetActive(false);
//        });

//        Debug.Log("✅ Muscle baked successfully! Grab-ready version created + click to display the second model!");
//    }

//    private GameObject BakeMeshObject(GameObject target, SkinnedMeshRenderer smr, Material[] materials, float shrinkFactor)
//    {
//        Mesh bakedMesh = new Mesh();
//        smr.BakeMesh(bakedMesh);

//        GameObject bakedObject = new GameObject(target.name + "_Baked");
//        bakedObject.transform.SetParent(target.transform.parent);
//        bakedObject.transform.localPosition = target.transform.localPosition;
//        bakedObject.transform.localRotation = target.transform.localRotation;
//        bakedObject.transform.localScale = target.transform.localScale * shrinkFactor;

//        MeshFilter mf = bakedObject.AddComponent<MeshFilter>();
//        mf.sharedMesh = bakedMesh;

//        MeshRenderer mr = bakedObject.AddComponent<MeshRenderer>();
//        mr.materials = (materials != null && materials.Length > 0) ? materials : smr.sharedMaterials;

//        MeshCollider collider = bakedObject.AddComponent<MeshCollider>();
//        collider.sharedMesh = bakedMesh;
//        collider.convex = true;

//        Rigidbody rb = bakedObject.AddComponent<Rigidbody>();
//        rb.useGravity = true;
//        rb.isKinematic = true;

//        return bakedObject;
//    }

//    private void BakeModel2()
//    {
//        if (model2 == null) return;

//        SkinnedMeshRenderer smr2 = model2.GetComponent<SkinnedMeshRenderer>();
//        if (smr2 == null)
//        {
//            Debug.LogError("❌ Model2 does not have SkinnedMeshRenderer!");
//            return;
//        }

//        // Bake النسخة المخبوزة للموديل الثاني
//        GameObject bakedModel2 = BakeMeshObject(model2, smr2, null, 1f); // shrinkFactor 1 لأننا نريد الحجم الأصلي

//        // إضافة XRGrabInteractable للنسخة المخبوزة إذا لم يكن موجود
//        if (bakedModel2.GetComponent<XRBaseInteractable>() == null)
//        {
//            XRGrabInteractable interactable = bakedModel2.AddComponent<XRGrabInteractable>();

//            interactable.hoverEntered.AddListener((HoverEnterEventArgs evt) =>
//            {
//                model2.SetActive(false);
//                if (model3 != null) model3.SetActive(true);

//                if (xrOrigin != null && zoomTarget != null)
//                {
//                    StartCoroutine(SmoothZoom(xrOrigin.transform, zoomTarget.position, zoomTarget.rotation, zoomDuration));
//                }
//            });
//        }
//    }

//    private IEnumerator SmoothZoom(Transform player, Vector3 targetPos, Quaternion targetRot, float duration)
//    {
//        Vector3 startPos = player.position;
//        Quaternion startRot = player.rotation;
//        float elapsed = 0f;

//        while (elapsed < duration)
//        {
//            elapsed += Time.deltaTime;
//            float t = Mathf.Clamp01(elapsed / duration);
//            player.position = Vector3.Lerp(startPos, targetPos, t);
//            player.rotation = Quaternion.Slerp(startRot, targetRot, t);
//            yield return null;
//        }

//        player.position = targetPos;
//        player.rotation = targetRot;
//    }
//}
