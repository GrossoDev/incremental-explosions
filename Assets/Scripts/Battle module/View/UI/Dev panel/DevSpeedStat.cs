using Battle.Presentation;

namespace Battle.View
{
    public class DevSpeedStat : DevStat
    {
        protected override DevStatPresenter CreatePresenter() => new DevSpeedStatPresenter();
    }
}