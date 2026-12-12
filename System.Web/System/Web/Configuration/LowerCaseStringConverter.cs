using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.Configuration
{
	/// <summary>Provides support to convert an object to a lowercase string. This class cannot be inherited.</summary>
	// Token: 0x02000710 RID: 1808
	public sealed class LowerCaseStringConverter : TypeConverter
	{
		/// <summary>Determines whether an object can be converted to a lowercase string based on the specified parameters.</summary>
		/// <param name="ctx">An object that implements the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface.</param>
		/// <param name="type">The type of object to convert.</param>
		/// <returns>
		///     <see langword="true" /> if the parameters describe an object that can be converted to a lowercase string object; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600570D RID: 22285 RVA: 0x0012FFDD File Offset: 0x0012E1DD
		public override bool CanConvertTo(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string);
		}

		/// <summary>Determines whether an object can be converted to a lowercase string based on the specified parameters.</summary>
		/// <param name="ctx">An object that implements the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface.</param>
		/// <param name="type">The type of object to convert.</param>
		/// <returns>
		///     <see langword="true" /> if the parameters describe an object that can be converted to a lowercase string object; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600570E RID: 22286 RVA: 0x0012FFDD File Offset: 0x0012E1DD
		public override bool CanConvertFrom(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string);
		}

		/// <summary>Converts an object to a lowercase string based on the specified parameters.</summary>
		/// <param name="ctx">An object that implements the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface.</param>
		/// <param name="ci">An object that implements the <see cref="T:System.Globalization.CultureInfo" /> class.</param>
		/// <param name="value">The object to convert.</param>
		/// <param name="type">The type of object to convert.</param>
		/// <returns>A lowercase string object.</returns>
		// Token: 0x0600570F RID: 22287 RVA: 0x0012FFEF File Offset: 0x0012E1EF
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return ((string)value).ToLower(CultureInfo.InvariantCulture);
		}

		/// <summary>Converts an object from its original value to a lowercase string based on the specified parameters.</summary>
		/// <param name="ctx">An object that implements the <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> interface.</param>
		/// <param name="ci">An object that implements the <see cref="T:System.Globalization.CultureInfo" /> class.</param>
		/// <param name="data">The object to convert.</param>
		/// <returns>A lowercase string object.</returns>
		// Token: 0x06005710 RID: 22288 RVA: 0x0013000A File Offset: 0x0012E20A
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return ((string)data).ToLower(CultureInfo.InvariantCulture);
		}
	}
}
