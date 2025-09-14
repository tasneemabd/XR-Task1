//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using System.Collections.Generic;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;

//[RequireComponent(typeof(SkinnedMeshRenderer))]
//public class SkinnedMuscleAutoGrab : MonoBehaviour
//{
//    [Header("References")]
//    public SkinnedMeshRenderer muscleRenderer;

//    [Header("Extra Models")]
//    public GameObject model3; 

//    [Header("Settings")]
//    public bool useCapsuleCollider = true; 
//    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
//    public bool autoUpdateColliders = true;

//    private GameObject grabParent;
//    private List<GameObject> colliders = new List<GameObject>();

//    private void Awake()
//    {
//        if (muscleRenderer == null) muscleRenderer = GetComponent<SkinnedMeshRenderer>();

//        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
//        grabParent.transform.SetParent(transform.parent);
//        grabParent.transform.localPosition = transform.localPosition;
//        grabParent.transform.localRotation = transform.localRotation;
//        grabParent.transform.localScale = Vector3.one;

//        transform.SetParent(grabParent.transform);

//        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
//        rb.isKinematic = true;

//        Bounds muscleBounds = muscleRenderer.bounds;
//        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
//        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
//        parentCol.height = muscleBounds.size.z;
//        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
//        parentCol.direction = 2; // Z-axis
//        parentCol.isTrigger = false;

//        // XRGrabInteractable
//        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
//        grab.movementType = movementType;
//        grab.trackPosition = true;
//        grab.trackRotation = true;

//        grab.selectEntered.AddListener((args) =>
//        {
//            Debug.Log("🔥 Grab Detected on: " + grabParent.name);
//            if (model3 != null)
//            {
//                model3.SetActive(true);
//                Debug.Log("✅ Model3 activated!");
//            }
//            else
//            {
//                Debug.LogError("❌ Model3 is NOT assigned in the Inspector!");
//            }
//        });

//        GenerateCollidersOnBones();
//    }

//    private void Update()
//    {
//        if (!autoUpdateColliders) return;
//        UpdateCollidersVisibility();
//    }

//    private void GenerateCollidersOnBones()
//    {
//        foreach (Transform bone in muscleRenderer.bones)
//        {
//            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
//            colObj.transform.SetParent(bone);
//            colObj.transform.localPosition = Vector3.zero;
//            colObj.transform.localRotation = Quaternion.identity;
//            colObj.transform.localScale = Vector3.one;

//            if (useCapsuleCollider)
//            {
//                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();

//                MeshRenderer mr = bone.GetComponent<MeshRenderer>();
//                if (mr != null)
//                {
//                    Bounds b = mr.bounds;
//                    cc.height = b.size.z;
//                    cc.radius = Mathf.Max(b.size.x, b.size.y) / 2f;
//                }
//                else
//                {
//                    cc.height = 0.1f;
//                    cc.radius = 0.05f;
//                }

//                cc.direction = 2; // Z-axis
//                cc.isTrigger = false;
//            }
//            else
//            {
//                BoxCollider bc = colObj.AddComponent<BoxCollider>();

//                MeshRenderer mr = bone.GetComponent<MeshRenderer>();
//                if (mr != null)
//                    bc.size = mr.bounds.size;
//                else
//                    bc.size = Vector3.one * 0.1f;

//                bc.isTrigger = false;
//            }

//            Rigidbody rb = colObj.AddComponent<Rigidbody>();
//            rb.isKinematic = true;

//            colliders.Add(colObj);
//        }
//    }

//    private void UpdateCollidersVisibility()
//    {
//        Bounds muscleBounds = muscleRenderer.bounds;

//        foreach (GameObject col in colliders)
//        {
//            if (col == null) continue;
//            Vector3 colWorldPos = col.transform.position;
//            col.SetActive(muscleBounds.Contains(colWorldPos));
//        }
//    }

//    public void RemoveGrabSetup()
//    {
//        foreach (GameObject c in colliders)
//            Destroy(c);

//        colliders.Clear();

//        if (grabParent != null)
//            Destroy(grabParent);
//    }
//}
//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using System.Collections.Generic;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;
/////////////////////////////////////////////////////////////////////////////
//Activate event
//////////////////////////////////////////////////////////////////////////////
//[RequireComponent(typeof(SkinnedMeshRenderer))]
//public class SkinnedMuscleAutoGrab : MonoBehaviour
//{
//    [Header("References")]
//    public SkinnedMeshRenderer muscleRenderer;

//    [Header("Extra Models")]
//    public GameObject model2; 
//    public GameObject model3; 

//    [Header("Settings")]
//    public bool useCapsuleCollider = true;
//    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
//    public bool autoUpdateColliders = true;
//    public float additionalYRotation = 0f; 
//    public Vector3 sideOffsetLocal = new Vector3(1f, 0f, 0f); 
//    private GameObject grabParent;
//    private List<GameObject> colliders = new List<GameObject>();

//    private void Awake()
//    {
//        if (muscleRenderer == null)
//            muscleRenderer = GetComponent<SkinnedMeshRenderer>();

