using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Represents the <see langword="&lt;td&gt;" /> and <see langword="&lt;th&gt;" /> HTML elements in an <see cref="T:System.Web.UI.HtmlControls.HtmlTableRow" /> object.</summary>
	// Token: 0x0200035B RID: 859
	[ConstructorNeedsTag(true)]
	public class HtmlTableCell : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class using default values.</summary>
		// Token: 0x060027B1 RID: 10161 RVA: 0x00080E21 File Offset: 0x0007F021
		public HtmlTableCell()
			: base("td")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class, using the specified tag name.</summary>
		/// <param name="tagName">The element name of the tag. </param>
		// Token: 0x060027B2 RID: 10162 RVA: 0x00080E2E File Offset: 0x0007F02E
		public HtmlTableCell(string tagName)
			: base(tagName)
		{
		}

		/// <summary>Gets or sets the horizontal alignment of the content in the cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The horizontal alignment of the content in the cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060027B3 RID: 10163 RVA: 0x00080E38 File Offset: 0x0007F038
		// (set) Token: 0x060027B4 RID: 10164 RVA: 0x0007EB70 File Offset: 0x0007CD70
		[WebCategory("Layout")]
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

		/// <summary>Gets or sets the background color of the cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The background color of the cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />.</returns>
		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x00080E60 File Offset: 0x0007F060
		// (set) Token: 0x060027B6 RID: 10166 RVA: 0x00080C1C File Offset: 0x0007EE1C
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string BgColor
		{
			get
			{
				string text = base.Attributes["bgcolor"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["bgcolor"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the border color of the cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The border color of the cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />.</returns>
		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x00080E88 File Offset: 0x0007F088
		// (set) Token: 0x060027B8 RID: 10168 RVA: 0x00080C8C File Offset: 0x0007EE8C
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string BorderColor
		{
			get
			{
				string text = base.Attributes["bordercolor"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["bordercolor"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the number of columns occupied by a cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The number of columns occupied by the cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />. The default value is <see langword="-1" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x00080EB0 File Offset: 0x0007F0B0
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x00080EDE File Offset: 0x0007F0DE
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int ColSpan
		{
			get
			{
				string text = base.Attributes["colspan"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["colspan"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the height (in pixels) of the cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The height (in pixels) of the cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x00080EF8 File Offset: 0x0007F0F8
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x00080D5C File Offset: 0x0007EF5C
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Height
		{
			get
			{
				string text = base.Attributes["height"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["height"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets a value indicating whether the text in a cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class automatically continues on the next line when it reaches the end of the cell.</summary>
		/// <returns>
		///     <see langword="true" /> if the text does not automatically wrap in the cell; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x00080F20 File Offset: 0x0007F120
		// (set) Token: 0x060027BE RID: 10174 RVA: 0x00080F4E File Offset: 0x0007F14E
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
		public bool NoWrap
		{
			get
			{
				string text = base.Attributes["nowrap"];
				return text != null && text.Equals("nowrap");
			}
			set
			{
				if (value)
				{
					base.Attributes["nowrap"] = "nowrap";
					return;
				}
				base.Attributes["nowrap"] = null;
			}
		}

		/// <summary>Gets or sets the number of rows occupied by a cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The number of rows occupied by a cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class. The default value is <see langword="-1" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x00080F7C File Offset: 0x0007F17C
		// (set) Token: 0x060027C0 RID: 10176 RVA: 0x00080FAA File Offset: 0x0007F1AA
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int RowSpan
		{
			get
			{
				string text = base.Attributes["rowspan"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["rowspan"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the vertical alignment for the content of a cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The vertical alignment for the content of a cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060027C1 RID: 10177 RVA: 0x00080FC4 File Offset: 0x0007F1C4
		// (set) Token: 0x060027C2 RID: 10178 RVA: 0x00080FEC File Offset: 0x0007F1EC
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string VAlign
		{
			get
			{
				string text = base.Attributes["valign"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["valign"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the width (in pixels) of the cell represented by an instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> class.</summary>
		/// <returns>The width (in pixels) of the cell represented by an instance of <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" />. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x00081004 File Offset: 0x0007F204
		// (set) Token: 0x060027C4 RID: 10180 RVA: 0x00080D9C File Offset: 0x0007EF9C
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Width
		{
			get
			{
				string text = base.Attributes["width"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["width"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlTableCell" /> control's end tag.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x060027C5 RID: 10181 RVA: 0x00080E0A File Offset: 0x0007F00A
		protected override void RenderEndTag(HtmlTextWriter writer)
		{
			base.RenderEndTag(writer);
			writer.WriteLine();
		}
	}
}
