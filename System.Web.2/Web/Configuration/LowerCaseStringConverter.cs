using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x0200020B RID: 523
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class LowerCaseStringConverter : TypeConverter
	{
		// Token: 0x06001C35 RID: 7221 RVA: 0x00081071 File Offset: 0x00080071
		public override bool CanConvertTo(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00081080 File Offset: 0x00080080
		public override bool CanConvertFrom(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0008108F File Offset: 0x0008008F
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return ((string)value).ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000810AA File Offset: 0x000800AA
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return ((string)data).ToLower(CultureInfo.InvariantCulture);
		}
	}
}
