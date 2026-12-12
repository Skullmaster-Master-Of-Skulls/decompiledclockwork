using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert double-precision, floating point number objects to and from various other representations.</summary>
	// Token: 0x02000546 RID: 1350
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DoubleConverter : BaseNumberConverter
	{
		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060032C2 RID: 12994 RVA: 0x000E221E File Offset: 0x000E041E
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060032C3 RID: 12995 RVA: 0x000E2221 File Offset: 0x000E0421
		internal override Type TargetType
		{
			get
			{
				return typeof(double);
			}
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000E222D File Offset: 0x000E042D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToDouble(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x000E223F File Offset: 0x000E043F
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return double.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x060032C6 RID: 12998 RVA: 0x000E2252 File Offset: 0x000E0452
		internal override object FromString(string value, CultureInfo culture)
		{
			return double.Parse(value, culture);
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x000E2260 File Offset: 0x000E0460
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((double)value).ToString("R", formatInfo);
		}
	}
}
