using System.Globalization;

namespace Teste_Kogui.Helpers
{
    public class ComplementaryColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string hex || string.IsNullOrWhiteSpace(hex))
                return Colors.Transparent;

            try
            {
                hex = hex.Replace("#", "");

                if (hex.Length != 6)
                    return Colors.Transparent;

                int startIndex = 0;

                byte r = System.Convert.ToByte(hex.Substring(startIndex, 2), 16);
                byte g = System.Convert.ToByte(hex.Substring(startIndex + 2, 2), 16);
                byte b = System.Convert.ToByte(hex.Substring(startIndex + 4, 2), 16);
                byte a = 255;

                byte compR = (byte)(255 - r);
                byte compG = (byte)(255 - g);
                byte compB = (byte)(255 - b);

                return Color.FromRgba(compR, compG, compB, a);
            }
            catch
            {
                return Colors.Transparent;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}