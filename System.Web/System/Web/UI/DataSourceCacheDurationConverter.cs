using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI
{
	/// <summary>Provides a type converter to convert 32-bit signed integer objects to and from data source control cache duration representations.</summary>
	// Token: 0x02000276 RID: 630
	public class DataSourceCacheDurationConverter : Int32Converter
	{
		/// <summary>Determines whether the <see cref="T:System.Web.UI.DataSourceCacheDurationConverter" /> can convert an object in the given source type to an <see cref="T:System.Int32" /> object.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="sourceType">A <see cref="T:System.Type" /> that represents a type that the converter converts.</param>
		/// <returns>
		///     <see langword="true" /> if this converter can perform the operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DEF RID: 7663 RVA: 0x00060CB1 File Offset: 0x0005EEB1
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Converts the specified object to an <see cref="T:System.Int32" /> object.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture in which to represent the number.</param>
		/// <param name="value">The object to convert.</param>
		/// <returns>An object that represents the converted value. If <see langword="null" /> is passed in the value parameter, <see langword="null" /> is returned.</returns>
		// Token: 0x06001DF0 RID: 7664 RVA: 0x00060CD0 File Offset: 0x0005EED0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			string text = value as string;
			if (text != null)
			{
				string text2 = text.Trim();
				if (text2.Length == 0)
				{
					return 0;
				}
				if (string.Equals(text2, "infinite", StringComparison.OrdinalIgnoreCase))
				{
					return 0;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <summary>Returns a value indicating whether the <see cref="T:System.Web.UI.DataSourceCacheDurationConverter" /> instance can convert an object to the given destination type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="destinationType">A <see cref="T:System.Type" />  that represents the type to which you want to convert.</param>
		/// <returns>
		///     <see langword="true" /> if this converter can perform the operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DF1 RID: 7665 RVA: 0x00060D20 File Offset: 0x0005EF20
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>Converts the specified object to another type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture in which to represent the number.</param>
		/// <param name="value">The object to convert.</param>
		/// <param name="destinationType">The type to convert the object to.</param>
		/// <returns>An object that represents the converted value.</returns>
		// Token: 0x06001DF2 RID: 7666 RVA: 0x00060D3E File Offset: 0x0005EF3E
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value != null && destinationType == typeof(string) && (int)value == 0)
			{
				return "Infinite";
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		/// <summary>Returns a collection of standard values for the data type the <see cref="T:System.Web.UI.DataSourceCacheDurationConverter" /> instance is designed for.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" />  that provides a format context.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> that contains 0 for cache duration, which represents "Infinite".</returns>
		// Token: 0x06001DF3 RID: 7667 RVA: 0x00060D70 File Offset: 0x0005EF70
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this._values == null)
			{
				object[] array = new object[] { 0 };
				this._values = new TypeConverter.StandardValuesCollection(array);
			}
			return this._values;
		}

		/// <summary>Specifies whether the collection of standard values returned from the <see cref="Overload:System.Web.UI.DataSourceCacheDurationConverter.GetStandardValues" /> method is an exclusive list, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x06001DF4 RID: 7668 RVA: 0x00007722 File Offset: 0x00005922
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Specifies whether the <see cref="T:System.Web.UI.DataSourceCacheDurationConverter" /> object supports a standard set of values that can be picked from a list, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" />  that provides a format context.</param>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x06001DF5 RID: 7669 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0400196E RID: 6510
		private TypeConverter.StandardValuesCollection _values;
	}
}
