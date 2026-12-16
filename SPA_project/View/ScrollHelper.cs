using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SPA_project.View
{
    public static class ScrollHelper
    {
        public static readonly DependencyProperty ScrollRequestProperty =
            DependencyProperty.RegisterAttached(
                "ScrollRequest",
                typeof(string),
                typeof(ScrollHelper),
                new PropertyMetadata(null, OnScrollRequestChanged));

        public static void SetScrollRequest(DependencyObject element, string value)
            => element.SetValue(ScrollRequestProperty, value);

        public static string GetScrollRequest(DependencyObject element)
            => (string)element.GetValue(ScrollRequestProperty);

        private static void OnScrollRequestChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer && e.NewValue is string sectionName)
            {
                Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    var targetElement = FindVisualChild<FrameworkElement>(scrollViewer, sectionName);
                    if (targetElement != null)
                    {
                        targetElement.BringIntoView();
                    }
                }, System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }

        private static T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T t && t.Name == name)
                    return t;

                var result = FindVisualChild<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}