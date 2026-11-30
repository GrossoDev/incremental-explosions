using System;
using Battle.Model;
using Battle.View;

namespace Battle.Presentation
{
    public class EntityPresenter
    {
        protected Entity model;
        protected EntityView view;
        private GridToPresenterConverter gridToPresenterConverter = new GridToPresenterConverter();

        public EntityPresenter(Entity model, EntityView view)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.view.SetPresenter(this);

            this.model.PositionChanged += UpdatePosition;
            this.model.DirectionChanged += UpdateDirection;
            this.model.Destroyed += EntityDestroyed;

            UpdatePosition(this.model.GetPosition());
            UpdateDirection(this.model.GetDirection());
        }

        public void Tick()
        {
            model.Tick();
        }

        public void UpdatePosition(GridPosition newPosition)
        {
            PresenterPosition presenterPosition = gridToPresenterConverter.ToPresenterPosition(newPosition);
            view.UpdatePosition(presenterPosition);
        }

        public void UpdateDirection(GridDirection newDirection)
        {
            PresenterDirection presenterDirection = gridToPresenterConverter.ToPresenterDirection(newDirection);
            view.UpdateDirection(presenterDirection);
        }

        public void EntityDestroyed()
        {
            UnsubscribeFromModel();
            view.EntityDestroyed();
        }

        protected virtual void UnsubscribeFromModel()
        {
            model.PositionChanged -= UpdatePosition;
            model.DirectionChanged -= UpdateDirection;
            model.Destroyed -= EntityDestroyed;
        }
    }
}
