using System;
using System.ComponentModel;

namespace System.Configuration
{
	/// <summary>The base class for the configuration converter types.</summary>
	// Token: 0x02000023 RID: 35
	public abstract class ConfigurationConverterBase : TypeConverter
	{
		/// <summary>Determines whether the conversion is allowed.</summary>
		/// <param name="ctx">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used for type conversion.</param>
		/// <param name="type">The type to convert to.</param>
		/// <returns>
		///   <see langword="true" /> if the conversion is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600014A RID: 330 RVA: 0x00009929 File Offset: 0x00007B29
		public override bool CanConvertTo(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string);
		}

		/// <summary>Determines whether the conversion is allowed.</summary>
		/// <param name="ctx">The <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object used for type conversions.</param>
		/// <param name="type">The <see cref="T:System.Type" /> to convert from.</param>
		/// <returns>
		///   <see langword="true" /> if the conversion is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600014B RID: 331 RVA: 0x00009929 File Offset: 0x00007B29
		public override bool CanConvertFrom(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000993B File Offset: 0x00007B3B
		internal void ValidateType(object value, Type expected)
		{
			if (value != null && value.GetType() != expected)
			{
				throw new ArgumentException(SR.GetString("Converter_unsupported_value_type", new object[] { expected.Name }));
			}
		}
	}
}
