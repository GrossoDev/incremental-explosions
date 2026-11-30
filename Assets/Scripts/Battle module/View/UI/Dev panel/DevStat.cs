using Battle.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace Battle.View
{
    public abstract class DevStat : MonoBehaviour
    {
        [SerializeField] private Text textElement;

        private DevStatPresenter presenter;

        protected abstract DevStatPresenter CreatePresenter();

        private DevStatPresenter GetPresenter()
        {
            if (presenter == null)
                presenter = CreatePresenter();

            return presenter;
        }

        private void Update()
        {
            textElement.text = GetPresenter().GetDisplayText();
        }

        public void Upgrade()
        {
            GetPresenter().Upgrade();
        }

        public void Downgrade()
        {
            GetPresenter().Downgrade();
        }
    }
}