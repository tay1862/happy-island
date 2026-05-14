using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HappyIsland.UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Visuals")]
        public Image backgroundImage;
        public Image handleImage;
        public float handleRange = 50f;

        [Header("Settings")]
        public bool snapToPosition = false;
        public Vector2 deadZone = new Vector2(0.1f, 0.1f);

        private Vector2 input = Vector2.zero;
        private Vector2 origin;
        private RectTransform backgroundRect;
        private RectTransform handleRect;
        private bool isDragging = false;

        public System.Action<Vector2> OnJoystickInput;

        void Start()
        {
            backgroundRect = backgroundImage.GetComponent<RectTransform>();
            handleRect = handleImage.GetComponent<RectTransform>();
            origin = backgroundRect.anchoredPosition;
            
            // Hide initially
            backgroundImage.enabled = false;
            handleImage.enabled = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isDragging = true;
            
            if (snapToPosition)
            {
                backgroundRect.anchoredPosition = eventData.position;
            }
            
            backgroundImage.enabled = true;
            handleImage.enabled = true;
            
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            Vector2 position = RectTransformUtility.WorldToScreenPoint(null, backgroundRect.position);
            Vector2 radius = backgroundRect.sizeDelta / 2;
            Vector2 touchPosition = eventData.position - position;

            // Calculate input
            input = new Vector2(
                touchPosition.x / radius.x,
                touchPosition.y / radius.y
            );

            // Clamp to circle
            input = Vector2.ClampMagnitude(input, 1f);

            // Apply deadzone
            if (Mathf.Abs(input.x) < deadZone.x) input.x = 0;
            if (Mathf.Abs(input.y) < deadZone.y) input.y = 0;

            // Update handle position
            handleRect.anchoredPosition = input * handleRange;

            // Send input
            OnJoystickInput?.Invoke(input);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isDragging = false;
            input = Vector2.zero;
            
            // Reset handle
            handleRect.anchoredPosition = Vector2.zero;
            
            if (snapToPosition)
            {
                backgroundRect.anchoredPosition = origin;
            }

            // Send zero input
            OnJoystickInput?.Invoke(input);
            
            // Hide
            backgroundImage.enabled = false;
            handleImage.enabled = false;
        }

        public Vector2 GetInput()
        {
            return input;
        }
    }
}
