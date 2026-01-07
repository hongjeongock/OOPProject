using System;
using System.Collections.Generic;
using System.Text;

namespace _20260107.Utils
{
    internal class MenuList
    {
        private List<(string text, Action action)> _menus;
        private int _currentIndex;

        public MenuList(params (string, Action)[] menuTexts)
        {
            if (menuTexts.Length == 0)
            {
                _menus = new List<(string text, Action action)>();
            }
            else
            {
                _menus = menuTexts.ToList();
            }
        }

        public void Reset()
        {
            _currentIndex = 0;
        }
         public void Select()
        {
            _menus[_currentIndex].action?.Invoke();
        }
    }
}
