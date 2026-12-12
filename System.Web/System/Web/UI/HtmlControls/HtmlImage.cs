using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access for the HTML <see langword="&lt;img&gt;" /> element on the server.</summary>
	// Token: 0x0200034A RID: 842
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlImage : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlImage" /> class.</summary>
		// Token: 0x060026B4 RID: 9908 RVA: 0x0007EAD5 File Offset: 0x0007CCD5
		public HtmlImage()
			: base("img")
		{
		}

		/// <summary>Gets or sets the alternative caption the browser displays if an image is unavailable or currently downloading and not yet finished.</summary>
		/// <returns>A string that contains the alternative caption for the browser to use when the image is unavailable.</returns>
		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x0007EAE4 File Offset: 0x0007CCE4
		// (set) Token: 0x060026B6 RID: 9910 RVA: 0x0007EB0C File Offset: 0x0007CD0C
		[WebCategory("Appearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
				if (this.RenderingCompatibility >= VersionUtil.Framework45)
				{
					base.Attributes["alt"] = value;
					return;
				}
				base.Attributes["alt"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the alignment of the image relative to other Web page elements.</summary>
		/// <returns>A string that specifies the alignment of the image relative to other Web page elements.</returns>
		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x0007EB48 File Offset: 0x0007CD48
		// (set) Token: 0x060026B8 RID: 9912 RVA: 0x0007EB70 File Offset: 0x0007CD70
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		/// <summary>Gets or sets the width of a frame for an image.</summary>
		/// <returns>The width (in pixels) of a frame for an image.</returns>
		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060026B9 RID: 9913 RVA: 0x0007EB88 File Offset: 0x0007CD88
		// (set) Token: 0x060026BA RID: 9914 RVA: 0x0007EBB6 File Offset: 0x0007CDB6
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		/// <summary>Gets or sets the height of the image.</summary>
		/// <returns>The height of the image.</returns>
		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x0007EBD0 File Offset: 0x0007CDD0
		// (set) Token: 0x060026BC RID: 9916 RVA: 0x0007EBFE File Offset: 0x0007CDFE
		[WebCategory("Layout")]
		[DefaultValue(100)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		/// <summary>Gets or sets the source of the image file to display.</summary>
		/// <returns>A string that contains the path to an image file to display.</returns>
		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x0007EC18 File Offset: 0x0007CE18
		// (set) Token: 0x060026BE RID: 9918 RVA: 0x0007DC0C File Offset: 0x0007BE0C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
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

		/// <summary>Gets or sets the width of the image.</summary>
		/// <returns>The width of the image.</returns>
		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x0007EC40 File Offset: 0x0007CE40
		// (set) Token: 0x060026C0 RID: 9920 RVA: 0x0007EC6E File Offset: 0x0007CE6E
		[WebCategory("Layout")]
		[DefaultValue(100)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlImage" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.HtmlControls.HtmlImage.Src" /> property contains a malformed URL.</exception>
		// Token: 0x060026C1 RID: 9921 RVA: 0x0007DCA8 File Offset: 0x0007BEA8
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
