using UnityEngine;

public class XRModelNavigationButton : MonoBehaviour
{
    public XRModelManagerWithButtons navigator; 
    public bool isNext = true;

    public void OnButtonPressed()
    {
        Debug.Log("Button pressed! CurrentIndex = " + navigator.currentIndex);
        if (navigator == null) return;

        int newIndex = navigator.currentIndex + (isNext ? 1 : -1);
        newIndex = Mathf.Clamp(newIndex, 0, navigator.models.Count - 1);
        Debug.Log("Switching to index: " + newIndex);

        navigator.ShowModel(newIndex);
    }
}