//        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
//        grabParent.transform.SetParent(transform.parent);
//        grabParent.transform.localPosition = transform.localPosition;
//        grabParent.transform.localRotation = transform.localRotation;
//        grabParent.transform.localScale = Vector3.one;
//        transform.SetParent(grabParent.transform);

//        // Rigidbody
//        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
//        rb.isKinematic = true;

//        Bounds muscleBounds = muscleRenderer.bounds;
//        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
//        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
//        parentCol.height = muscleBounds.size.z;
//        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
//        parentCol.direction = 2;
//        parentCol.isTrigger = false;

//        // XRGrabInteractable
//        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
//        grab.movementType = movementType;
//        grab.trackPosition = true;
//        grab.trackRotation = true;

//        // عند التفعيل (Activate)
//        grab.activated.AddListener((args) =>
//        {
//            if (model3 != null && model2 != null)
//            {
//                model3.SetActive(true);
//                model3.transform.SetParent(grabParent.transform, true);

//                model3.transform.rotation = model2.transform.rotation;

//                Vector3 worldOffset = model2.transform.TransformDirection(sideOffsetLocal);
//                model3.transform.position = model2.transform.position + worldOffset;

//                if (Mathf.Abs(additionalYRotation) > 0.01f)
//                    model3.transform.Rotate(Vector3.up, additionalYRotation, Space.World);

//                Transform inner = model2.transform.Find("Inner myofibril");
//                Transform myo018 = model3.transform.Find("Myofibril.018");

//                if (inner != null && myo018 != null)
//                {
//                    myo018.position = inner.position;
//                    myo018.rotation = inner.rotation;
//                    Debug.Log("✅ Myofibril.018 aligned perfectly with Inner myofibril!");
//                }
//                else
//                {
//                    if (inner == null) Debug.LogWarning("⚠ Inner myofibril not found in model2!");
//                    if (myo018 == null) Debug.LogWarning("⚠ Myofibril.018 not found in model3!");
//                }

//                Debug.Log("✅ Model3 positioned next to Model2 with correct rotation!");
//            }
//        });

//        GenerateCollidersOnBones();
//    }

//    private void Update()
//    {
//        if (!autoUpdateColliders) return;
//        UpdateCollidersVisibility();
//    }

//    private void GenerateCollidersOnBones()
//    {
//        foreach (Transform bone in muscleRenderer.bones)
//        {
//            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
//            colObj.transform.SetParent(bone);
//            colObj.transform.localPosition = Vector3.zero;
//            colObj.transform.localRotation = Quaternion.identity;
//            colObj.transform.localScale = Vector3.one;

//            if (useCapsuleCollider)
//            {
//                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();
//                MeshRenderer mr = bone.GetComponent<MeshRenderer>();
//                if (mr != null)
//                {
//                    Bounds b = mr.bounds;
//                    cc.height = b.size.z;
//                    cc.radius = Mathf.Max(b.size.x, b.size.y) / 2f;
//                }
//                else
//                {
//                    cc.height = 0.1f;
//                    cc.radius = 0.05f;
//                }
//                cc.direction = 2;
//                cc.isTrigger = false;
//            }
//            else
//            {
//                BoxCollider bc = colObj.AddComponent<BoxCollider>();
//                MeshRenderer mr = bone.GetComponent<MeshRenderer>();
//                if (mr != null) bc.size = mr.bounds.size;
//                else bc.size = Vector3.one * 0.1f;
//                bc.isTrigger = false;
//            }

//            Rigidbody rb = colObj.AddComponent<Rigidbody>();
//            rb.isKinematic = true;
//            colliders.Add(colObj);
//        }
//    }

//    private void UpdateCollidersVisibility()
//    {
//        Bounds muscleBounds = muscleRenderer.bounds;
//        foreach (GameObject col in colliders)
//        {
//            if (col == null) continue;
//            Vector3 colWorldPos = col.transform.position;
//            col.SetActive(muscleBounds.Contains(colWorldPos));
//        }
//    }

//    public void RemoveGrabSetup()
//    {
//        foreach (GameObject c in colliders) Destroy(c);
//        colliders.Clear();
//        if (grabParent != null) Destroy(grabParent);
//    }
//}


/////////////////////////////////////////////////////////////
//(Myofibril alignment)
////////////////////////////////////////////////////////
//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using System.Collections.Generic;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;

//[RequireComponent(typeof(SkinnedMeshRenderer))]
//public class SkinnedMuscleAutoGrab : MonoBehaviour
//{
//    [Header("References")]
//    public SkinnedMeshRenderer muscleRenderer;

//    [Header("Extra Models")]
//    public GameObject model2;
//    public GameObject model3;

//    [Header("Settings")]
//    public bool useCapsuleCollider = true;
//    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
//    public bool autoUpdateColliders = true;
//    public float additionalYRotation = 0f;
//    public Vector3 sideOffsetLocal = new Vector3(0.5f, 0f, 0.1f);

//    private GameObject grabParent;
//    private List<GameObject> colliders = new List<GameObject>();

//    private void Awake()
//    {
//        if (muscleRenderer == null)
//            muscleRenderer = GetComponent<SkinnedMeshRenderer>();

