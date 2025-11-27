using Microsoft.Maui.Controls;
using NoRel.Services;
using System;
using System.Globalization;
using NoRel.Models;

namespace NoRel.Converters
{
    public class AttachmentImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is AttachmentRef att)
            {
                try
                {
                    if (!string.IsNullOrEmpty(att.LocalPath))
                    {
                        return ImageSource.FromFile(att.LocalPath);
                    }

                    var stream = App.Repo.OpenAttachment(att.Id);
                    return ImageSource.FromStream(() => stream);
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object p, CultureInfo c)
            => throw new NotImplementedException();
    }
}