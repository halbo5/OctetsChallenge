using _Scripts._Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts
{
    public class DragCartes : MonoBehaviour
    {

        private Vector2 previousMousePosition;
        private bool _isDragging;

        // Callback pour la position de la souris
        public void OnMouseMove(InputAction.CallbackContext context)
        {
            if (context.performed && _isDragging)
            {
                Vector2 currentMousePosition = context.ReadValue<Vector2>();
                Vector2 mouseDelta = currentMousePosition - previousMousePosition;
                previousMousePosition = currentMousePosition;
                MoveObject(mouseDelta);
            }
        }
        public void OnMouseClick(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                _isDragging = true;
                previousMousePosition = Mouse.current.position.ReadValue();
                EventsManager.evtCartesDeplacees?.Invoke();
            }
            else if (context.canceled)
            {
                _isDragging = false;
            }
        }

        private void MoveObject(Vector2 mouseDelta)
        {
            // Conserver uniquement le déplacement horizontal
            Vector3 newPosition = transform.localPosition;
            newPosition.x += mouseDelta.x;
            transform.localPosition = newPosition;
        }
    }
}

