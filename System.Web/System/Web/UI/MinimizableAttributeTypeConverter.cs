using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI
{
	// Token: 0x020002C6 RID: 710
	internal class MinimizableAttributeTypeConverter : BooleanConverter
	{
		// Token: 0x06002007 RID: 8199 RVA: 0x00065D2B File Offset: 0x00063F2B
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x00065D4C File Offset: 0x00063F4C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			if (text.Length > 0 && !string.Equals(text, "false", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}
}
