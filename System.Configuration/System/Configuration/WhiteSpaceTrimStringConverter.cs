using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	/// <summary>Converts a string to its canonical format.</summary>
	// Token: 0x020000A2 RID: 162
	public sealed class WhiteSpaceTrimStringConverter : ConfigurationConverterBase
	{
		/// <summary>Converts a <see cref="T:System.String" /> to canonical form.</summary>
		/// <param name="ctx">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used for type conversions.</param>
		/// <param name="ci">The <see cref="T:System.Globalization.CultureInfo" /> object used during conversion.</param>
		/// <param name="value">The value to convert to.</param>
		/// <param name="type">The type to convert to.</param>
		/// <returns>An object representing the converted value.</returns>
		// Token: 0x06000654 RID: 1620 RVA: 0x0001DB0D File Offset: 0x0001BD0D
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			base.ValidateType(value, typeof(string));
			if (value == null)
			{
				return string.Empty;
			}
			return ((string)value).Trim();
		}

		/// <summary>Converts a <see cref="T:System.String" /> to canonical form.</summary>
		/// <param name="ctx">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used for type conversions.</param>
		/// <param name="ci">The <see cref="T:System.Globalization.CultureInfo" /> object used during conversion.</param>
		/// <param name="data">The <see cref="T:System.String" /> object to convert.</param>
		/// <returns>An object representing the converted value.</returns>
		// Token: 0x06000655 RID: 1621 RVA: 0x0001DB34 File Offset: 0x0001BD34
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return ((string)data).Trim();
		}
	}
}
