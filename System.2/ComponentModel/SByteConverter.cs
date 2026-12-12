using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 8-bit unsigned integer objects to and from a string.</summary>
	// Token: 0x020005A8 RID: 1448
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class SByteConverter : BaseNumberConverter
	{
		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x000EBB40 File Offset: 0x000E9D40
		internal override Type TargetType
		{
			get
			{
				return typeof(sbyte);
			}
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000EBB4C File Offset: 0x000E9D4C
		internal override object FromString(string value, int radix)
		{
			return Convert.ToSByte(value, radix);
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000EBB5A File Offset: 0x000E9D5A
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return sbyte.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000EBB69 File Offset: 0x000E9D69
		internal override object FromString(string value, CultureInfo culture)
		{
			return sbyte.Parse(value, culture);
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x000EBB78 File Offset: 0x000E9D78
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((sbyte)value).ToString("G", formatInfo);
		}
	}
}
