using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	// Token: 0x0200076C RID: 1900
	internal sealed class VersionConverter : ConfigurationConverterBase
	{
		// Token: 0x06005B93 RID: 23443 RVA: 0x0013D474 File Offset: 0x0013B674
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return new Version((string)value);
		}

		// Token: 0x06005B94 RID: 23444 RVA: 0x0013D484 File Offset: 0x0013B684
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			Version version = (Version)value;
			return version.ToString();
		}
	}
}
