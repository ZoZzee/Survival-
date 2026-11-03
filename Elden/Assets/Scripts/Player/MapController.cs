using UnityEngine;

public class MapController : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    public void Svich()
    {
        if(canvasGroup.alpha != 1)
        {
            Enable();
        }
        else
        {
            Disable();
        }
    }
    private void Enable()
    {
        canvasGroup.alpha = 1f;
    }
    private void Disable()
    {
        canvasGroup.alpha = 0f;
    }

}
