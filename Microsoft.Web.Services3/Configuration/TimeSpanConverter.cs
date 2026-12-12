using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x02000065 RID: 101
	internal class TimeSpanConverter : TypeConverter
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x0000EAF1 File Offset: 0x0000DAF1
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000EB00 File Offset: 0x0000DB00
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(TimeSpan);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000EB10 File Offset: 0x0000DB10
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.GetType() != typeof(string))
			{
				throw new ArgumentOutOfRangeException("value", SR.GetString("WSE1501", new object[] { value.GetType().ToString() }));
			}
			int num = Convert.ToInt32(value as string, CultureInfo.CurrentCulture);
			return TimeSpan.FromSeconds((double)num);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000EB88 File Offset: 0x0000DB88
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType != typeof(string))
			{
				throw new ArgumentOutOfRangeException("destinationType", SR.GetString("WSE1501", new object[] { destinationType.ToString() }));
			}
			return Convert.ToString(((TimeSpan)value).Seconds, CultureInfo.CurrentCulture);
		}
	}
}
