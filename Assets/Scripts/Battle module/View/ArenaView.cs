using Battle.Presentation;
using UnityEngine;

namespace Battle.View
{
    public class ArenaView : MonoBehaviour
    {
        [SerializeField] GameObject tilePrefab;
        [SerializeField] Transform tilesParent;
        [SerializeField] private Vector3 cameraOffset;

        private ArenaPresenter presenter;

        public void SetPresenter(ArenaPresenter arenaPresenter)
        {
            presenter = arenaPresenter;
        }

        public void Initialize()
        {
            int width = presenter.GetWidth();
            int height = presenter.GetHeight();

            CreateFloor(width, height);
            FitCameraToArena(width, height);
        }

        private void CreateFloor(int width, int height)
        {
            Vector3 center = new Vector3((width - 1) / 2f, 0f, (height - 1) / 2f);
            GameObject floor = Instantiate(tilePrefab, center, Quaternion.identity, tilesParent);
            floor.transform.localScale = new Vector3(width * 0.1f, 1f, height * 0.1f);
        }

        private void FitCameraToArena(int width, int height)
        {
            GameObject cameraGO = GameObject.FindGameObjectWithTag("MainCamera");
            if (cameraGO == null)
                return;

            BattleCameraFollowView cameraFollow = cameraGO.GetComponent<BattleCameraFollowView>();
            if (cameraFollow == null)
                cameraFollow = cameraGO.AddComponent<BattleCameraFollowView>();

            cameraFollow.ConfigureArena(width, height, cameraOffset.y);
        }
    }
}