using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Provides a unified way of converting Units type values to other types, as well
	/// as for accessing standard values and sub properties.
	/// </summary>
	// Token: 0x020017FE RID: 6142
	internal class UnitConverter : TypeConverter
	{
		/// <summary>
		/// Checks the possibility to convert from a different object type
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="sourceType">The type to convert from</param>
		/// <returns>True if conversion is possible</returns>
		// Token: 0x0600EEC9 RID: 61129 RVA: 0x00365D44 File Offset: 0x00363F44
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || sourceType == typeof(double) || sourceType == typeof(int) || sourceType == typeof(Unit) || sourceType == typeof(Unit) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>
		/// Returns whether this converter can convert the object to the specified type,
		/// using the specified context.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="destinationType">A System.Type that represents the type you want to convert to.</param>
		/// <returns>true if this converter can perform the conversion; otherwise, false.</returns>
		// Token: 0x0600EECA RID: 61130 RVA: 0x00365DB8 File Offset: 0x00363FB8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(double) || destinationType == typeof(int) || destinationType == typeof(Unit) || destinationType == typeof(Unit) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>
		/// Converts the given object to the Unit type, using the specified
		/// context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">Current culture settings</param>
		/// <param name="value">The System.Object to convert.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EECB RID: 61131 RVA: 0x00365E2C File Offset: 0x0036402C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value != null)
			{
				Unit unit = value as Unit;
				if (unit != null)
				{
					return unit;
				}
				string text = value as string;
				if (text != null)
				{
					return new Unit(text);
				}
				if (value is Unit)
				{
					Unit unit2 = (Unit)value;
					UnitType type = unit2.Type;
					if (type == UnitType.Pixel || type != UnitType.Percentage)
					{
						return Unit.Pixel((float)((int)unit2.Value));
					}
					return Unit.Percentage((double)((int)unit2.Value));
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <summary>
		/// Converts the given value object to the specified type, using the specified
		/// context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">A System.Globalization.CultureInfo. If null is passed, the current culture
		///     is assumed.</param>
		/// <param name="value">The System.Object to convert.</param>
		/// <param name="destinationType">The System.Type to convert the value parameter to.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EECC RID: 61132 RVA: 0x00365EA8 File Offset: 0x003640A8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			Unit unit = value as Unit;
			if (unit != null)
			{
				if (destinationType == typeof(string))
				{
					return value.ToString();
				}
				if (destinationType == typeof(float))
				{
					return unit.Value;
				}
				if (destinationType == typeof(int))
				{
					return (int)unit.Value;
				}
				if (destinationType == typeof(Unit))
				{
					switch (unit.Type)
					{
					default:
						return Unit.Pixel((int)unit.Value);
					case UnitType.Percentage:
						return Unit.Percentage((double)((int)unit.Value));
					}
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