//        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
//        grabParent.transform.SetParent(transform.parent);
//        grabParent.transform.localPosition = transform.localPosition;
//        grabParent.transform.localRotation = transform.localRotation;
//        grabParent.transform.localScale = Vector3.one;
//        transform.SetParent(grabParent.transform);

//        // Rigidbody
//        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
//        rb.isKinematic = true;

//        // Collider Parent
//        Bounds muscleBounds = muscleRenderer.bounds;
//        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
//        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
//        parentCol.height = muscleBounds.size.z;
//        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
//        parentCol.direction = 2;
//        parentCol.isTrigger = false;

//        // XRGrabInteractable
//        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
//        grab.movementType = movementType;
//        grab.trackPosition = true;
//        grab.trackRotation = true;

//        grab.selectEntered.AddListener((args) =>
//        {
//            if (model2 != null && model3 != null)
//            {
//                // 1) إخفاء الأجزاء المطلوبة من model2
//                string[] partsToHide = { "Fasicle", "Fasile myofibril", "Inner myofibril", "Inner myofibril isolated" };
//                foreach (string partName in partsToHide)
//                {
//                    Transform part = model2.transform.Find(partName);
//                    if (part != null)
//                    {
//                        part.gameObject.SetActive(false);
//                        Debug.Log($"❌ {partName} اختفى من model2");
//                    }
//                    else
//                    {
//                        Debug.LogWarning($"⚠ ما لقيت {partName} داخل model2!");
//                    }
//                }

//                // 2) الحصول على Transform جزء Fasicle
//                Transform fasicle = model2.transform.Find("Fasicle");
//                if (fasicle != null)
//                {
//                    model3.SetActive(true);
//                    model3.transform.SetParent(model2.transform, true);

//                    // وضع model3 في نفس مكان fasicle
//                    model3.transform.position = fasicle.position;
//                    //model3.transform.rotation = fasicle.rotation;
//                    //model3.transform.localScale = fasicle.localScale;

//                    Debug.Log("✅ Model3 ظهر بنفس مكان Fasicle");
//                }
//                else
//                {
//                    Debug.LogWarning("⚠ ما لقيت Fasicle داخل model2!");
//                }
//            }
//        });

//        GenerateCollidersOnBones();
//    }

//    private void Update()
//    {
//        if (!autoUpdateColliders) return;
//        UpdateCollidersVisibility();
//    }

//    private void GenerateCollidersOnBones()
//    {
//        foreach (Transform bone in muscleRenderer.bones)
//        {
//            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
//            colObj.transform.SetParent(bone);
//            colObj.transform.localPosition = Vector3.zero;
//            colObj.transform.localRotation = Quaternion.identity;
//            colObj.transform.localScale = Vector3.one;

//            if (useCapsuleCollider)
//            {
//                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();
//                MeshRenderer mr = bone.GetComponent<MeshRenderer>();
//                if (mr != null)
//                {
//                    Bounds b = mr.bounds;
//                    cc.height = b.size.z;
//                    cc.radius = Mathf.Max(b.size.x, b.size.y) / 2f;
//                }
//                else
//                {
//                    cc.height = 0.1f;
//                    cc.radius = 0.05f;
//                }
//                cc.direction = 2;
//                cc.isTrigger = false;
//            }
//            else
//            {
//                BoxCollider bc = colObj.AddComponent<BoxCollider>();
//                MeshRenderer mr = bone.GetComponent<MeshRenderer>();
//                if (mr != null) bc.size = mr.bounds.size;
//                else bc.size = Vector3.one * 0.1f;
//                bc.isTrigger = false;
//            }

//            Rigidbody rb = colObj.AddComponent<Rigidbody>();
//            rb.isKinematic = true;
//            colliders.Add(colObj);
//        }
//    }

//    private void UpdateCollidersVisibility()
//    {
//        Bounds muscleBounds = muscleRenderer.bounds;
//        foreach (GameObject col in colliders)
//        {
//            if (col == null) continue;
//            Vector3 colWorldPos = col.transform.position;
//            col.SetActive(muscleBounds.Contains(colWorldPos));
//        }
//    }

//    public void RemoveGrabSetup()
//    {
//        foreach (GameObject c in colliders) Destroy(c);
//        colliders.Clear();
//        if (grabParent != null) Destroy(grabParent);
//    }
//}
//////1000000/////

////////using UnityEngine;
////////using UnityEngine.XR.Interaction.Toolkit;
////////using System.Collections.Generic;
////////using UnityEngine.XR.Interaction.Toolkit.Interactables;

////////[RequireComponent(typeof(SkinnedMeshRenderer))]
////////public class SkinnedMuscleAutoGrab : MonoBehaviour
////////{
////////    [Header("References")]
////////    public SkinnedMeshRenderer muscleRenderer;

////////    [Header("Extra Models")]
////////    public GameObject model2;
////////    public GameObject model3;

////////    [Header("Settings")]
////////    public bool useCapsuleCollider = true;
////////    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
////////    public bool autoUpdateColliders = true;
////////    [SerializeField] private Vector3 model3Offset = new Vector3(0, 0, -4.94f);

