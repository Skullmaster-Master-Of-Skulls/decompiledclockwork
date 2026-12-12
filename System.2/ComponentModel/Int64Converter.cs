using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 64-bit signed integer objects to and from various other representations.</summary>
	// Token: 0x0200056E RID: 1390
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Int64Converter : BaseNumberConverter
	{
		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x000E37E1 File Offset: 0x000E19E1
		internal override Type TargetType
		{
			get
			{
				return typeof(long);
			}
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x000E37ED File Offset: 0x000E19ED
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt64(value, radix);
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x000E37FB File Offset: 0x000E19FB
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return long.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x000E380A File Offset: 0x000E1A0A
		internal override object FromString(string value, CultureInfo culture)
		{
			return long.Parse(value, culture);
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x000E3818 File Offset: 0x000E1A18
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((long)value).ToString("G", formatInfo);
		}
	}
}
