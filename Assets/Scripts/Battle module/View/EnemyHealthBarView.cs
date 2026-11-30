using UnityEngine;
using UnityEngine.UI;

namespace Battle.View
{
    public class EnemyHealthBarView : MonoBehaviour
    {
        [SerializeField] private float width = 0.8f;
        [SerializeField] private float height = 0.06f;
        [SerializeField] private float verticalOffset = 0.45f;
        [SerializeField] private float fallbackHeight = 1.8f;
        [SerializeField] private Color fullHealthColor = new Color(0.2f, 0.85f, 0.25f, 1f);
        [SerializeField] private Color lowHealthColor = new Color(0.9f, 0.2f, 0.2f, 1f);
        [SerializeField] private bool hideWhenFull = false;

        private EnemyView enemyView;
        private Transform canvasTransform;
        private RectTransform fillRect;
        private Image fillImage;
        private Camera mainCamera;
        private float currentRatio = 1f;

        private void Start()
        {
            enemyView = GetComponentInParent<EnemyView>();
            if (enemyView == null)
                return;

            enemyView.HealthChanged += UpdateBar;
            CreateHealthBar();

            if (enemyView.GetPresenter() != null)
                UpdateBar(enemyView.GetPresenter().GetHealthRatio());

            UpdateVisibility();
        }

        private void LateUpdate()
        {
            if (canvasTransform == null)
                return;

            UpdateVisibility();

            if (!canvasTransform.gameObject.activeSelf)
                return;

            if (mainCamera == null)
                mainCamera = Camera.main;

            if (mainCamera != null)
                canvasTransform.rotation = mainCamera.transform.rotation;
        }

        private void OnDestroy()
        {
            if (enemyView != null)
                enemyView.HealthChanged -= UpdateBar;
        }

        private void CreateHealthBar()
        {
            GameObject canvasObject = new GameObject("HealthBarCanvas");
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, CalculateBarHeight(), 0f);
            canvasObject.transform.localScale = Vector3.one * 0.01f;

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(width * 100f, height * 100f);
            canvasTransform = canvasObject.transform;

            CreateFill(canvasObject.transform);
        }

        private void CreateFill(Transform parent)
        {
            GameObject fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(parent, false);

            fillImage = fillObject.AddComponent<Image>();
            fillImage.color = fullHealthColor;

            fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }

        private float CalculateBarHeight()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return fallbackHeight;

            float maxY = float.MinValue;
            foreach (Renderer r in renderers)
            {
                if (r.bounds.max.y > maxY)
                    maxY = r.bounds.max.y;
            }

            return (maxY - transform.position.y) + verticalOffset;
        }

        private void UpdateBar(float ratio)
        {
            currentRatio = Mathf.Clamp01(ratio);

            if (fillRect != null)
                fillRect.anchorMax = new Vector2(currentRatio, 1f);

            if (fillImage != null)
                fillImage.color = Color.Lerp(lowHealthColor, fullHealthColor, currentRatio);

            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            if (canvasTransform == null)
                return;

            bool inTorchRadius = TorchLightView.ActiveInstance != null
                && TorchLightView.ActiveInstance.IsPositionInRange(transform.position);

            bool shouldShow = inTorchRadius && (!hideWhenFull || currentRatio < 0.999f);

            if (canvasTransform.gameObject.activeSelf != shouldShow)
                canvasTransform.gameObject.SetActive(shouldShow);
        }
    }
}
