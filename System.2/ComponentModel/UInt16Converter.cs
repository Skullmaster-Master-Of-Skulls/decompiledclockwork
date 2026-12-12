using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 16-bit unsigned integer objects to and from other representations.</summary>
	// Token: 0x020005B6 RID: 1462
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class UInt16Converter : BaseNumberConverter
	{
		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x000EECEF File Offset: 0x000ECEEF
		internal override Type TargetType
		{
			get
			{
				return typeof(ushort);
			}
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x000EECFB File Offset: 0x000ECEFB
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt16(value, radix);
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x000EED09 File Offset: 0x000ECF09
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return ushort.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x000EED18 File Offset: 0x000ECF18
		internal override object FromString(string value, CultureInfo culture)
		{
			return ushort.Parse(value, culture);
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x000EED28 File Offset: 0x000ECF28
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((ushort)value).ToString("G", formatInfo);
		}
	}
}