////////    private GameObject grabParent;
////////    private List<GameObject> colliders = new List<GameObject>();

////////    [SerializeField] private Transform fasicle;

////////    private Vector3 fasicleLocalPos;
////////    private Quaternion fasicleLocalRot;
////////    private Vector3 fasicleLocalScale;

////////    private void Awake()
////////    {
////////        if (muscleRenderer == null)
////////            muscleRenderer = GetComponent<SkinnedMeshRenderer>();

////////        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
////////        grabParent.transform.SetParent(transform.parent);
////////        grabParent.transform.localPosition = transform.localPosition;
////////        grabParent.transform.localRotation = Quaternion.Euler(0, 90, 0);

////////        grabParent.transform.localScale = Vector3.one * 0.05f;
////////        transform.SetParent(grabParent.transform);

////////        // Rigidbody
////////        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
////////        rb.isKinematic = true;

////////        // Collider Parent
////////        Bounds muscleBounds = muscleRenderer.bounds;
////////        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
////////        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
////////        parentCol.height = muscleBounds.size.z;
////////        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
////////        parentCol.direction = 2;
////////        parentCol.isTrigger = false;

////////        // XRGrabInteractable
////////        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
////////        grab.movementType = movementType;
////////        grab.trackPosition = true;
////////        grab.trackRotation = true;

////////        if (model2 != null && fasicle == null)
////////        {
////////            fasicle = model2.transform.Find("Fasicle");
////////        }

////////        if (fasicle != null)
////////        {
////////            fasicleLocalPos = fasicle.localPosition;
////////            fasicleLocalRot = fasicle.localRotation;
////////            fasicleLocalScale = fasicle.localScale;
////////        }

////////        grab.selectEntered.AddListener((args) =>
////////        {
////////            if (model2 != null && model3 != null)
////////            {
////////                // نخفي بس "Inner myofibril isolated"
////////                Transform isolatedPart = model2.transform.Find("Inner myofibril isolated");
////////                if (isolatedPart != null) isolatedPart.gameObject.SetActive(false);

////////                // نعرض الموديل الثالث مكانها
////////                if (fasicle != null)
////////                {
////////                    model3.SetActive(true);
////////                    model3.transform.SetParent(model2.transform, false);

////////                    model3.transform.localPosition = fasicleLocalPos + model3Offset;
////////                }
////////            }
////////        });

////////        GenerateCollidersOnBones();
////////    }

////////    private void Update()
////////    {
////////        if (!autoUpdateColliders) return;
////////        UpdateCollidersVisibility();
////////    }

////////    private void LateUpdate()
////////    {
////////        if (fasicle != null)
////////        {
////////            fasicle.localPosition = fasicleLocalPos;
////////            fasicle.localRotation = fasicleLocalRot;
////////            fasicle.localScale = fasicleLocalScale;
////////        }
////////    }

////////    private void GenerateCollidersOnBones()
////////    {
////////        foreach (Transform bone in muscleRenderer.bones)
////////        {
////////            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
////////            colObj.transform.SetParent(bone);
////////            colObj.transform.localPosition = Vector3.zero;
////////            colObj.transform.localRotation = Quaternion.identity;
////////            colObj.transform.localScale = Vector3.one;

////////            if (useCapsuleCollider)
////////            {
////////                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();
////////                cc.height = 0.1f;
////////                cc.radius = 0.05f;
////////                cc.direction = 2;
////////                cc.isTrigger = false;
////////            }
////////            else
////////            {
////////                BoxCollider bc = colObj.AddComponent<BoxCollider>();
////////                bc.size = Vector3.one * 0.1f;
////////                bc.isTrigger = false;
////////            }

////////            Rigidbody rb = colObj.AddComponent<Rigidbody>();
////////            rb.isKinematic = true;
////////            colliders.Add(colObj);
////////        }
////////    }

////////    private void UpdateCollidersVisibility()
////////    {
////////        Bounds muscleBounds = muscleRenderer.bounds;
////////        foreach (GameObject col in colliders)
////////        {
////////            if (col == null) continue;
////////            Vector3 colWorldPos = col.transform.position;
////////            col.SetActive(muscleBounds.Contains(colWorldPos));
////////        }
////////    }

////////    public void RemoveGrabSetup()
////////    {
////////        foreach (GameObject c in colliders) Destroy(c);
////////        colliders.Clear();
////////        if (grabParent != null) Destroy(grabParent);
////////    }
////////}





//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using System.Collections.Generic;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;

//[RequireComponent(typeof(SkinnedMeshRenderer))]
//public class SkinnedMuscleAutoGrab : MonoBehaviour
//{
//    [Header("References")]
//    public SkinnedMeshRenderer muscleRenderer;

//    [Header("Extra Models")]
//    public GameObject model2;
//    public GameObject model3; // الموديل المكبر الذي نعمل Grab عليه

//    [Header("Settings")]
//    public bool useCapsuleCollider = true;
//    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
//    public bool autoUpdateColliders = true;
//    [SerializeField] private Vector3 model3Offset = new Vector3(0, 0, -4.94f);

