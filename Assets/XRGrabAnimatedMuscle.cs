using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(SkinnedMeshRenderer))]
public class XRGrabAnimatedMuscle : MonoBehaviour
{
    private XRGrabInteractable grab;
    private Rigidbody rb;
    private MeshCollider meshCol;
    private SkinnedMeshRenderer smr;
    private Mesh bakedMesh;

    private Coroutine rebakeRoutine;

    void Start()
    {
        smr = GetComponent<SkinnedMeshRenderer>();
        bakedMesh = new Mesh();

        // Rigidbody 
        rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        // MeshCollider Convex  BakeMesh 
        meshCol = gameObject.AddComponent<MeshCollider>();
        meshCol.convex = true;
        smr.BakeMesh(bakedMesh);
        meshCol.sharedMesh = bakedMesh;

        // XRGrabInteractable
        grab = gameObject.AddComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);

       
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        Debug.Log(" Grabbed muscle with animation running!");
        rebakeRoutine = StartCoroutine(UpdateColliderWhileGrabbed());
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        Debug.Log(" Released muscle!");
        if (rebakeRoutine != null) StopCoroutine(rebakeRoutine);
    }

    private IEnumerator UpdateColliderWhileGrabbed()
    {
        while (true)
        {
            smr.BakeMesh(bakedMesh);
            meshCol.sharedMesh = null;
            meshCol.sharedMesh = bakedMesh;
            yield return null; 
        }
    }
}
