using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Provides a unified way of converting ChartMargins type values to other types, as well
	/// as for accessing standard values and sub properties.
	/// </summary>
	// Token: 0x020017FC RID: 6140
	public class MarginsConverter : TypeConverter
	{
		/// <summary>
		/// Checks the possibility to convert from a different object type
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="sourceType">The type to convert from</param>
		/// <returns>True if conversion is possible</returns>
		// Token: 0x0600EEB9 RID: 61113 RVA: 0x00365747 File Offset: 0x00363947
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>
		/// Converts the given object to the ChartMargins, using the specified
		///     context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">Current culture settings</param>
		/// <param name="value">The System.Object to convert.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EEBA RID: 61114 RVA: 0x00365768 File Offset: 0x00363968
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			string text2 = text.Trim();
			if (text2.Length == 0)
			{
				return null;
			}
			if (culture == null)
			{
				culture = CultureInfo.CurrentCulture;
			}
			char c = culture.TextInfo.ListSeparator[0];
			string[] array = text2.Split(new char[] { c });
			Unit[] array2 = new Unit[array.Length];
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(Unit));
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = (Unit)converter.ConvertFromString(context, culture, array[i]);
			}
			if (array2.Length == 1)
			{
				return new ChartMargins(array2[0]);
			}
			if (array2.Length != 4)
			{
				throw new ArgumentException("Input value is invalid");
			}
			return new ChartMargins(array2[0], array2[1], array2[2], array2[3]);
		}

		/// <summary>
		/// Converts the given value object to the specified type, using the specified
		///    context and culture information.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="culture">A System.Globalization.CultureInfo. If null is passed, the current culture
		///     is assumed.</param>
		/// <param name="value">The System.Object to convert.</param>
		/// <param name="destinationType">The System.Type to convert the value parameter to.</param>
		/// <returns>An System.Object that represents the converted value.</returns>
		// Token: 0x0600EEBB RID: 61115 RVA: 0x0036584C File Offset: 0x00363A4C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			ChartMargins chartMargins = value as ChartMargins;
			if (chartMargins != null && destinationType == typeof(string))
			{
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				string text = culture.TextInfo.ListSeparator + " ";
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(Unit));
				return string.Join(text, new string[]
				{
					converter.ConvertToString(context, culture, chartMargins.Top),
					converter.ConvertToString(context, culture, chartMargins.Right),
					converter.ConvertToString(context, culture, chartMargins.Bottom),
					converter.ConvertToString(context, culture, chartMargins.Left)
				});
			}
			object obj;
			try
			{
				obj = base.ConvertTo(context, culture, value, destinationType);
			}
			catch
			{
				obj = new ChartMargins();
			}
			return obj;
		}

		/// <summary>
		/// Creates an instance of the type that this MarginsConverter
		///     is associated with, using the specified context, given a set of property
		///     values for the object.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="propertyValues">An System.Collections.IDictionary of new property values.</param>
		/// <returns>An System.Object representing the given System.Collections.IDictionary, or
		///     null if the object cannot be created. </returns>
		// Token: 0x0600EEBC RID: 61116 RVA: 0x00365948 File Offset: 0x00363B48
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			if (propertyValues == null)
			{
				throw new ArgumentNullException("propertyValues");
			}
			Unit unit = propertyValues["Top"] as Unit;
			Unit unit2 = propertyValues["Right"] as Unit;
			Unit unit3 = propertyValues["Bottom"] as Unit;
			Unit unit4 = propertyValues["Left"] as Unit;
			if (unit == null || unit2 == null || unit4 == null || unit3 == null)
			{
				throw new ArgumentException("Invalid value");
			}
			return new ChartMargins(((Dimensions)context.Instance).containerObject, unit, unit2, unit3, unit4);
		}

		/// <summary>
		/// Returns whether changing a value on this object requires a call to System.ComponentModel.TypeConverter.CreateInstance(System.Collections.IDictionary)
		///  to create a new value, using the specified context.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <returns>true</returns>
		// Token: 0x0600EEBD RID: 61117 RVA: 0x003659EF File Offset: 0x00363BEF
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		/// <summary>
		/// Returns whether this object supports properties, using the specified context.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <returns>true</returns>
		// Token: 0x0600EEBE RID: 61118 RVA: 0x003659F2 File Offset: 0x00363BF2
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		/// <summary>
		/// Returns a collection of properties for the type of array specified by the
		/// value parameter, using the specified context and attributes.
		/// </summary>
		/// <param name="context">An System.ComponentModel.ITypeDescriptorContext that provides a format context.</param>
		/// <param name="value">An System.Object that specifies the type of array for which to get properties.</param>
		/// <param name="attributes">An array of type System.Attribute that is used as a filter.</param>
		/// <returns>A System.ComponentModel.PropertyDescriptorCollection with the properties
		///  that are exposed for this data type, or null if there are no properties.</returns>
		// Token: 0x0600EEBF RID: 61119 RVA: 0x003659F8 File Offset: 0x00363BF8
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(ChartMargins), attributes);
			string[] array = new string[] { "Top", "Right", "Bottom", "Left" };
			return properties.Sort(array);
		}
	}
}
