using Battle.Presentation;

namespace Battle.View
{
    public class DevTimeStat : DevStat
    {
        protected override DevStatPresenter CreatePresenter() => new DevTimeStatPresenter();
    }
}