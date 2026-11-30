using System;
using System.Collections.Generic;
using Battle.Model;
using Battle.View;

namespace Battle.Presentation
{
    public class EntityPresenterFactory
    {
        private readonly Dictionary<Type, Func<Entity, EntityView, EntityPresenter>> presenterFactories =
            new Dictionary<Type, Func<Entity, EntityView, EntityPresenter>>
            {
                { typeof(Player), (entity, view) => new PlayerPresenter((Player)entity, view) },
                { typeof(Enemy), (entity, view) => new EnemyPresenter((Enemy)entity, view) },
                { typeof(Entity), (entity, view) => new EntityPresenter(entity, view) }
            };

        public EntityPresenter Create(Entity entity, EntityView view)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Type currentType = entity.GetType();

            while (currentType != null)
            {
                if (presenterFactories.TryGetValue(currentType, out var factory))
                    return factory(entity, view);

                currentType = currentType.BaseType;
            }

            throw new InvalidOperationException($"No presenter factory registered for {entity.GetType().Name}.");
        }
    }
}
