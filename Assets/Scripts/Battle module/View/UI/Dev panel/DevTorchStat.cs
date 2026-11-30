using Battle.Presentation;

namespace Battle.View
{
    public class DevTorchStat : DevStat
    {
        protected override DevStatPresenter CreatePresenter() => new DevTorchStatPresenter();
    }
}

