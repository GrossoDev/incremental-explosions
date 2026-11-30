using Battle.Model;
using Battle.View;

namespace Battle.Presentation
{
    public class PlayerPresenter : EntityPresenter
    {
        public PlayerPresenter(Player model, EntityView view) : base(model, view)
        {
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

        public float GetTorchRange()
        {
            return GetModel().GetTorchRange();
        }

        public float GetTorchIntensity()
        {
            return GetModel().GetTorchIntensity();
        }
    }
}
