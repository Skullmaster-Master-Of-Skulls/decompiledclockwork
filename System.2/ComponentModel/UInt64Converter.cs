using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 64-bit unsigned integer objects to and from other representations.</summary>
	// Token: 0x020005B8 RID: 1464
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class UInt64Converter : BaseNumberConverter
	{
		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x060036E2 RID: 14050 RVA: 0x000EEDB1 File Offset: 0x000ECFB1
		internal override Type TargetType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000EEDBD File Offset: 0x000ECFBD
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt64(value, radix);
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x000EEDCB File Offset: 0x000ECFCB
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return ulong.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x000EEDDA File Offset: 0x000ECFDA
		internal override object FromString(string value, CultureInfo culture)
		{
			return ulong.Parse(value, culture);
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x000EEDE8 File Offset: 0x000ECFE8
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((ulong)value).ToString("G", formatInfo);
		}
	}
}
