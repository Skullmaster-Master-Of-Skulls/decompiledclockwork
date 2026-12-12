using System;
using System.ComponentModel;
using System.Globalization;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Provides a unified way of converting Double type values to other types, as well
	///     as for accessing standard values and sub properties.
	/// </summary>
	// Token: 0x020017FB RID: 6139
	internal class DoubleConverter2 : TypeConverter
	{
		/// <summary>
		/// Checks the possibility to convert from a different object type
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="sourceType">The type to convert from</param>
		/// <returns>True if conversion is possible</returns>
		// Token: 0x0600EEB5 RID: 61109 RVA: 0x00365642 File Offset: 0x00363842
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>
		/// Converts the given object to the Double type, using the specified
		///     context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">Current culture settings</param>
		/// <param name="value">The System.Object to convert.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EEB6 RID: 61110 RVA: 0x00365660 File Offset: 0x00363860
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				double num;
				try
				{
					num = double.Parse(text, culture);
				}
				catch
				{
					num = double.NaN;
				}
				return num;
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <summary>
		/// Converts the given Double object to the specified type, using the specified
		///     context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">A System.Globalization.CultureInfo. If null is passed, the current culture
		///     is assumed.</param>
		/// <param name="value">The System.Object to convert.</param>
		/// <param name="destinationType">The System.Type to convert the value parameter to.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EEB7 RID: 61111 RVA: 0x003656B0 File Offset: 0x003638B0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (context == null)
			{
				if (!(value is double))
				{
					return string.Empty;
				}
				double num = (double)value;
				if (double.IsNaN(num))
				{
					return string.Empty;
				}
				return num.ToString(culture);
			}
			else
			{
				if (context.Instance == null)
				{
					return "5,4,3,2";
				}
				double num2 = (double)value;
				if (num2.Equals(double.NaN))
				{
					return string.Empty;
				}
				return num2.ToString();
			}
		}
	}
}
