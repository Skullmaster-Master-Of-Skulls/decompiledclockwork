using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x02000066 RID: 102
	internal class SystemTypeConverter : TypeConverter
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x0000EBF9 File Offset: 0x0000DBF9
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000EC08 File Offset: 0x0000DC08
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(Type);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000EC18 File Offset: 0x0000DC18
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
			return TypeHelper.GetType((string)value, true);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000EC7C File Offset: 0x0000DC7C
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
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return ((Type)value).ToString();
		}
	}
}
