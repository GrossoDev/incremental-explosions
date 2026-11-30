using Battle.Presentation;

namespace Battle.View
{
    public class DevDamageStat : DevStat
    {
        protected override DevStatPresenter CreatePresenter() => new DevDamageStatPresenter();
    }
}