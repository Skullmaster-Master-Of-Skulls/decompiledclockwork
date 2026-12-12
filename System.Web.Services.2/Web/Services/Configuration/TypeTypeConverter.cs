using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.Services.Configuration
{
	// Token: 0x02000019 RID: 25
	internal class TypeTypeConverter : TypeAndNameConverter
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00003009 File Offset: 0x00001209
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003014 File Offset: 0x00001214
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				TypeAndName typeAndName = (TypeAndName)base.ConvertFrom(context, culture, value);
				return typeAndName.type;
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003048 File Offset: 0x00001248
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				TypeAndName typeAndName = new TypeAndName((Type)value);
				return base.ConvertTo(context, culture, typeAndName, destinationType);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