//    private GameObject grabParent;
//    private List<GameObject> colliders = new List<GameObject>();

//    [SerializeField] private Transform fasicle;
//    private Vector3 fasicleLocalPos;
//    private Quaternion fasicleLocalRot;
//    private Vector3 fasicleLocalScale;

//    public GameObject activeHologram;

//    private void Awake()
//    {
//        if (muscleRenderer == null)
//            muscleRenderer = GetComponent<SkinnedMeshRenderer>();

//        // إعداد GrabParent للعضلة
//        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
//        grabParent.transform.SetParent(transform.parent);
//        grabParent.transform.localPosition = transform.localPosition;
//        grabParent.transform.localRotation = Quaternion.Euler(0, 90, 0);
//        grabParent.transform.localScale = Vector3.one * 0.05f;
//        transform.SetParent(grabParent.transform);

//        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
//        rb.isKinematic = true;

//        Bounds muscleBounds = muscleRenderer.bounds;
//        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
//        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
//        parentCol.height = muscleBounds.size.z;
//        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
//        parentCol.direction = 2;
//        parentCol.isTrigger = false;

//        // XRGrabInteractable للعضلة
//        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
//        grab.movementType = movementType;
//        grab.trackPosition = true;
//        grab.trackRotation = true;

//        // إيجاد Fasicle
//        if (model2 != null && fasicle == null)
//        {
//            fasicle = model2.transform.Find("Fasicle");
//        }

//        if (fasicle != null)
//        {
//            fasicleLocalPos = fasicle.localPosition;
//            fasicleLocalRot = fasicle.localRotation;
//            fasicleLocalScale = fasicle.localScale;
//        }

//        // عرض model3 فوق model2 بشكل طبيعي
//        if (model3 != null && fasicle != null)
//        {
//            model3.SetActive(true);
//            model3.transform.SetParent(model2.transform, false);
//            model3.transform.localPosition = fasicleLocalPos + model3Offset;

//            // إضافة XRGrabInteractable للموديل الثالث لإظهار الهولوجرام عند Grab
//            XRGrabInteractable grabModel3 = model3.AddComponent<XRGrabInteractable>();
//            grabModel3.movementType = XRBaseInteractable.MovementType.Kinematic;

//            grabModel3.selectEntered.AddListener((args) =>
//            {
//                ShowFiberHologram();
//                Rigidbody rb = model3.GetComponent<Rigidbody>();
//                if (rb != null)
//                    rb.isKinematic = true; // يبقى ثابت
//            });

//            grabModel3.selectExited.AddListener((args) =>
//            {
//                HideFiberHologram();
//                Rigidbody rb = model3.GetComponent<Rigidbody>();
//                if (rb != null)
//                    rb.isKinematic = true; // يبقى ثابت بعد ترك Grab
//            });
//            grabModel3.selectExited.AddListener((args) => HideFiberHologram());
//        }

//        GenerateCollidersOnBones();
//    }

//    private void Update()
//    {
//        if (!autoUpdateColliders) return;
//        UpdateCollidersVisibility();
//    }

//    private void LateUpdate()
//    {
//        if (fasicle != null)
//        {
//            fasicle.localPosition = fasicleLocalPos;
//            fasicle.localRotation = fasicleLocalRot;
//            fasicle.localScale = fasicleLocalScale;
//        }
//    }

//    private void GenerateCollidersOnBones()
//    {
//        foreach (Transform bone in muscleRenderer.bones)
//        {
//            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
//            colObj.transform.SetParent(bone);
//            colObj.transform.localPosition = Vector3.zero;
//            colObj.transform.localRotation = Quaternion.identity;
//            colObj.transform.localScale = Vector3.one;

//            if (useCapsuleCollider)
//            {
//                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();
//                cc.height = 0.1f;
//                cc.radius = 0.05f;
//                cc.direction = 2;
//                cc.isTrigger = false;
//            }
//            else
//            {
//                BoxCollider bc = colObj.AddComponent<BoxCollider>();
//                bc.size = Vector3.one * 0.1f;
//                bc.isTrigger = false;
//            }

//            Rigidbody rb = colObj.AddComponent<Rigidbody>();
//            rb.isKinematic = true;
//            colliders.Add(colObj);
//        }
//    }

//    private void UpdateCollidersVisibility()
//    {
//        Bounds muscleBounds = muscleRenderer.bounds;
//        foreach (GameObject col in colliders)
//        {
//            if (col == null) continue;
//            Vector3 colWorldPos = col.transform.position;
//            col.SetActive(muscleBounds.Contains(colWorldPos));
//        }
//    }

//    private void ShowFiberHologram()
//    {
//        if (activeHologram == null && model3 != null)
//        {
//            activeHologram = Instantiate(model3);
//            activeHologram.SetActive(true);

//            Transform xrCamera = Camera.main.transform;
//            activeHologram.transform.position = xrCamera.position + xrCamera.forward * 0.5f;
//            activeHologram.transform.rotation = Quaternion.LookRotation(xrCamera.forward);
//            activeHologram.transform.localScale = Vector3.one * 0.5f; // تكبير الهولوجرام
//        }
//    }

