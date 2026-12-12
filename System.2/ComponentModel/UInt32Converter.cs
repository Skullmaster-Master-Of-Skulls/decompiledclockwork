using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 32-bit unsigned integer objects to and from various other representations.</summary>
	// Token: 0x020005B7 RID: 1463
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class UInt32Converter : BaseNumberConverter
	{
		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x060036DC RID: 14044 RVA: 0x000EED51 File Offset: 0x000ECF51
		internal override Type TargetType
		{
			get
			{
				return typeof(uint);
			}
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000EED5D File Offset: 0x000ECF5D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt32(value, radix);
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x000EED6B File Offset: 0x000ECF6B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return uint.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x000EED7A File Offset: 0x000ECF7A
		internal override object FromString(string value, CultureInfo culture)
		{
			return uint.Parse(value, culture);
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x000EED88 File Offset: 0x000ECF88
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((uint)value).ToString("G", formatInfo);
		}
	}
}
