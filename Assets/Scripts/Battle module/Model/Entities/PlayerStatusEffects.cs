using System;

namespace Battle.Model
{
    public class PlayerStatusEffects
    {
        private const int SlowMoveCooldownTicks = 12;

        private long slowUntilTick;
        private long nextAllowedMoveTick;
        private long invertedControlsUntilTick;
        private long torchExtinguishedUntilTick;
        private long stunnedUntilTick;

        public void ApplySlow(long currentTick, int durationInTicks)
        {
            slowUntilTick = Math.Max(slowUntilTick, currentTick + durationInTicks);
        }

        public void ApplyStun(long currentTick, int durationInTicks)
        {
            stunnedUntilTick = Math.Max(stunnedUntilTick, currentTick + durationInTicks);
        }

        public void InvertControls(long currentTick, int durationInTicks)
        {
            invertedControlsUntilTick = Math.Max(invertedControlsUntilTick, currentTick + durationInTicks);
        }

        public void ExtinguishTorch(long currentTick, int durationInTicks)
        {
            torchExtinguishedUntilTick = Math.Max(torchExtinguishedUntilTick, currentTick + durationInTicks);
        }

        public bool IsStunned(long currentTick)
        {
            return currentTick < stunnedUntilTick;
        }

        public bool IsTorchExtinguished(long currentTick)
        {
            return currentTick < torchExtinguishedUntilTick;
        }

        public bool TryConsumeMoveAllowance(long currentTick)
        {
            if (IsStunned(currentTick))
                return false;

            if (currentTick >= slowUntilTick)
                return true;

            if (currentTick < nextAllowedMoveTick)
                return false;

            nextAllowedMoveTick = currentTick + SlowMoveCooldownTicks;
            return true;
        }

        public GridDirection TransformMoveDirection(long currentTick, GridDirection direction)
        {
            return currentTick < invertedControlsUntilTick
                ? direction.Opposite()
                : direction;
        }
    }
}