//    private void HideFiberHologram()
//    {
//        if (activeHologram != null)
//        {
//            Destroy(activeHologram);
//            activeHologram = null;
//        }
//    }

//    public void RemoveGrabSetup()
//    {
//        foreach (GameObject c in colliders) Destroy(c);
//        colliders.Clear();
//        if (grabParent != null) Destroy(grabParent);
//    }
//}

//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;
//using System.Collections.Generic;
//using UnityEngine.XR.Interaction.Toolkit.Interactables;

//[RequireComponent(typeof(SkinnedMeshRenderer))]
//public class SkinnedMuscleAutoGrab : MonoBehaviour
//{
//    [Header("References")]
//    public SkinnedMeshRenderer muscleRenderer;

//    [Header("Extra Models")]
//    public GameObject model2;
//    public GameObject model3;

//    [Header("Settings")]
//    public bool useCapsuleCollider = true;
//    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
//    public bool autoUpdateColliders = true;
//    [SerializeField] private Vector3 model3Offset = new Vector3(0, 0, -4.94f);

//    private GameObject grabParent;
//    private List<GameObject> colliders = new List<GameObject>();

//    [SerializeField] private Transform fasicle;

//    private Vector3 fasicleLocalPos;
//    private Quaternion fasicleLocalRot;
//    private Vector3 fasicleLocalScale;

//    // hologram
//    private GameObject hologramInstance;

//    private void Awake()
//    {
//        if (muscleRenderer == null)
//            muscleRenderer = GetComponent<SkinnedMeshRenderer>();

//        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
//        grabParent.transform.SetParent(transform.parent);
//        grabParent.transform.localPosition = transform.localPosition;
//        grabParent.transform.localRotation = Quaternion.Euler(0, 90, 0);
//        grabParent.transform.localScale = Vector3.one * 0.05f;
//        transform.SetParent(grabParent.transform);

//        // Rigidbody
//        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
//        rb.isKinematic = true;

//        // Collider Parent
//        Bounds muscleBounds = muscleRenderer.bounds;
//        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
//        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
//        parentCol.height = muscleBounds.size.z;
//        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
//        parentCol.direction = 2;
//        parentCol.isTrigger = false;

//        // XRGrabInteractable
//        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
//        grab.movementType = movementType;
//        grab.trackPosition = true;
//        grab.trackRotation = true;

//        if (model2 != null && fasicle == null)
//        {
//            fasicle = model2.transform.Find("Fasicle");
//        }

//        if (fasicle != null)
//        {
//            fasicleLocalPos = fasicle.localPosition;
//            fasicleLocalRot = fasicle.localRotation;
//            fasicleLocalScale = fasicle.localScale;
//        }

//        grab.selectEntered.AddListener((args) =>
//        {
//            if (model2 != null && model3 != null)
//            {
//                // نخفي بس "Inner myofibril isolated"
//                Transform isolatedPart = model2.transform.Find("Inner myofibril isolated");
//                if (isolatedPart != null) isolatedPart.gameObject.SetActive(false);

//                // نعرض الموديل الثالث مكانها
//                if (fasicle != null)
//                {
//                    model3.SetActive(true);
//                    model3.transform.SetParent(model2.transform, false);
//                    model3.transform.localPosition = fasicleLocalPos + model3Offset;

//                    SetupModel3Grab(); // نجهزه للـ grab
//                }
//            }
//        });

//        GenerateCollidersOnBones();
//    }

//    private void Update()
//    {
//        if (!autoUpdateColliders) return;
//        UpdateCollidersVisibility();
//    }

//    private void LateUpdate()
//    {
//        if (fasicle != null)
//        {
//            fasicle.localPosition = fasicleLocalPos;
//            fasicle.localRotation = fasicleLocalRot;
//            fasicle.localScale = fasicleLocalScale;
//        }
//    }

//    private void GenerateCollidersOnBones()
//    {
//        foreach (Transform bone in muscleRenderer.bones)
//        {
//            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
//            colObj.transform.SetParent(bone);
//            colObj.transform.localPosition = Vector3.zero;
//            colObj.transform.localRotation = Quaternion.identity;
//            colObj.transform.localScale = Vector3.one;

//            if (useCapsuleCollider)
//            {
//                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();
//                cc.height = 0.1f;
//                cc.radius = 0.05f;
//                cc.direction = 2;
//                cc.isTrigger = false;
//            }
//            else
//            {
//                BoxCollider bc = colObj.AddComponent<BoxCollider>();
//                bc.size = Vector3.one * 0.1f;
//                bc.isTrigger = false;
//            }

//            Rigidbody rb = colObj.AddComponent<Rigidbody>();
//            rb.isKinematic = true;
//            colliders.Add(colObj);
//        }
//    }

//    private void UpdateCollidersVisibility()
//    {
//        Bounds muscleBounds = muscleRenderer.bounds;
//        foreach (GameObject col in colliders)
//        {
//            if (col == null) continue;
//            Vector3 colWorldPos = col.transform.position;
//            col.SetActive(muscleBounds.Contains(colWorldPos));
//        }
//    }

