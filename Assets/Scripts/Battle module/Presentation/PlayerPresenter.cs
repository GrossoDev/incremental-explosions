using Battle.Model;
using Battle.View;

namespace Battle.Presentation
{
    public class PlayerPresenter : EntityPresenter
    {
        public PlayerPresenter(Player model, EntityView view) : base(model, view)
        {
            model.Attacked += NotifyAttacked;
        }

        protected override void UnsubscribeFromModel()
        {
            base.UnsubscribeFromModel();
            GetModel().Attacked -= NotifyAttacked;
        }

        public void GoUp()
        {
            GetModel().MoveInDirection(GridDirection.Up);
        }

        public void GoDown()
        {
            GetModel().MoveInDirection(GridDirection.Down);
        }

        public void GoLeft()
        {
            GetModel().MoveInDirection(GridDirection.Left);
        }

        public void GoRight()
        {
            GetModel().MoveInDirection(GridDirection.Right);
        }

        public Player GetModel()
        {
            return (Player)model;
        }

        private PlayerView GetView()
        {
            return (PlayerView)view;
        }

        public float GetTorchRange()
        {
            return GetModel().GetTorchRange();
        }

        public float GetTorchIntensity()
        {
            return GetModel().GetTorchIntensity();
        }

        public bool IsStunned()
        {
            return GetModel().IsStunned();
        }

        public void NotifyAttacked()
        {
            GetView().PlayAttackAnimation();
        }
    }
}
