using System;
using System.Collections.Generic;
using System.Linq;

namespace Battle.Model
{
    public abstract class Entity
    {
        protected Cell occupiedCell;
        protected GridDirection direction;
        protected long ticksElapsedSinceSpawn;
        protected CollisionHandlerBase collisionHandler;
        private List<OneshotAction> oneshotActions = new List<OneshotAction>();
        private List<RecurringAction> recurringActions = new List<RecurringAction>();

        public event Action<GridPosition> PositionChanged;
        public event Action<GridDirection> DirectionChanged;
        public event Action Destroyed;

        protected Entity(Cell cell, GridDirection direction, CollisionHandlerBase collisionHandler)
        {
            this.occupiedCell = cell;
            this.direction = direction;
            this.collisionHandler = collisionHandler;
            this.ticksElapsedSinceSpawn = 0;

            cell.AddEntity(this);
            GetArena().EntityCreated(this);

            CollideOtherEntitiesInSameCell();
        }

        public virtual void Tick()
        {
            var currentOneshotActions = oneshotActions.ToArray();

            foreach (var oneshotAction in currentOneshotActions)
            {
                long callDue = oneshotAction.ticksBeforeCall + oneshotAction.createdAt;

                if (callDue < ticksElapsedSinceSpawn)
                {
                    oneshotAction.action.Invoke();
                    oneshotActions.Remove(oneshotAction);
                }
            }

            foreach (var recurringAction in recurringActions)
            {
                long nextCallDue = recurringAction.ticksBetweenCalls + recurringAction.lastCall;

                if (nextCallDue < ticksElapsedSinceSpawn)
                {
                    recurringAction.action.Invoke();
                    recurringAction.lastCall = ticksElapsedSinceSpawn;
                }
            }

            ticksElapsedSinceSpawn++;
        }

        public virtual void MoveToCell(Cell targetCell)
        {
            Cell currentCell = GetCell();

            currentCell.RemoveEntity(this);
            targetCell.AddEntity(this);
            occupiedCell = targetCell;
            PositionChanged?.Invoke(targetCell.GetPosition());

            CollideOtherEntitiesInSameCell();
        }

        private void CollideOtherEntitiesInSameCell()
        {
            var currentCell = GetCell();
            var otherEntities = currentCell.GetAllEntities().Where(entity => entity != this);

            collisionHandler.DoCollisionsBetween(this, otherEntities);
        }

        public void RegisterRecurringAction(int ticksBetweenCalls, Action action)
        {
            RecurringAction newRecurringAction = new RecurringAction()
            {
                ticksBetweenCalls = ticksBetweenCalls,
                action = action,
                lastCall = ticksElapsedSinceSpawn
            };

            recurringActions.Add(newRecurringAction);
        }

        public void RegisterOneshotAction(int ticksBeforeCall, Action action)
        {
            OneshotAction newOneshotAction = new OneshotAction()
            {
                ticksBeforeCall = ticksBeforeCall,
                action = action,
                createdAt = ticksElapsedSinceSpawn
            };

            oneshotActions.Add(newOneshotAction);
        }

        public void DestroyEntity()
        {
            occupiedCell.RemoveEntity(this);
            GetArena().EntityDestroyed(this);
            Destroyed?.Invoke();
        }
        
        public Arena GetArena()
        {
            return occupiedCell.GetArena();
        }

        public Cell GetCell()
        {
            return occupiedCell;
        }

        public GridPosition GetPosition()
        {
            return occupiedCell.GetPosition();
        }

        public GridDirection GetDirection()
        {
            return direction;
        }

        public void SetDirection(GridDirection newDirection)
        {
            direction = newDirection;
            DirectionChanged?.Invoke(direction);
        }

        class RecurringAction
        {
            public int ticksBetweenCalls;
            public long lastCall;
            public Action action;
        }

        class OneshotAction
        {
            public int ticksBeforeCall;
            public long createdAt;
            public Action action;
        }
    }
}
