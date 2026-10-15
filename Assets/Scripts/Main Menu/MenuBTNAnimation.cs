
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonAnimation : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        animator.SetBool("selected", true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        animator.SetBool("selected", false);
        animator.SetBool("pressed", false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        animator.SetBool("pressed", true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        animator.SetBool("pressed", false);
    }
}
