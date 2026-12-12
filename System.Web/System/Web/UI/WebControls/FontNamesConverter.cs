using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Converts between a string containing a list of font names and an array of strings representing the individual names.</summary>
	// Token: 0x020003F8 RID: 1016
	public class FontNamesConverter : TypeConverter
	{
		/// <summary>Determines whether this converter can convert an object of the specified data type to an array of strings containing individual font names.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that provides information about the context of a type converter. You can optionally pass in <see langword="null" /> for this parameter. </param>
		/// <param name="sourceType">A <see cref="T:System.Type" /> that represents the data type to convert from. </param>
		/// <returns>
		///     <see langword="true" /> if the type can be converted; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003104 RID: 12548 RVA: 0x0009F91E File Offset: 0x0009DB1E
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		/// <summary>Converts a string that represents a list of font names into an array of strings containing individual font names.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that provides information about the context of a type converter. This parameter is not used in this method. It is reserved for future versions of this method. You can optionally pass in <see langword="null" /> for this parameter. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object that represents information about a culture such as language, calendar system, and so on. This parameter is not used in this method. It is reserved for future versions of this method. You can optionally pass in <see langword="null" /> for this parameter. </param>
		/// <param name="value">A <see cref="T:System.Object" /> instance that represents the source string to convert from. </param>
		/// <returns>A <see cref="T:System.Object" /> instance that represents the array of strings containing the individual font names.</returns>
		/// <exception cref="M:System.ComponentModel.TypeConverter.GetConvertFromException(System.Object)">
		///         <paramref name="value" /> is not of type <see cref="T:System.String" />.</exception>
		// Token: 0x06003105 RID: 12549 RVA: 0x0009F938 File Offset: 0x0009DB38
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string))
			{
				throw base.GetConvertFromException(value);
			}
			if (((string)value).Length == 0)
			{
				return new string[0];
			}
			string[] array = ((string)value).Split(new char[] { culture.TextInfo.ListSeparator[0] });
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}

		/// <summary>Creates a string that represents a list of font names from an array of strings containing individual font names.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that provides information about the context of a type converter. This parameter is not used in this method. It is reserved for future versions of this method. You can optionally pass in <see langword="null" /> for this parameter. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object that represents information about a culture such as language, calendar system, and so on. This parameter is not used in this method. It is reserved for future versions of this method. You can optionally pass in <see langword="null" /> for this parameter. </param>
		/// <param name="value">An object that represents the source array of strings to convert from. </param>
		/// <param name="destinationType">A <see cref="T:System.Object" /> instance object that represents the data type to convert to. This parameter must be of type <see cref="T:System.String" />.</param>
		/// <returns>A <see cref="T:System.Object" /> instance that represents a string containing a list of font names.</returns>
		/// <exception cref="M:System.ComponentModel.TypeConverter.GetConvertToException(System.Object,System.Type)">
		///         <paramref name="destinationType" /> is not of type <see cref="T:System.String" />.</exception>
		// Token: 0x06003106 RID: 12550 RVA: 0x0009F9A9 File Offset: 0x0009DBA9
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				throw base.GetConvertToException(value, destinationType);
			}
			if (value == null)
			{
				return string.Empty;
			}
			return string.Join(culture.TextInfo.ListSeparator, (string[])value);
		}
	}
}
