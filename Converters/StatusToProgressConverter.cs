using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using CMCSv2.Models;

namespace CMCSv2.Converters
{
    public class StatusToProgressConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ClaimStatus status)
            {
                return status switch
                {
                    ClaimStatus.Pending => 0,
                    ClaimStatus.Verified => 1,
                    ClaimStatus.Approved => 2,
                    ClaimStatus.Rejected => 3,
                    _ => 0
                };
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}

