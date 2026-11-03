using UnityEngine;
using UnityEngine.EventSystems;


public class FiltersPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        animator.SetBool("isOpen", true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        animator.SetBool("isOpen", false);
    }
}
