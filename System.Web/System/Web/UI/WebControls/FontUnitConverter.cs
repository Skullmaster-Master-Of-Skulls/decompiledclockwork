using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	/// <summary>Converts a <see cref="T:System.Web.UI.WebControls.FontUnit" /> to a string. It also converts a string to a <see cref="T:System.Web.UI.WebControls.FontUnit" />. </summary>
	// Token: 0x020003FB RID: 1019
	public class FontUnitConverter : TypeConverter
	{
		/// <summary>Determines whether a data type can be converted to a <see cref="T:System.Web.UI.WebControls.FontUnit" />.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implemented object that provides information about the context of a type converter. </param>
		/// <param name="sourceType">A <see cref="T:System.Type" /> that represents the data type to check. </param>
		/// <returns>
		///     <see langword="true" /> if the data type specified by the <paramref name="sourceType" /> parameter can be converted to a <see cref="T:System.Web.UI.WebControls.FontUnit" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600311E RID: 12574 RVA: 0x0009FE41 File Offset: 0x0009E041
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Converts an object to a <see cref="T:System.Web.UI.WebControls.FontUnit" /> in a specific culture.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implemented object that provides information about the context of a type converter. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture to represent the <see cref="T:System.Web.UI.WebControls.FontUnit" />, when it is expressed in points. </param>
		/// <param name="value">The object to convert to a <see cref="T:System.Web.UI.WebControls.FontUnit" />. </param>
		/// <returns>A <see cref="T:System.Object" /> that represents the converted value.</returns>
		// Token: 0x0600311F RID: 12575 RVA: 0x0009FE60 File Offset: 0x0009E060
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			string text2 = text.Trim();
			if (text2.Length == 0)
			{
				return FontUnit.Empty;
			}
			return FontUnit.Parse(text2, culture);
		}

		/// <summary>Returns a value indicating whether the converter can convert a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object to the specified type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context of the object to convert.</param>
		/// <param name="destinationType">A <see cref="T:System.Type" /> that represents the data type to convert to.</param>
		/// <returns>
		///     <see langword="true" /> if the converter supports converting a <see cref="T:System.Web.UI.WebControls.FontUnit" /> object to the destination type; otherwise, <see langword="false" />.This method will return true only if the <paramref name="destinationType" /> is <see cref="T:System.String" />. The only type this converter can convert <see cref="T:System.Web.UI.WebControls.FontUnit" /> into is <see cref="T:System.String" />.</returns>
		// Token: 0x06003120 RID: 12576 RVA: 0x0009FEAC File Offset: 0x0009E0AC
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>Converts a <see cref="T:System.Web.UI.WebControls.FontUnit" /> to an object with a different data type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> implemented object that provides information about the context of a type converter. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> that specifies the culture to represent the <see cref="T:System.Web.UI.WebControls.FontUnit" />, when it is expressed in points. </param>
		/// <param name="value">A <see cref="T:System.Object" /> that represents the <see cref="T:System.Web.UI.WebControls.FontUnit" /> to convert. </param>
		/// <param name="destinationType">A <see cref="T:System.Type" /> that represents the data type to convert to. </param>
		/// <returns>A <see cref="T:System.Object" /> that represents the converted value.</returns>
		// Token: 0x06003121 RID: 12577 RVA: 0x0009FEDC File Offset: 0x0009E0DC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				if (value == null || ((FontUnit)value).Type == FontSize.NotSet)
				{
					return string.Empty;
				}
				return ((FontUnit)value).ToString(culture);
			}
			else
			{
				if (!(destinationType == typeof(InstanceDescriptor)) || value == null)
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				FontUnit fontUnit = (FontUnit)value;
				MemberInfo memberInfo = null;
				object[] array = null;
				if (fontUnit.IsEmpty)
				{
					memberInfo = typeof(FontUnit).GetField("Empty");
				}
				else if (fontUnit.Type != FontSize.AsUnit)
				{
					string text = null;
					switch (fontUnit.Type)
					{
					case FontSize.Smaller:
						text = "Smaller";
						break;
					case FontSize.Larger:
						text = "Larger";
						break;
					case FontSize.XXSmall:
						text = "XXSmall";
						break;
					case FontSize.XSmall:
						text = "XSmall";
						break;
					case FontSize.Small:
						text = "Small";
						break;
					case FontSize.Medium:
						text = "Medium";
						break;
					case FontSize.Large:
						text = "Large";
						break;
					case FontSize.XLarge:
						text = "XLarge";
						break;
					case FontSize.XXLarge:
						text = "XXLarge";
						break;
					}
					if (text != null)
					{
						memberInfo = typeof(FontUnit).GetField(text);
					}
				}
				else
				{
					memberInfo = typeof(FontUnit).GetConstructor(new Type[] { typeof(Unit) });
					array = new object[] { fontUnit.Unit };
				}
				if (memberInfo != null)
				{
					return new InstanceDescriptor(memberInfo, array);
				}
				return null;
			}
		}

		/// <summary>Returns a <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> containing the standard values for a <see cref="T:System.Web.UI.WebControls.FontUnit" />, using the specified format context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about the context of a type converter. </param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> containing the standard values for a <see cref="T:System.Web.UI.WebControls.FontUnit" />.</returns>
		// Token: 0x06003122 RID: 12578 RVA: 0x000A0078 File Offset: 0x0009E278
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				object[] array = new object[]
				{
					FontUnit.Smaller,
					FontUnit.Larger,
					FontUnit.XXSmall,
					FontUnit.XSmall,
					FontUnit.Small,
					FontUnit.Medium,
					FontUnit.Large,
					FontUnit.XLarge,
					FontUnit.XXLarge
				};
				this.values = new TypeConverter.StandardValuesCollection(array);
			}
			return this.values;
		}

		/// <summary>Returns whether the <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> returned by the <see cref="M:System.Web.UI.WebControls.FontUnitConverter.GetStandardValues(System.ComponentModel.ITypeDescriptorContext)" /> method is an exclusive list of values, using the specified format context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about the context of a type converter. </param>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x06003123 RID: 12579 RVA: 0x00007722 File Offset: 0x00005922
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Returns whether the instance of the <see cref="T:System.Web.UI.WebControls.FontUnitConverter" /> class that this method is called from supports a standard set of values that can be picked from a list, using the specified format context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides information about the context of a type converter. </param>
		/// <returns>
		///     <see langword="true" /> for all cases.</returns>
		// Token: 0x06003124 RID: 12580 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x040020B7 RID: 8375
		private TypeConverter.StandardValuesCollection values;
	}
}
