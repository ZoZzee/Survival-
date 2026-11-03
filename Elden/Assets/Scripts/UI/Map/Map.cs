using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Map : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] GameObject mapPointPrefab;
    [SerializeField] GameObject mapPointsContainer;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            GameObject newMapPoiter = Instantiate(mapPointPrefab, mapPointsContainer.transform);
            Image newMapPoiterImage = newMapPoiter.GetComponent<Image>();
            newMapPoiterImage.raycastTarget = false;

            newMapPoiter.transform.position = eventData.position + new Vector2(0, 350);
            newMapPoiter.transform.LeanMoveY(eventData.position.y, 1.5f).setEaseOutBounce().setOnComplete(() =>
            {
                newMapPoiterImage.raycastTarget = true;
            });
        }
    }
}
