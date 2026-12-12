using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200049A RID: 1178
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HtmlImage : HtmlControl
	{
		// Token: 0x060036FB RID: 14075 RVA: 0x000ECFB2 File Offset: 0x000EBFB2
		public HtmlImage()
			: base("img")
		{
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060036FC RID: 14076 RVA: 0x000ECFC0 File Offset: 0x000EBFC0
		// (set) Token: 0x060036FD RID: 14077 RVA: 0x000ECFE8 File Offset: 0x000EBFE8
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Appearance")]
		[Localizable(true)]
		public string Alt
		{
			get
			{
				string text = base.Attributes["alt"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["alt"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060036FE RID: 14078 RVA: 0x000ED000 File Offset: 0x000EC000
		// (set) Token: 0x060036FF RID: 14079 RVA: 0x000ED028 File Offset: 0x000EC028
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Appearance")]
		public string Align
		{
			get
			{
				string text = base.Attributes["align"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["align"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06003700 RID: 14080 RVA: 0x000ED040 File Offset: 0x000EC040
		// (set) Token: 0x06003701 RID: 14081 RVA: 0x000ED06E File Offset: 0x000EC06E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		public int Border
		{
			get
			{
				string text = base.Attributes["border"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["border"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06003702 RID: 14082 RVA: 0x000ED088 File Offset: 0x000EC088
		// (set) Token: 0x06003703 RID: 14083 RVA: 0x000ED0B6 File Offset: 0x000EC0B6
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(100)]
		[WebCategory("Layout")]
		public int Height
		{
			get
			{
				string text = base.Attributes["height"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["height"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06003704 RID: 14084 RVA: 0x000ED0D0 File Offset: 0x000EC0D0
		// (set) Token: 0x06003705 RID: 14085 RVA: 0x000ED0F8 File Offset: 0x000EC0F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06003706 RID: 14086 RVA: 0x000ED110 File Offset: 0x000EC110
		// (set) Token: 0x06003707 RID: 14087 RVA: 0x000ED13E File Offset: 0x000EC13E
		[WebCategory("Layout")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(100)]
		public int Width
		{
			get
			{
				string text = base.Attributes["width"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["width"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x000ED156 File Offset: 0x000EC156
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
