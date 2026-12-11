using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TitleMenuButton : Button
{
    private bool pointerInside;

    public override void OnPointerEnter(PointerEventData eventData)
    {
        pointerInside = true;
        base.OnPointerEnter(eventData);
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;
        base.OnPointerExit(eventData);
    }

    protected override void OnDisable()
    {
        pointerInside = false;
        base.OnDisable();
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        // A focused button should still respond when the mouse moves over it.
        if (state == SelectionState.Selected && pointerInside)
            state = SelectionState.Highlighted;

        base.DoStateTransition(state, instant);
    }
}
