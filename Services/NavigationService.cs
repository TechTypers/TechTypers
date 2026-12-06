using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace TechTypers.Services
{
    public class NavigationService
    {
        private readonly Frame _frame;
        private readonly Stack<Type> _backStack = new();

        public NavigationService(Frame frame)
        {
            _frame = frame ?? throw new ArgumentNullException(nameof(frame));
        }

        public void NavigateTo<T>() where T : Page, new()
        {
            if (_frame.Content is Page current)
            {
                _backStack.Push(current.GetType());
            }

            _frame.Navigate(new T());
        }

        public void NavigateTo(Page page)
        {
            if (_frame.Content is Page current)
            {
                _backStack.Push(current.GetType());
            }

            _frame.Navigate(page);
        }

        public bool CanGoBack => _backStack.Count > 0;

        public void GoBack()
        {
            if (!CanGoBack) return;

            var previousType = _backStack.Pop();
            var page = (Page)Activator.CreateInstance(previousType)!;
            _frame.Navigate(page);
        }
    }
}