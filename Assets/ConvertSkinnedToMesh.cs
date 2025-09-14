using UnityEngine;

#if UNITY_XR_INTERACTION_TOOLKIT
using UnityEngine.XR.Interaction.Toolkit;
#endif

[RequireComponent(typeof(SkinnedMeshRenderer))]
public class ConvertSkinnedToMesh : MonoBehaviour
{
    [ContextMenu("Convert Now")]
    private void Start()
    {
        Convert();
    }
    public void Convert()
    {
        SkinnedMeshRenderer skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();

        if (skinnedMeshRenderer == null)
        {
            return;
        }

        Mesh bakedMesh = new Mesh();
        skinnedMeshRenderer.BakeMesh(bakedMesh);

        GameObject newMeshObj = new GameObject(name + "_BakedMesh");

        MeshFilter meshFilter = newMeshObj.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = newMeshObj.AddComponent<MeshRenderer>();

        meshFilter.sharedMesh = bakedMesh;
        meshRenderer.sharedMaterials = skinnedMeshRenderer.sharedMaterials;

        newMeshObj.transform.SetParent(transform, false);
        newMeshObj.transform.localPosition = Vector3.zero;
        newMeshObj.transform.localRotation = Quaternion.identity;
        newMeshObj.transform.localScale = Vector3.one;

        MeshCollider collider = newMeshObj.AddComponent<MeshCollider>();
        collider.convex = true;

        Rigidbody rb = newMeshObj.AddComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;

#if UNITY_XR_INTERACTION_TOOLKIT
        if (newMeshObj.GetComponent<XRGrabInteractable>() == null)
        {
            newMeshObj.AddComponent<XRGrabInteractable>();
        }
#endif

    }
}
