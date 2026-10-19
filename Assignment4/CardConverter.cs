using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Assignment4
{
    public class CardConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not Card card)
            {
                return Binding.DoNothing;
            }

            string imageFilename = GetImageFilename(card);
            string imagePath = $"pack://application:,,,/Assignment4;component/images/{imageFilename}";

            Uri imageAddress = new Uri(imagePath, UriKind.Absolute);

            BitmapImage cardImage = new BitmapImage(imageAddress);
            return cardImage;
        }

        private string GetImageFilename(Card card)
        {
            int suitNumber = (int)card.Suit;
            int rankNumber = (int)card.Rank;

            int cardNumber = suitNumber * 13 + rankNumber;

            return $"p{cardNumber}.png";
        }

        public object ConvertBack(object value, Type targetType, object paramenter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
