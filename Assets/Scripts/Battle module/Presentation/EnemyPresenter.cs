using Battle.Model;
using Battle.View;

namespace Battle.Presentation
{
    public class EnemyPresenter : EntityPresenter
    {
        public EnemyPresenter(Enemy model, EntityView view) : base(model, view)
        {
            model.BeforeMove += NotifyBeforeMove;
            model.Damaged += NotifyDamaged;
        }

        protected override void UnsubscribeFromModel()
        {
            base.UnsubscribeFromModel();

            Enemy enemy = GetModel();
            enemy.BeforeMove -= NotifyBeforeMove;
            enemy.Damaged -= NotifyDamaged;
        }

        public Enemy GetModel()
        {
            return (Enemy)model;
        }

        private EnemyView GetView()
        {
            return (EnemyView)view;
        }

        public void NotifyBeforeMove()
        {
            GetView().PlayBeforeMoveAnimation();
        }

        public void NotifyAfterMove()
        {
            GetView().PlayAfterMoveAnimation();
        }

        public float GetHealthRatio()
        {
            return GetModel().GetHealthRatio();
        }

        public void NotifyDamaged(int damage)
        {
            GetView().UpdateHealth(GetHealthRatio());
            GetView().PlayDamageAnimation(damage);
        }
    }
}

