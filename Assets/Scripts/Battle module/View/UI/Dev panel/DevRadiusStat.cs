using Battle.Presentation;

namespace Battle.View
{
    public class DevRadiusStat : DevStat
    {
        protected override DevStatPresenter CreatePresenter() => new DevRadiusStatPresenter();
    }
}