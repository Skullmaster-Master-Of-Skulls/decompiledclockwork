using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 8-bit unsigned integer objects to and from various other representations.</summary>
	// Token: 0x0200051E RID: 1310
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ByteConverter : BaseNumberConverter
	{
		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060031B4 RID: 12724 RVA: 0x000DFA15 File Offset: 0x000DDC15
		internal override Type TargetType
		{
			get
			{
				return typeof(byte);
			}
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000DFA21 File Offset: 0x000DDC21
		internal override object FromString(string value, int radix)
		{
			return Convert.ToByte(value, radix);
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000DFA2F File Offset: 0x000DDC2F
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return byte.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x000DFA3E File Offset: 0x000DDC3E
		internal override object FromString(string value, CultureInfo culture)
		{
			return byte.Parse(value, culture);
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x000DFA4C File Offset: 0x000DDC4C
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((byte)value).ToString("G", formatInfo);
		}
	}
}
