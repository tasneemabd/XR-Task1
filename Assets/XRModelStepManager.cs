//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;

//public class XRModelStepManager : MonoBehaviour


//{
//    [Header("Models")]
//    public GameObject model1; // الشخص كامل
//    public GameObject model2; // العضلة
//   // public GameObject model3; // تفاصيل العضلة



//    public Animator personAnimator;
//    public Animator muscleAnimator;
//   // public Animator detailAnimator;

//    void ShowStep(int s)
//    {

//            if (s == 1 && personAnimator) personAnimator.SetTrigger("Play");
//            if (s == 2 && muscleAnimator) muscleAnimator.SetTrigger("Play");
//          //  if (s == 3 && detailAnimator) detailAnimator.SetTrigger("Play");

//    }

//    private int currentStep = 0;

//    // تربطه بزر UI
//    public void NextModel()
//    {
//        currentStep++;
//        if (currentStep > 3) currentStep = 1; // يرجع للأول بعد الأخير

//        // تفعيل/إخفاء الموديلات حسب الخطوة
//        model1.SetActive(currentStep == 1);
//        model2.SetActive(currentStep == 2);
//       // model3.SetActive(currentStep == 3);
//    }

//    // لتجربة البداية
//    void Start()
//    {
//        currentStep = 1;
//        model1.SetActive(true);
//        model2.SetActive(false);
//      //  model3.SetActive(false);
//    }
//}
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRModelStepManager : MonoBehaviour
{
    [Header("Models")]
    public GameObject model1; 
    public GameObject model2; 

    [Header("Interactable (assign the MuscleHit object here)")]
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable muscleInteractable; 

    [Header("Animators (optional)")]
    public Animator personAnimator;
    public Animator muscleAnimator;

    private void Start()
    {
        model1.SetActive(true);
        model2.SetActive(false);

        if (muscleInteractable != null)
        {
            muscleInteractable.hoverEntered.AddListener(OnMuscleHover);     
            muscleInteractable.selectEntered.AddListener(OnMuscleSelected);  
        }
        else
        {
            Debug.LogWarning("muscleInteractable    Inspector!");
        }
    }

    public void OnMuscleHover(HoverEnterEventArgs args)
    {
         ShowMuscleModel();
    }


    public void OnMuscleSelected(SelectEnterEventArgs args)
    {
        ShowMuscleModel();
    }

    void ShowMuscleModel()
    {
        model1.SetActive(false);
        model2.SetActive(true);

        if (muscleAnimator != null) muscleAnimator.SetTrigger("Play");
    }

    private void OnDestroy()
    {
        if (muscleInteractable != null)
        {
            muscleInteractable.hoverEntered.RemoveListener(OnMuscleHover);
            muscleInteractable.selectEntered.RemoveListener(OnMuscleSelected);
        }
    }
}

