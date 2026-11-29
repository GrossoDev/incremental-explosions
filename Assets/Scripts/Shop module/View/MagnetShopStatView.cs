using Shop.Presentation;

namespace Shop.View
{
    public class MagnetShopStatView : ShopStatView
    {
        private MagnetShopStatPresenter presenter;

        public override ShopStatPresenter GetPresenter()
        {
            if (presenter is null)
                presenter = new MagnetShopStatPresenter();

            return presenter;
        }
    }
}

