using Battle.Presentation;

namespace Battle.View
{
    public class DevLuckStat : DevStat
    {
        protected override DevStatPresenter CreatePresenter() => new DevLuckStatPresenter();
    }
}