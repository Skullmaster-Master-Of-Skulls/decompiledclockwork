using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access on the server to the HTML <see langword="&lt;table&gt;" /> element.</summary>
	// Token: 0x0200035A RID: 858
	[ParseChildren(true, "Rows")]
	public class HtmlTable : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> class.</summary>
		// Token: 0x06002798 RID: 10136 RVA: 0x00080BBE File Offset: 0x0007EDBE
		public HtmlTable()
			: base("table")
		{
		}

		/// <summary>Gets or sets the alignment of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control in relation to other elements on the Web page.</summary>
		/// <returns>The alignment of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control in relation to other elements on the Web page. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002799 RID: 10137 RVA: 0x00080BCC File Offset: 0x0007EDCC
		// (set) Token: 0x0600279A RID: 10138 RVA: 0x0007EB70 File Offset: 0x0007CD70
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

		/// <summary>Gets or sets the background color of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The background color of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600279B RID: 10139 RVA: 0x00080BF4 File Offset: 0x0007EDF4
		// (set) Token: 0x0600279C RID: 10140 RVA: 0x00080C1C File Offset: 0x0007EE1C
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

		/// <summary>Gets or sets the width (in pixels) of the border of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The width (in pixels) of the border of an <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. The default is -1, which indicates that the border width is not set.</returns>
		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x0600279D RID: 10141 RVA: 0x00080C34 File Offset: 0x0007EE34
		// (set) Token: 0x0600279E RID: 10142 RVA: 0x0007EBB6 File Offset: 0x0007CDB6
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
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

		/// <summary>Gets or sets the border color of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The border color of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x0600279F RID: 10143 RVA: 0x00080C64 File Offset: 0x0007EE64
		// (set) Token: 0x060027A0 RID: 10144 RVA: 0x00080C8C File Offset: 0x0007EE8C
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

		/// <summary>Gets or sets the amount of space (in pixels) between the contents of a cell and the cell's border in the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The amount of space (in pixels) between the contents of a cell and the cell's border in the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. The default value is -1, which indicates that this property is not set.</returns>
		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x00080CA4 File Offset: 0x0007EEA4
		// (set) Token: 0x060027A2 RID: 10146 RVA: 0x00080CD2 File Offset: 0x0007EED2
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int CellPadding
		{
			get
			{
				string text = base.Attributes["cellpadding"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["cellpadding"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the amount of space (in pixels) between adjacent cells in the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The amount of space (in pixels) between adjacent cells in the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. The default value is -1, which indicates that this property is not set.</returns>
		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x00080CEC File Offset: 0x0007EEEC
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x00080D1A File Offset: 0x0007EF1A
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int CellSpacing
		{
			get
			{
				string text = base.Attributes["cellspacing"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["cellspacing"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the content between the opening and closing tags of the control, without automatically converting special characters to their equivalent HTML entities. This property is not supported for this control.</summary>
		/// <returns>The content between the opening and closing tags of the control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to read from or assign a value to this property. </exception>
		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x0007FF43 File Offset: 0x0007E143
		// (set) Token: 0x060027A6 RID: 10150 RVA: 0x0007FF43 File Offset: 0x0007E143
		public override string InnerHtml
		{
			get
			{
				throw new NotSupportedException(SR.GetString("InnerHtml_not_supported", new object[] { base.GetType().Name }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("InnerHtml_not_supported", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets or sets the content between the opening and closing tags of the control, with automatic conversion of special characters to their equivalent HTML entities. This property is not supported for this control.</summary>
		/// <returns>The content between the opening and closing tags of the control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to read from or assign a value to this property. </exception>
		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x0007FF68 File Offset: 0x0007E168
		// (set) Token: 0x060027A8 RID: 10152 RVA: 0x0007FF68 File Offset: 0x0007E168
		public override string InnerText
		{
			get
			{
				throw new NotSupportedException(SR.GetString("InnerText_not_supported", new object[] { base.GetType().Name }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("InnerText_not_supported", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets or sets the height of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The height of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</returns>
		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x00080D34 File Offset: 0x0007EF34
		// (set) Token: 0x060027AA RID: 10154 RVA: 0x00080D5C File Offset: 0x0007EF5C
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

		/// <summary>Gets or sets the width of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>The width of the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</returns>
		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x00080D74 File Offset: 0x0007EF74
		// (set) Token: 0x060027AC RID: 10156 RVA: 0x00080D9C File Offset: 0x0007EF9C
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

		/// <summary>Gets an <see cref="T:System.Web.UI.HtmlControls.HtmlTableRowCollection" /> collection that contains all the rows in the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.HtmlControls.HtmlTableRowCollection" /> that contains all the rows in the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control.</returns>
		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x00080DB4 File Offset: 0x0007EFB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[IgnoreUnknownContent]
		public virtual HtmlTableRowCollection Rows
		{
			get
			{
				if (this.rows == null)
				{
					this.rows = new HtmlTableRowCollection(this);
				}
				return this.rows;
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control's child controls to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content. </param>
		// Token: 0x060027AE RID: 10158 RVA: 0x00080DD0 File Offset: 0x0007EFD0
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			writer.WriteLine();
			int num = writer.Indent;
			writer.Indent = num + 1;
			base.RenderChildren(writer);
			num = writer.Indent;
			writer.Indent = num - 1;
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control's end tag.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content. </param>
		// Token: 0x060027AF RID: 10159 RVA: 0x00080E0A File Offset: 0x0007F00A
		protected override void RenderEndTag(HtmlTextWriter writer)
		{
			base.RenderEndTag(writer);
			writer.WriteLine();
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> object for the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains the <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control's child server controls.</returns>
		// Token: 0x060027B0 RID: 10160 RVA: 0x00080E19 File Offset: 0x0007F019
		protected override ControlCollection CreateControlCollection()
		{
			return new HtmlTable.HtmlTableRowControlCollection(this);
		}

		// Token: 0x04001DD8 RID: 7640
		private HtmlTableRowCollection rows;

		/// <summary>Represents a collection of <see cref="T:System.Web.UI.HtmlControls.HtmlTableRow" /> objects that are the rows of an <see cref="T:System.Web.UI.HtmlControls.HtmlTable" /> control. </summary>
		// Token: 0x0200098D RID: 2445
		protected class HtmlTableRowControlCollection : ControlCollection
		{
			// Token: 0x06006A65 RID: 27237 RVA: 0x00061A10 File Offset: 0x0005FC10
			internal HtmlTableRowControlCollection(Control owner)
				: base(owner)
			{
			}

			/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the collection.</summary>
			/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the collection.</param>
			/// <exception cref="T:System.ArgumentException">The added control must be of type <see cref="T:System.Web.UI.HtmlControls.HtmlTableRow" />.</exception>
			// Token: 0x06006A66 RID: 27238 RVA: 0x0017BAFC File Offset: 0x00179CFC
			public override void Add(Control child)
			{
				if (child is HtmlTableRow)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"HtmlTable",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the collection. The new control is added to the array at the specified index location.</summary>
			/// <param name="index">The location in the array at which to add the child control. </param>
			/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the collection. </param>
			/// <exception cref="T:System.ArgumentException">The added control must be of type <see cref="T:System.Web.UI.HtmlControls.HtmlTableRow" />. </exception>
			// Token: 0x06006A67 RID: 27239 RVA: 0x0017BB50 File Offset: 0x00179D50
			public override void AddAt(int index, Control child)
			{
				if (child is HtmlTableRow)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"HtmlTable",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
