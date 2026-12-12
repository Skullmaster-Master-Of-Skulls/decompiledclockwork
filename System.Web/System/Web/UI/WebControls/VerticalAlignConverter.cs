using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000510 RID: 1296
	internal class VerticalAlignConverter : EnumConverter
	{
		// Token: 0x06004116 RID: 16662 RVA: 0x000D4EBC File Offset: 0x000D30BC
		static VerticalAlignConverter()
		{
			VerticalAlignConverter.stringValues[0] = "NotSet";
			VerticalAlignConverter.stringValues[1] = "Top";
			VerticalAlignConverter.stringValues[2] = "Middle";
			VerticalAlignConverter.stringValues[3] = "Bottom";
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x000D4EF9 File Offset: 0x000D30F9
		public VerticalAlignConverter()
			: base(typeof(VerticalAlign))
		{
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x000A953E File Offset: 0x000A773E
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x000D4F0C File Offset: 0x000D310C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is string)
			{
				string text = ((string)value).Trim();
				if (text.Length == 0)
				{
					return VerticalAlign.NotSet;
				}
				if (text == "NotSet")
				{
					return VerticalAlign.NotSet;
				}
				if (text == "Top")
				{
					return VerticalAlign.Top;
				}
				if (text == "Middle")
				{
					return VerticalAlign.Middle;
				}
				if (text == "Bottom")
				{
					return VerticalAlign.Bottom;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x000A9603 File Offset: 0x000A7803
		public override bool CanConvertTo(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertTo(context, sourceType);
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x000D4F9C File Offset: 0x000D319C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && (int)value <= 3)
			{
				return VerticalAlignConverter.stringValues[(int)value];
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x04002500 RID: 9472
		private static string[] stringValues = new string[4];
	}
}
