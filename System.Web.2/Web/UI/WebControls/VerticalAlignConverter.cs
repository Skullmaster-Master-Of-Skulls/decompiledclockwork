using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000683 RID: 1667
	internal class VerticalAlignConverter : EnumConverter
	{
		// Token: 0x060051D9 RID: 20953 RVA: 0x0014B02A File Offset: 0x0014A02A
		static VerticalAlignConverter()
		{
			VerticalAlignConverter.stringValues[0] = "NotSet";
			VerticalAlignConverter.stringValues[1] = "Top";
			VerticalAlignConverter.stringValues[2] = "Middle";
			VerticalAlignConverter.stringValues[3] = "Bottom";
		}

		// Token: 0x060051DA RID: 20954 RVA: 0x0014B067 File Offset: 0x0014A067
		public VerticalAlignConverter()
			: base(typeof(VerticalAlign))
		{
		}

		// Token: 0x060051DB RID: 20955 RVA: 0x0014B079 File Offset: 0x0014A079
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x0014B094 File Offset: 0x0014A094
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
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == "NotSet")
					{
						return VerticalAlign.NotSet;
					}
					if (text2 == "Top")
					{
						return VerticalAlign.Top;
					}
					if (text2 == "Middle")
					{
						return VerticalAlign.Middle;
					}
					if (text2 == "Bottom")
					{
						return VerticalAlign.Bottom;
					}
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x0014B129 File Offset: 0x0014A129
		public override bool CanConvertTo(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertTo(context, sourceType);
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x0014B142 File Offset: 0x0014A142
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && (int)value <= 3)
			{
				return VerticalAlignConverter.stringValues[(int)value];
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x04002DD1 RID: 11729
		private static string[] stringValues = new string[4];
	}
}
