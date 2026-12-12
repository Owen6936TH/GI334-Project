using UnityEngine;
using UnityEngine.EventSystems;

public class WorkshopDropTarget : MonoBehaviour, IDropHandler
{
    private WorkshopPanel panel;
    private int recipeIndex;

    public void Bind(WorkshopPanel workshop, int index)
    {
        panel = workshop;
        recipeIndex = index;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent(out UnitDrag drag))
            panel.AssignWorker(recipeIndex, drag);
    }
}