//    public void RemoveGrabSetup()
//    {
//        foreach (GameObject c in colliders) Destroy(c);
//        colliders.Clear();
//        if (grabParent != null) Destroy(grabParent);
//    }

//    // --------- Model3 Setup + Hologram ---------

//    // --------- Model3 Setup + Hologram ---------

//    [SerializeField] private GameObject hologramPrefab; // جهز نسخة Hologram Prefab
//    [SerializeField] private float hologramDistance = 0.5f;
//    [SerializeField] private float hologramScale = 2f;

//    private void SetupModel3Grab()
//    {
//        // Rigidbody
//        Rigidbody rb3 = model3.GetComponent<Rigidbody>();
//        if (rb3 == null) rb3 = model3.AddComponent<Rigidbody>();
//        rb3.isKinematic = true;

//        // Collider
//        if (model3.GetComponent<Collider>() == null)
//        {
//            BoxCollider col = model3.AddComponent<BoxCollider>();
//            col.isTrigger = false;
//        }

//        // Grab
//        XRGrabInteractable grabModel3 = model3.GetComponent<XRGrabInteractable>();
//        if (grabModel3 == null) grabModel3 = model3.AddComponent<XRGrabInteractable>();
//        grabModel3.movementType = XRBaseInteractable.MovementType.Kinematic;

//        // Events
//        grabModel3.selectEntered.AddListener((args) => ShowFiberHologram());
//        grabModel3.selectExited.AddListener((args) => HideFiberHologram());
//    }

//    //private void ShowFiberHologram()
//    //{
//    //    if (hologramPrefab == null) return;

//    //    if (hologramInstance == null)
//    //    {
//    //        // نعمل نسخة من الـ Prefab تبع الهولوجرام
//    //        hologramInstance = Instantiate(hologramPrefab);

//    //        Transform cam = Camera.main.transform;
//    //        hologramInstance.transform.position = cam.position + cam.forward * hologramDistance;
//    //        hologramInstance.transform.rotation = cam.rotation;
//    //        hologramInstance.transform.localScale = Vector3.one * hologramScale;

//    //        // نجعلها شفافة شوي
//    //        foreach (Renderer r in hologramInstance.GetComponentsInChildren<Renderer>())
//    //        {
//    //            foreach (Material m in r.materials)
//    //            {
//    //                m.shader = Shader.Find("Unlit/Color");
//    //                m.color = new Color(0f, 0.7f, 1f, 0.4f); // أزرق شفاف
//    //            }
//    //        }
//    //    }

//    //    hologramInstance.SetActive(true);
//    //}
//    private void ShowFiberHologram()
//    {
//        if (hologramPrefab == null) return;

//        if (hologramInstance == null)
//        {
//            hologramInstance = Instantiate(hologramPrefab);

//            Transform cam = Camera.main.transform;
//            hologramInstance.transform.position = cam.position + cam.forward * hologramDistance;
//            hologramInstance.transform.rotation = cam.rotation;
//            hologramInstance.transform.localScale = Vector3.one * hologramScale;
//        }

//        hologramInstance.SetActive(true);
//    }

//    private void HideFiberHologram()
//    {
//        if (hologramInstance != null)
//            hologramInstance.SetActive(false);
//    }
//}

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(SkinnedMeshRenderer))]
public class SkinnedMuscleAutoGrab : MonoBehaviour
{
    [Header("References")]
    public SkinnedMeshRenderer muscleRenderer;

    [Header("Extra Models")]
    public GameObject model2;
    public GameObject model3;

    [Header("Settings")]
    public bool useCapsuleCollider = true;
    public XRBaseInteractable.MovementType movementType = XRBaseInteractable.MovementType.Kinematic;
    public bool autoUpdateColliders = true;
    [SerializeField] private Vector3 model3Offset = new Vector3(0, 1.7f, -4.34f);

    private GameObject grabParent;
    private List<GameObject> colliders = new List<GameObject>();

    [SerializeField] private Transform fasicle;

    private Vector3 fasicleLocalPos;
    private Quaternion fasicleLocalRot;
    private Vector3 fasicleLocalScale;

    // hologram
    private GameObject hologramInstance;
    [SerializeField] private GameObject hologramPrefab;
    [SerializeField] private float hologramDistance = 0.5f;
    [SerializeField] private float hologramScale = 2f;

    // grab counter
    private int grabCount = 0;

