using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 16-bit signed integer objects to and from other representations.</summary>
	// Token: 0x0200056C RID: 1388
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Int16Converter : BaseNumberConverter
	{
		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060033A8 RID: 13224 RVA: 0x000E3720 File Offset: 0x000E1920
		internal override Type TargetType
		{
			get
			{
				return typeof(short);
			}
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x000E372C File Offset: 0x000E192C
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt16(value, radix);
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x000E373A File Offset: 0x000E193A
		internal override object FromString(string value, CultureInfo culture)
		{
			return short.Parse(value, culture);
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x000E3748 File Offset: 0x000E1948
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return short.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x000E3758 File Offset: 0x000E1958
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((short)value).ToString("G", formatInfo);
		}
	}
}
