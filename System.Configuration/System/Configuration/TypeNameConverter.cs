using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	/// <summary>Converts between type and string values. This class cannot be inherited.</summary>
	// Token: 0x0200009B RID: 155
	public sealed class TypeNameConverter : ConfigurationConverterBase
	{
		/// <summary>Converts a <see cref="T:System.Type" /> object to a <see cref="T:System.String" /> object.</summary>
		/// <param name="ctx">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used for type conversions.</param>
		/// <param name="ci">The <see cref="T:System.Globalization.CultureInfo" /> object used during conversion.</param>
		/// <param name="value">The value to convert to.</param>
		/// <param name="type">The type to convert to.</param>
		/// <returns>The <see cref="T:System.String" /> that represents the <paramref name="value" /> parameter.</returns>
		// Token: 0x06000619 RID: 1561 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (!(value is Type))
			{
				base.ValidateType(value, typeof(Type));
			}
			string text = null;
			if (value != null)
			{
				text = ((Type)value).AssemblyQualifiedName;
			}
			return text;
		}

		/// <summary>Converts a <see cref="T:System.String" /> object to a <see cref="T:System.Type" /> object.</summary>
		/// <param name="ctx">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used for type conversions.</param>
		/// <param name="ci">The <see cref="T:System.Globalization.CultureInfo" /> object used during conversion.</param>
		/// <param name="data">The <see cref="T:System.String" /> object to convert.</param>
		/// <returns>The <see cref="T:System.Type" /> that represents the <paramref name="data" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Type" /> value cannot be resolved.</exception>
		// Token: 0x0600061A RID: 1562 RVA: 0x0001CFEC File Offset: 0x0001B1EC
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			Type typeWithReflectionPermission = TypeUtil.GetTypeWithReflectionPermission((string)data, false);
			if (typeWithReflectionPermission == null)
			{
				throw new ArgumentException(SR.GetString("Type_cannot_be_resolved", new object[] { (string)data }));
			}
			return typeWithReflectionPermission;
		}
	}
}
