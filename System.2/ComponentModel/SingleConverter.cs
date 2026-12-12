using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert single-precision, floating point number objects to and from various other representations.</summary>
	// Token: 0x020005AA RID: 1450
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class SingleConverter : BaseNumberConverter
	{
		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06003607 RID: 13831 RVA: 0x000EBC05 File Offset: 0x000E9E05
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06003608 RID: 13832 RVA: 0x000EBC08 File Offset: 0x000E9E08
		internal override Type TargetType
		{
			get
			{
				return typeof(float);
			}
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000EBC14 File Offset: 0x000E9E14
		internal override object FromString(string value, int radix)
		{
			return Convert.ToSingle(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000EBC26 File Offset: 0x000E9E26
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return float.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000EBC39 File Offset: 0x000E9E39
		internal override object FromString(string value, CultureInfo culture)
		{
			return float.Parse(value, culture);
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000EBC48 File Offset: 0x000E9E48
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((float)value).ToString("R", formatInfo);
		}
	}
}
