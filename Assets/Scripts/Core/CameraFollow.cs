using UnityEngine;

namespace HappyIsland.Core
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;

        [Header("Follow Settings")]
        public Vector3 offset = new Vector3(0, 15, -10);
        public float followSpeed = 5f;
        public float rotationSpeed = 3f;

        [Header("Mobile Settings")]
        public bool enableZoom = true;
        public float minZoom = 5f;
        public float maxZoom = 25f;
        public float zoomSpeed = 2f;

        [Header("Boundaries")]
        public bool clampToIsland = true;
        public Vector2 islandCenter = Vector2.zero;
        public float islandRadius = 100f;

        private float currentZoom;
        private Vector3 targetPosition;
        private float pinchStartDistance;

        void Start()
        {
            currentZoom = offset.magnitude;
        }

        void LateUpdate()
        {
            if (target == null) return;

            HandleInput();
            UpdatePosition();
        }

        void HandleInput()
        {
            if (!enableZoom) return;

            // Mouse scroll
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                currentZoom = Mathf.Clamp(currentZoom - scroll * zoomSpeed * 10f, minZoom, maxZoom);
            }

            // Touch pinch zoom
            if (Input.touchCount == 2)
            {
                Touch touch1 = Input.GetTouch(0);
                Touch touch2 = Input.GetTouch(1);

                if (touch1.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
                {
                    pinchStartDistance = Vector2.Distance(touch1.position, touch2.position);
                }
                else if (touch1.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
                {
                    float currentDistance = Vector2.Distance(touch1.position, touch2.position);
                    float delta = currentDistance - pinchStartDistance;
                    
                    currentZoom = Mathf.Clamp(currentZoom - delta * 0.01f, minZoom, maxZoom);
                    pinchStartDistance = currentDistance;
                }
            }
        }

        void UpdatePosition()
        {
            // Calculate desired position
            Vector3 desiredOffset = offset.normalized * currentZoom;
            targetPosition = target.position + desiredOffset;

            // Smooth follow
            transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

            // Look at target
            Vector3 lookPos = target.position;
            lookPos.y = transform.position.y; // Keep horizontal rotation
            transform.LookAt(lookPos);

            // Clamp to island boundaries
            if (clampToIsland)
            {
                Vector2 pos2D = new Vector2(transform.position.x, transform.position.z);
                float distance = Vector2.Distance(pos2D, islandCenter);
                
                if (distance > islandRadius)
                {
                    Vector2 clampedPos = islandCenter + (pos2D - islandCenter).normalized * islandRadius;
                    transform.position = new Vector3(clampedPos.x, transform.position.y, clampedPos.y);
                }
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void SetZoom(float zoom)
        {
            currentZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        }

        public void Shake(float duration, float magnitude)
        {
            StartCoroutine(ShakeCoroutine(duration, magnitude));
        }

        System.Collections.IEnumerator ShakeCoroutine(float duration, float magnitude)
        {
            Vector3 originalPosition = transform.position;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                float z = Random.Range(-1f, 1f) * magnitude;

                transform.position = originalPosition + new Vector3(x, y, z);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = originalPosition;
        }
    }
}
