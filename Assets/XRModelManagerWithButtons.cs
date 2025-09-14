using UnityEngine;

using System.Collections;
using System.Collections.Generic;

public class XRModelManagerWithButtons : MonoBehaviour
{
    [Header("Models (Order Matters)")]
    public List<GameObject> models = new List<GameObject>();

    [Header("Fade Settings")]
    public float fadeDuration = 1f;

    [Header("Button Settings")]
    public GameObject nextButtonPrefab;
    public GameObject backButtonPrefab;
    public Vector3 buttonOffset = new Vector3(0.3f, -0.5f, 0f); 

    [HideInInspector]
    public int currentIndex = 0;

    private GameObject nextButtonInstance;
    private GameObject backButtonInstance;

    private void Start()
    {
        // تأكد أن فقط الموديل الأول ظاهر
        for (int i = 0; i < models.Count; i++)
        {
            models[i].SetActive(i == 0);
            SetAlpha(models[i], i == 0 ? 1f : 0f);
        }

        // إنشاء الأزرار وربطها بالموديل الحالي
        CreateButtons();
        UpdateButtonPositions();
        UpdateButtonVisibility();

        foreach (GameObject model in models)
        {
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab = model.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grab != null)
            {
                grab.activated.AddListener((args) => OnGrabModel(model));
            }
        }
    }

    private void Update()
    {
        UpdateButtonPositions();
    }

    private void CreateButtons()
    {
        if (nextButtonPrefab != null)
        {
            nextButtonInstance = Instantiate(nextButtonPrefab, transform);
            XRModelNavigationButton nextScript = nextButtonInstance.AddComponent<XRModelNavigationButton>();
            nextScript.navigator = this;
            nextScript.isNext = true;

            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab = nextButtonInstance.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            grab.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Kinematic;
        }

        if (backButtonPrefab != null)
        {
            backButtonInstance = Instantiate(backButtonPrefab, transform);
            XRModelNavigationButton backScript = backButtonInstance.AddComponent<XRModelNavigationButton>();
            backScript.navigator = this;
            backScript.isNext = false;

            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab = backButtonInstance.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            grab.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Kinematic;
        }
    }

    private void UpdateButtonPositions()
    {
        if (currentIndex < 0 || currentIndex >= models.Count) return;

        Transform target = models[currentIndex].transform;

        if (nextButtonInstance != null)
            nextButtonInstance.transform.position = target.position + buttonOffset;
        if (backButtonInstance != null)
            backButtonInstance.transform.position = target.position + new Vector3(-buttonOffset.x, buttonOffset.y, buttonOffset.z);
    }

    private void UpdateButtonVisibility()
    {
        if (nextButtonInstance != null)
            nextButtonInstance.SetActive(currentIndex < models.Count - 1);
        if (backButtonInstance != null)
            backButtonInstance.SetActive(currentIndex > 0);
    }

    private void OnGrabModel(GameObject grabbedModel)
    {
        int index = models.IndexOf(grabbedModel);
        if (index < 0) return;

        int nextIndex = (index + 1) < models.Count ? index + 1 : index;
        if (nextIndex != index)
        {
            StartCoroutine(Transition(models[index], models[nextIndex]));
            currentIndex = nextIndex;
            UpdateButtonVisibility();
        }
    }

    public void ShowModel(int index)
    {
        if (index < 0 || index >= models.Count) return;

        StartCoroutine(Transition(models[currentIndex], models[index]));
        currentIndex = index;
        UpdateButtonVisibility();
    }

    private IEnumerator Transition(GameObject fromModel, GameObject toModel)
    {
        toModel.SetActive(true);

        Renderer[] fromRenderers = fromModel.GetComponentsInChildren<Renderer>();
        Renderer[] toRenderers = toModel.GetComponentsInChildren<Renderer>();

        List<Material> fromMats = new List<Material>();
        List<Material> toMats = new List<Material>();

        foreach (Renderer r in fromRenderers)
            fromMats.AddRange(r.materials);

        foreach (Renderer r in toRenderers)
        {
            toMats.AddRange(r.materials);
            foreach (Material m in r.materials)
                SetupMaterialForFade(m);
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            SetAlpha(fromMats, Mathf.Lerp(1f, 0f, t));
            SetAlpha(toMats, Mathf.Lerp(0f, 1f, t));

            yield return null;
        }

        SetAlpha(fromMats, 0f);
        SetAlpha(toMats, 1f);

        fromModel.SetActive(false);
    }

    private void SetAlpha(GameObject obj, float alpha)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            foreach (Material m in r.materials)
            {
                SetupMaterialForFade(m);
                if (m.HasProperty("_Color"))
                {
                    Color c = m.color;
                    c.a = alpha;
                    m.color = c;
                }
            }
        }
    }

    private void SetAlpha(List<Material> mats, float alpha)
    {
        foreach (Material m in mats)
        {
            if (m.HasProperty("_Color"))
            {
                Color c = m.color;
                c.a = alpha;
                m.color = c;
            }
        }
    }

    private void SetupMaterialForFade(Material mat)
    {
        mat.SetFloat("_Mode", 2); // Fade
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
    }
}