    private void Awake()
    {
        if (muscleRenderer == null)
            muscleRenderer = GetComponent<SkinnedMeshRenderer>();

        grabParent = new GameObject(muscleRenderer.name + "_GrabParent");
        grabParent.transform.SetParent(transform.parent);
        grabParent.transform.localPosition = transform.localPosition;
        grabParent.transform.localRotation = Quaternion.Euler(0, 90, 0);
        grabParent.transform.localScale = Vector3.one * 0.05f;
        transform.SetParent(grabParent.transform);

        // Rigidbody
        Rigidbody rb = grabParent.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        // Collider Parent
        Bounds muscleBounds = muscleRenderer.bounds;
        CapsuleCollider parentCol = grabParent.AddComponent<CapsuleCollider>();
        parentCol.center = grabParent.transform.InverseTransformPoint(muscleBounds.center);
        parentCol.height = muscleBounds.size.z;
        parentCol.radius = Mathf.Max(muscleBounds.size.x, muscleBounds.size.y) / 2f;
        parentCol.direction = 2;
        parentCol.isTrigger = false;

        // XRGrabInteractable
        XRGrabInteractable grab = grabParent.AddComponent<XRGrabInteractable>();
        grab.movementType = movementType;
        grab.trackPosition = true;
        grab.trackRotation = true;

        if (model2 != null && fasicle == null)
        {
            fasicle = model2.transform.Find("Inner myofibril isolated");
        }

        if (fasicle != null)
        {
            fasicleLocalPos = fasicle.localPosition;
            fasicleLocalRot = fasicle.localRotation;
            fasicleLocalScale = fasicle.localScale;
        }

        grab.selectEntered.AddListener((args) =>
        {
            if (model2 != null && model3 != null)
            {

                string[] partsToHide = { "Inner myofibril isolated" };

                // Transform isolatedPart = model2.transform.Find("Inner myofibril isolated");

                foreach (string partName in partsToHide)
                {
                    Transform part = model2.transform.Find(partName);
                    if (part != null)
                    {
                        part.gameObject.SetActive(false);
                    }
                    else
                    {
                        Debug.LogWarning($" {partName}  model2!");
                    }
                }
               // if (isolatedPart != null) isolatedPart.gameObject.SetActive(false);

                if (fasicle != null)
                {
                    model3.SetActive(true);
                    model3.transform.SetParent(model2.transform, false);
                    model3.transform.localPosition = fasicleLocalPos + model3Offset;

                    SetupModel3Grab(); 
                }
            }
        });

        GenerateCollidersOnBones();
    }

    private void Update()
    {
        if (!autoUpdateColliders) return;
        UpdateCollidersVisibility();
    }

    private void LateUpdate()
    {
        if (fasicle != null)
        {
            fasicle.localPosition = fasicleLocalPos;
            fasicle.localRotation = fasicleLocalRot;
            fasicle.localScale = fasicleLocalScale;
        }
    }

    private void GenerateCollidersOnBones()
    {
        foreach (Transform bone in muscleRenderer.bones)
        {
            GameObject colObj = new GameObject(bone.name + "_GrabCollider");
            colObj.transform.SetParent(bone);
            colObj.transform.localPosition = Vector3.zero;
            colObj.transform.localRotation = Quaternion.identity;
            colObj.transform.localScale = Vector3.one;

            if (useCapsuleCollider)
            {
                CapsuleCollider cc = colObj.AddComponent<CapsuleCollider>();
                cc.height = 0.1f;
                cc.radius = 0.05f;
                cc.direction = 2;
                cc.isTrigger = false;
            }
            else
            {
                BoxCollider bc = colObj.AddComponent<BoxCollider>();
                bc.size = Vector3.one * 0.1f;
                bc.isTrigger = false;
            }

            Rigidbody rb = colObj.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            colliders.Add(colObj);
        }
    }

    private void UpdateCollidersVisibility()
    {
        Bounds muscleBounds = muscleRenderer.bounds;
        foreach (GameObject col in colliders)
        {
            if (col == null) continue;
            Vector3 colWorldPos = col.transform.position;
            col.SetActive(muscleBounds.Contains(colWorldPos));
        }
    }

    public void RemoveGrabSetup()
    {
        foreach (GameObject c in colliders) Destroy(c);
        colliders.Clear();
        if (grabParent != null) Destroy(grabParent);
    }

    // --------- Model3 Setup + Hologram ---------

    private void SetupModel3Grab()
    {
        Rigidbody rb3 = model3.GetComponent<Rigidbody>();
        if (rb3 == null) rb3 = model3.AddComponent<Rigidbody>();
        rb3.isKinematic = true;

        if (model3.GetComponent<Collider>() == null)
        {
            BoxCollider col = model3.AddComponent<BoxCollider>();
            col.isTrigger = false;
        }

        XRGrabInteractable grabModel3 = model3.GetComponent<XRGrabInteractable>();
        if (grabModel3 == null) grabModel3 = model3.AddComponent<XRGrabInteractable>();
        grabModel3.movementType = XRBaseInteractable.MovementType.Kinematic;

        grabModel3.selectEntered.AddListener((args) => OnGrabModel3());
    }

    private void OnGrabModel3()
    {
        grabCount++;

        if (grabCount == 2) 
        {
            ShowFiberHologram();
        }
    }

    private void ShowFiberHologram()
    {
        if (hologramPrefab == null) return;

        if (hologramInstance == null)
        {
            hologramInstance = Instantiate(hologramPrefab);
            Transform cam = Camera.main.transform;
            hologramInstance.transform.position = cam.position + cam.forward * hologramDistance;
            hologramInstance.transform.rotation = cam.rotation;
           // hologramInstance.transform.localScale = Vector3.one * hologramScale;
        }

        hologramInstance.SetActive(true);
    }
}
