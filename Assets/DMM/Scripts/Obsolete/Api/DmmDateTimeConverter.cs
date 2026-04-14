using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Globalization;

namespace DMM.Unity.Api
{
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    internal class DmmDateTimeConverter : TypeConverter
    {
        public virtual String FormatString { get; set; }

        public DmmDateTimeConverter()
        {
            this.FormatString = @"yyyy-MM-dd HH:mm:ss";
        }

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string) || destinationType == typeof(DateTime) || destinationType == typeof(DateTime?))
            {
                return true;
            }
            return base.CanConvertTo(context, destinationType);
        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string) || sourceType == typeof(DateTime) || sourceType == typeof(DateTime?))
            {
                return true;
            }
            return base.CanConvertFrom(context, sourceType);
        }
        // Overrides the ConvertFrom method of TypeConverter.
        public override object ConvertFrom(ITypeDescriptorContext context,
           CultureInfo culture, object value)
        {
            if (value is string)
            {
                return DateTime.ParseExact((string)value, this.FormatString, null); // .ToLocalTime()
            }
            else if (value is DateTime)
            {
                return ((DateTime)value).ToString(this.FormatString);
            }
            else if (value is DateTime?)
            {
                if (value != null)
                {
                    return null;
                }
                else
                {
                    return ((DateTime?)value).Value.ToString(this.FormatString);
                }
            }
            return base.ConvertFrom(context, culture, value);
        }
        // Overrides the ConvertTo method of TypeConverter.
        public override object ConvertTo(ITypeDescriptorContext context,
           CultureInfo culture, object value, Type destinationType)
        {
            if (value == null)
            {
                return value;
            }
            if (destinationType == value.GetType())
            {
                return value;
            }
            if (this.CanConvertTo(context, destinationType))
            {
                return this.ConvertFrom(context, culture, value);
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
