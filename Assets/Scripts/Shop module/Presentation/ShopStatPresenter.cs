using System;
using Shared.Model;

namespace Shop.Presentation
{
    public abstract class ShopStatPresenter
    {
        protected readonly Game game;
        protected Stat stat;

        protected ShopStatPresenter(Game game = null)
        {
            this.game = game ?? Game.Instance;
            Initialize();
        }

        public abstract void Initialize();
        
        public bool CanPurchase()
        {
            if (stat.IsMaxLevel())
                return false;

            int coins = game.GetTotalCoins();
            int cost = stat.GetUpgradeCost();

            return coins >= cost;
        }

        public bool IsMaxLevel()
        {
            return stat.IsMaxLevel();
        }

        public int GetPrice()
        {
            return stat.GetUpgradeCost();
        }

        public int GetLevel()
        {
            return stat.GetLevel();
        }

        public void Purchase()
        {
            if (!CanPurchase())
                throw new Exception($"Tried to upgrade {stat.GetType().Name} but there's not enough coins.");

            int coins = game.GetTotalCoins();
            int cost = stat.GetUpgradeCost();

            stat.Upgrade();
            game.SetTotalCoins(coins - cost);
        }
    }

    public class DamageShopStatPresenter : ShopStatPresenter
    {
        public DamageShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<DamageStat>();
        }
    }

    public class RadiusShopStatPresenter : ShopStatPresenter
    {
        public RadiusShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<RadiusStat>();
        }
    }

    public class LuckShopStatPresenter : ShopStatPresenter
    {
        public LuckShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<LuckStat>();
        }
    }

    public class TimeShopStatPresenter : ShopStatPresenter
    {
        public TimeShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<TimeStat>();
        }
    }

    public class SpeedShopStatPresenter : ShopStatPresenter
    {
        public SpeedShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<SpeedStat>();
        }
    }

    public class TorchShopStatPresenter : ShopStatPresenter
    {
        public TorchShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<TorchStat>();
        }
    }

    public class MagnetShopStatPresenter : ShopStatPresenter
    {
        public MagnetShopStatPresenter(Game game = null) : base(game) { }

        public override void Initialize()
        {
            stat = game.GetStat<MagnetStat>();
        }
    }
}