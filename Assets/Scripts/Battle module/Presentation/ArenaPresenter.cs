using System;
using Battle.Model;
using Battle.View;

namespace Battle.Presentation
{
    public class ArenaPresenter
    {
        private Arena model;
        private ArenaView view;

        public ArenaPresenter(Arena arena, ArenaView view)
        {
            this.model = arena ?? throw new ArgumentNullException(nameof(arena));
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.view.SetPresenter(this);
        }

        public void Initialize()
        {
            view.Initialize();
        }

        public int GetWidth()
        {
            return model.GetWidth();
        }

        public int GetHeight()
        {
            return model.GetHeight();
        }
    }
}