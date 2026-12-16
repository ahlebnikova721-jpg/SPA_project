using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using SPA_project.ViewModel;
using SPA_project.Data;

namespace SPA_project.View
{
    public class CartCountConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is Product product && values[1] is MainViewModel vm)
            {
                var cartItem = vm.CartItems.FirstOrDefault(c => c.Product != null && c.Product.Id == product.Id);

                if (cartItem != null && cartItem.Quantity > 0)
                {
                    return $"В корзине: {cartItem.Quantity}";
                }
            }
            return "В корзину";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}