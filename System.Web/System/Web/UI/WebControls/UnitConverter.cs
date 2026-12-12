using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	/// <summary>Converts from a <see cref="T:System.Web.UI.WebControls.Unit" /> object to an object of another data type and from another type to a <see cref="T:System.Web.UI.WebControls.Unit" /> object.</summary>
	// Token: 0x02000506 RID: 1286
	public class UnitConverter : TypeConverter
	{
		/// <summary>Returns a value indicating whether the unit converter can convert from the specified source type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> instance that specifies the context of the object to convert. </param>
		/// <param name="sourceType">The type of the source. </param>
		/// <returns>
		///     <see langword="true" /> if the source type can be converted from; otherwise, <see langword="false" />.</returns>
		// Token: 0x060040ED RID: 16621 RVA: 0x0009FE41 File Offset: 0x0009E041
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		/// <summary>Returns a value indicating whether the converter can convert a <see cref="T:System.Web.UI.WebControls.Unit" /> object to the specified type.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that indicates the context of the object to convert.</param>
		/// <param name="destinationType">The <see cref="T:System.Type" /> that represents the data type to convert to.</param>
		/// <returns>
		///     <see langword="true" /> if the converter supports converting a <see cref="T:System.Web.UI.WebControls.Unit" /> object to the destination type; otherwise, <see langword="false" />.</returns>
		// Token: 0x060040EE RID: 16622 RVA: 0x0009FEAC File Offset: 0x0009E0AC
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>Performs type conversion from the specified context, object, and argument list.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> instance that indicates the context of the object to convert. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object that represents information about a culture such as language, calendar system, and so on. This parameter is not used in this method. It is reserved for future versions of this method. You can optionally pass <see langword="null" /> for this parameter. </param>
		/// <param name="value">The object to convert. </param>
		/// <returns>The object resulting from conversion.</returns>
		// Token: 0x060040EF RID: 16623 RVA: 0x000D43D4 File Offset: 0x000D25D4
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
				return Unit.Empty;
			}
			if (culture != null)
			{
				return Unit.Parse(text2, culture);
			}
			return Unit.Parse(text2, CultureInfo.CurrentCulture);
		}

		/// <summary>Performs type conversion to the specified destination type given the specified context, object and argument list.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> instance that indicates the context of the object to convert. </param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object that represents information about a culture such as language, calendar system, and so on. This parameter is not used in this method. It is reserved for future versions of this method. You can optionally pass <see langword="null" /> for this parameter. </param>
		/// <param name="value">The object to convert. </param>
		/// <param name="destinationType">The type to convert to. </param>
		/// <returns>The object resulting from conversion.</returns>
		// Token: 0x060040F0 RID: 16624 RVA: 0x000D4434 File Offset: 0x000D2634
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				if (value == null || ((Unit)value).IsEmpty)
				{
					return string.Empty;
				}
				return ((Unit)value).ToString(culture);
			}
			else
			{
				if (!(destinationType == typeof(InstanceDescriptor)) || value == null)
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				Unit unit = (Unit)value;
				object[] array = null;
				MemberInfo memberInfo;
				if (unit.IsEmpty)
				{
					memberInfo = typeof(Unit).GetField("Empty");
				}
				else
				{
					memberInfo = typeof(Unit).GetConstructor(new Type[]
					{
						typeof(double),
						typeof(UnitType)
					});
					array = new object[] { unit.Value, unit.Type };
				}
				if (memberInfo != null)
				{
					return new InstanceDescriptor(memberInfo, array);
				}
				return null;
			}
		}
	}
}
