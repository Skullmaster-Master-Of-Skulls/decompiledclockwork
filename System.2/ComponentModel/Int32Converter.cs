using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 32-bit signed integer objects to and from other representations.</summary>
	// Token: 0x0200056D RID: 1389
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Int32Converter : BaseNumberConverter
	{
		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060033AE RID: 13230 RVA: 0x000E3781 File Offset: 0x000E1981
		internal override Type TargetType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x000E378D File Offset: 0x000E198D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt32(value, radix);
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x000E379B File Offset: 0x000E199B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return int.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x000E37AA File Offset: 0x000E19AA
		internal override object FromString(string value, CultureInfo culture)
		{
			return int.Parse(value, culture);
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x000E37B8 File Offset: 0x000E19B8
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((int)value).ToString("G", formatInfo);
		}
	}
}
