using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MuscleGrabSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject musclePrefab;   // النسخة الجاهزة (Prefab)
    public GameObject originalMuscle; // العضلة الأصلية جوة FBX

    private GameObject spawnedMuscle;

    public void OnGrab(SelectEnterEventArgs args)
    {
        // اخفي العضلة الأصلية
        if (originalMuscle != null)
            originalMuscle.SetActive(false);

        // انشئ نسخة جديدة قابلة للسحب
        if (spawnedMuscle == null)
        {
            spawnedMuscle = Instantiate(musclePrefab, transform.position, transform.rotation);
        }
    }

    public void OnRelease(SelectExitEventArgs args)
    {
        // تقدر تحدد شو يصير لما تترك العضلة
        Debug.Log("Muscle released!");
    }
}
