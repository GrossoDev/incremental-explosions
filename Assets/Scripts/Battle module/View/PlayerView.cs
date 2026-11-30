using System;
using Battle.Presentation;
using UnityEngine;

namespace Battle.View
{
    public class PlayerView : EntityView
    {
        [SerializeField] private TorchLightView torchLightView;
        [SerializeField] private float arrivalThreshold = 0.01f;

        public event Action BeforeMove;
        public event Action AfterMove;
        public event Action Attacked;

        private bool isMoving;

        private void Awake()
        {
            if (torchLightView == null)
                torchLightView = GetComponentInChildren<TorchLightView>();
        }

        private void Start()
        {
            SyncTorchLight();
            BattleCameraFollowView.ActiveInstance?.SetTarget(transform);
        }

        protected override void Update()
        {
            base.Update();
            SyncTorchLight();

            if (!isMoving)
                return;

            float sqrDistance = (transform.position - targetPosition).sqrMagnitude;
            if (sqrDistance <= arrivalThreshold * arrivalThreshold)
            {
                transform.position = targetPosition;
                isMoving = false;
                AfterMove?.Invoke();
            }
        }

        public override void UpdatePosition(PresenterPosition newPosition)
        {
            bool wasInitialized = positionInitialized;
            base.UpdatePosition(newPosition);

            if (!wasInitialized)
                return;

            float sqrDistance = (transform.position - targetPosition).sqrMagnitude;
            if (sqrDistance > arrivalThreshold * arrivalThreshold)
            {
                isMoving = true;
                BeforeMove?.Invoke();
            }
        }

        public PlayerPresenter GetPresenter()
        {
            return (PlayerPresenter)presenter;
        }

        public void PlayAttackAnimation()
        {
            Attacked?.Invoke();
        }

        public bool IsStunned()
        {
            return presenter != null && GetPresenter().IsStunned();
        }

        private void SyncTorchLight()
        {
            if (torchLightView == null || presenter == null)
                return;

            PlayerPresenter playerPresenter = GetPresenter();
            torchLightView.SetLightProfile(playerPresenter.GetTorchRange(), playerPresenter.GetTorchIntensity());
        }
    }
}
