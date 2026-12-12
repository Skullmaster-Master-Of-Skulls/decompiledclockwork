using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a type converter to convert the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.Depth" /> property to and from other representations.</summary>
	// Token: 0x02000127 RID: 295
	public class TreeNodeBindingDepthConverter : Int32Converter
	{
		/// <summary>Converts the given value to the type of this converter using the provided context and culture information.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> to use as the current culture.</param>
		/// <param name="value">The object to convert.</param>
		/// <returns>An object that represents the converted value.</returns>
		// Token: 0x06000AA3 RID: 2723 RVA: 0x000434F4 File Offset: 0x000416F4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null && text.Length == 0)
			{
				return -1;
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <summary>Converts the object to the specified type using the provided context and culture information.</summary>
		/// <param name="context">A <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> to use as the current culture.</param>
		/// <param name="value">The object to convert.</param>
		/// <param name="destinationType">The <see cref="T:System.Type" /> to convert the <paramref name="value" /> to.</param>
		/// <returns>An object that represents the converted value.</returns>
		// Token: 0x06000AA4 RID: 2724 RVA: 0x00043523 File Offset: 0x00041723
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is int && (int)value == -1)
			{
				return string.Empty;
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
