using UnityEngine;
using UnityEngine.EventSystems;

namespace KurirRobot
{
    public sealed class CourierCard : MonoBehaviour, IPointerClickHandler, IBeginDragHandler,
        IDragHandler, IEndDragHandler, IDropHandler
    {
        private CourierView view;
        private CourierGame game;
        private Direction? paletteDirection;
        private Direction? draggedDirection;
        private int slot;

        internal void Bind(CourierView owner, CourierGame game, Direction? direction, int index)
        {
            view = owner;
            this.game = game;
            paletteDirection = direction;
            slot = index;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                game.ClickCard(paletteDirection, slot);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            var direction = paletteDirection ?? game.CommandAt(slot);
            if (direction.HasValue && game.CanDrag(direction.Value, slot))
            {
                draggedDirection = direction;
                view.DragCard(draggedDirection.Value, eventData.position);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (draggedDirection.HasValue)
                view.MoveDragCard(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (draggedDirection.HasValue)
                view.HideDragCard();
            draggedDirection = null;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (slot < 0 || eventData.pointerDrag == null)
                return;

            var source = eventData.pointerDrag.GetComponent<CourierCard>();
            if (source != null && source.draggedDirection.HasValue &&
                game.PlaceCard(source.draggedDirection.Value, source.slot, slot))
                view.PlayCardDrop();
        }
    }
}
