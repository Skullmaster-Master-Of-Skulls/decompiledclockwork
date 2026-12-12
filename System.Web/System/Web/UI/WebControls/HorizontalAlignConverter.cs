using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000430 RID: 1072
	internal class HorizontalAlignConverter : EnumConverter
	{
		// Token: 0x060033F6 RID: 13302 RVA: 0x000A94D8 File Offset: 0x000A76D8
		static HorizontalAlignConverter()
		{
			HorizontalAlignConverter.stringValues[0] = "NotSet";
			HorizontalAlignConverter.stringValues[1] = "Left";
			HorizontalAlignConverter.stringValues[2] = "Center";
			HorizontalAlignConverter.stringValues[3] = "Right";
			HorizontalAlignConverter.stringValues[4] = "Justify";
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x000A952C File Offset: 0x000A772C
		public HorizontalAlignConverter()
			: base(typeof(HorizontalAlign))
		{
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000A953E File Offset: 0x000A773E
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000A955C File Offset: 0x000A775C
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
					return HorizontalAlign.NotSet;
				}
				if (text == "NotSet")
				{
					return HorizontalAlign.NotSet;
				}
				if (text == "Left")
				{
					return HorizontalAlign.Left;
				}
				if (text == "Center")
				{
					return HorizontalAlign.Center;
				}
				if (text == "Right")
				{
					return HorizontalAlign.Right;
				}
				if (text == "Justify")
				{
					return HorizontalAlign.Justify;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000A9603 File Offset: 0x000A7803
		public override bool CanConvertTo(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertTo(context, sourceType);
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000A9621 File Offset: 0x000A7821
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && (int)value <= 4)
			{
				return HorizontalAlignConverter.stringValues[(int)value];
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0400218A RID: 8586
		private static string[] stringValues = new string[5];
	}
}
