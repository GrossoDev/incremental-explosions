using System;
using Shared.Model;

namespace Battle.Presentation
{
    public abstract class DevStatPresenter
    {
        public abstract string GetDisplayText();
        public abstract void Upgrade();
        public abstract void Downgrade();
    }

    public abstract class DevStatPresenter<TStat> : DevStatPresenter where TStat : Stat
    {
        private readonly Game game;

        protected DevStatPresenter(Game game = null)
        {
            this.game = game ?? Game.Instance;
        }

        public override string GetDisplayText()
        {
            return game.GetStat<TStat>().ToString();
        }

        public override void Upgrade()
        {
            game.GetStat<TStat>().Upgrade();
        }

        public override void Downgrade()
        {
            game.GetStat<TStat>().Downgrade();
        }
    }

    public class DevDamageStatPresenter : DevStatPresenter<DamageStat>
    {
        public DevDamageStatPresenter(Game game = null) : base(game) { }
    }

    public class DevLuckStatPresenter : DevStatPresenter<LuckStat>
    {
        public DevLuckStatPresenter(Game game = null) : base(game) { }
    }

    public class DevRadiusStatPresenter : DevStatPresenter<RadiusStat>
    {
        public DevRadiusStatPresenter(Game game = null) : base(game) { }
    }

    public class DevSpeedStatPresenter : DevStatPresenter<SpeedStat>
    {
        public DevSpeedStatPresenter(Game game = null) : base(game) { }
    }

    public class DevTimeStatPresenter : DevStatPresenter<TimeStat>
    {
        public DevTimeStatPresenter(Game game = null) : base(game) { }
    }

    public class DevTorchStatPresenter : DevStatPresenter<TorchStat>
    {
        public DevTorchStatPresenter(Game game = null) : base(game) { }
    }
}
