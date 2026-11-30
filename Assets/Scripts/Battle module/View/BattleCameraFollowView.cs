using UnityEngine;

namespace Battle.View
{
    [RequireComponent(typeof(Camera))]
    public class BattleCameraFollowView : MonoBehaviour
    {
        public static BattleCameraFollowView ActiveInstance { get; private set; }

        [SerializeField] private float orthographicSize = 7.5f;
        [SerializeField] private float followSpeed = 8f;
        [SerializeField] private float cameraHeight = 10f;

        private Camera targetCamera;
        private Transform target;
        private int arenaWidth;
        private int arenaHeight;
        private bool arenaConfigured;
        private bool hasSnappedToTarget;

        private void Awake()
        {
            ActiveInstance = this;
            targetCamera = GetComponent<Camera>();
        }

        private void OnDestroy()
        {
            if (ActiveInstance == this)
                ActiveInstance = null;
        }

        public void ConfigureArena(int width, int height, float heightOffset)
        {
            arenaWidth = width;
            arenaHeight = height;
            arenaConfigured = true;

            if (heightOffset > 0f)
                cameraHeight = heightOffset;

            if (targetCamera != null)
                targetCamera.orthographicSize = orthographicSize;

            if (target != null)
            {
                SnapToTarget();
            }
            else
            {
                transform.position = new Vector3((width - 1) / 2f, cameraHeight, (height - 1) / 2f);
            }
        }

        public void SetTarget(Transform followTarget)
        {
            target = followTarget;

            if (arenaConfigured && target != null)
                SnapToTarget();
        }

        private void LateUpdate()
        {
            if (!arenaConfigured || target == null || targetCamera == null)
                return;

            Vector3 desired = GetClampedPosition(target.position);

            if (!hasSnappedToTarget)
            {
                transform.position = desired;
                hasSnappedToTarget = true;
                return;
            }

            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSpeed);
        }

        private void SnapToTarget()
        {
            if (target == null || targetCamera == null)
                return;

            transform.position = GetClampedPosition(target.position);
            hasSnappedToTarget = true;
        }

        private Vector3 GetClampedPosition(Vector3 targetPosition)
        {
            float halfHeight = targetCamera.orthographicSize;
            float halfWidth = halfHeight * targetCamera.aspect;

            float centerX = (arenaWidth - 1) / 2f;
            float centerZ = (arenaHeight - 1) / 2f;

            float minX = -0.5f + halfWidth;
            float maxX = (arenaWidth - 0.5f) - halfWidth;
            float minZ = -0.5f + halfHeight;
            float maxZ = (arenaHeight - 0.5f) - halfHeight;

            float x = minX >= maxX ? centerX : Mathf.Clamp(targetPosition.x, minX, maxX);
            float z = minZ >= maxZ ? centerZ : Mathf.Clamp(targetPosition.z, minZ, maxZ);

            return new Vector3(x, cameraHeight, z);
        }
    }
}
