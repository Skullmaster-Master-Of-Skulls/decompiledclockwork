using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.Services.Configuration
{
	// Token: 0x0200001D RID: 29
	internal class TypeAndNameConverter : TypeConverter
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00003372 File Offset: 0x00001572
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003390 File Offset: 0x00001590
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return new TypeAndName((string)value);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000033B0 File Offset: 0x000015B0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			TypeAndName typeAndName = (TypeAndName)value;
			if (typeAndName.name != null)
			{
				return typeAndName.name;
			}
			return typeAndName.type.AssemblyQualifiedName;
		}
	}
}
