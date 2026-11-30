using System;
using System.Collections.Generic;
using System.Linq;
using Shared.Model;
using Tax.View;

namespace Tax.Presentation
{
    public class TaxPresenter
    {
        private readonly Game game;
        private TaxView view;
        private List<TaxConfig> taxConfigurations;

        public TaxPresenter(TaxView view, Game game = null)
        {
            this.view = view;
            this.game = game ?? Game.Instance;
        }

        public void SetTaxProgression(List<TaxConfig> progression)
        {
            taxConfigurations = progression;
        }

        public void SelectBehaviour()
        {
            if (DoesCurrentLevelHaveTax())
            {
                bool hasEnoughCoinsToPay = GetCurrentCoins() >= GetTax().tax;

                if (hasEnoughCoinsToPay)
                    view.ShowCanPay();
                else
                    view.ShowCannotPay();
            }
            else
            {
                view.ShowWarning();
            }
        }

        public void PayTax()
        {
            TaxConfig tax = GetTax();
            int currentCoins = game.GetTotalCoins();

            game.SetTotalCoins(currentCoins - tax.tax);
        }

        public TaxConfig GetTax()
        {
            int currentLevel = GetCurrentLevel();
            return GetTaxConfigForLevel(currentLevel);
        }

        public TaxConfig GetNextTax()
        {
            int currentLevel = GetCurrentLevel();
            var nextTax = taxConfigurations.First(tax => tax.level >= currentLevel);

            return nextTax;
        }

        public int GetLevelsUntilNextTax()
        {
            return GetNextTax().level - GetCurrentLevel();
        }

        public bool DoesLevelHaveTax(int level)
        {
            return taxConfigurations.Any(tax => tax.level == level);
        }

        public bool DoesCurrentLevelHaveTax()
        {
            int currentLevel = GetCurrentLevel();
            return DoesLevelHaveTax(currentLevel);
        }

        public TaxConfig GetTaxConfigForLevel(int level)
        {
            foreach (var taxConfig in taxConfigurations)
            {
                if (level == taxConfig.level)
                    return taxConfig;
            }

            throw new Exception($"No tax configuration found for level {level}");
        }

        public int GetCurrentLevel()
        {
            return game.GetCurrentLevel();
        }

        public int GetCurrentCoins()
        {
            return game.GetTotalCoins();
        }
    }
}