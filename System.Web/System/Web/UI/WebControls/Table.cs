using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a table on a Web page.</summary>
	// Token: 0x020004E1 RID: 1249
	[DefaultProperty("Rows")]
	[ParseChildren(true, "Rows")]
	[Designer("System.Web.UI.Design.WebControls.TableDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class Table : WebControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Table" /> class.</summary>
		// Token: 0x06003E63 RID: 15971 RVA: 0x000889F6 File Offset: 0x00086BF6
		public Table()
			: base(HtmlTextWriterTag.Table)
		{
		}

		/// <summary>Gets or sets the URL of the background image to display behind the <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		/// <returns>The URL of the background image for the <see cref="T:System.Web.UI.WebControls.Table" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06003E64 RID: 15972 RVA: 0x000960AD File Offset: 0x000942AD
		// (set) Token: 0x06003E65 RID: 15973 RVA: 0x000960CD File Offset: 0x000942CD
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("Table_BackImageUrl")]
		public virtual string BackImageUrl
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return string.Empty;
				}
				return ((TableStyle)base.ControlStyle).BackImageUrl;
			}
			set
			{
				((TableStyle)base.ControlStyle).BackImageUrl = value;
			}
		}

		/// <summary>Gets or sets the text to render in an HTML caption element in a <see cref="T:System.Web.UI.WebControls.Table" /> control. This property is provided to make the control more accessible to users of Assistive Technology devices.</summary>
		/// <returns>A string that represents the text to render in an HTML caption element in a <see cref="T:System.Web.UI.WebControls.Table" /> control. The default value is an empty string ("").</returns>
		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06003E66 RID: 15974 RVA: 0x000C905C File Offset: 0x000C725C
		// (set) Token: 0x06003E67 RID: 15975 RVA: 0x000852C9 File Offset: 0x000834C9
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_Caption")]
		public virtual string Caption
		{
			get
			{
				string text = (string)this.ViewState["Caption"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		/// <summary>Gets or sets the horizontal or vertical position of the HTML caption element in a <see cref="T:System.Web.UI.WebControls.Table" /> control. This property is provided to make the control more accessible to users of Assistive Technology devices.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> enumeration values. The default value is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> enumeration values. </exception>
		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x000C908C File Offset: 0x000C728C
		// (set) Token: 0x06003E69 RID: 15977 RVA: 0x00085305 File Offset: 0x00083505
		[DefaultValue(TableCaptionAlign.NotSet)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_CaptionAlign")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				object obj = this.ViewState["CaptionAlign"];
				if (obj == null)
				{
					return TableCaptionAlign.NotSet;
				}
				return (TableCaptionAlign)obj;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CaptionAlign"] = value;
			}
		}

		/// <summary>Gets or sets the amount of space between the contents of a cell and the cell's border. </summary>
		/// <returns>The amount of space, in pixels, between the contents of a cell and the cell's border. The default value is -1, which indicates that the property has not been set.</returns>
		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06003E6A RID: 15978 RVA: 0x00085330 File Offset: 0x00083530
		// (set) Token: 0x06003E6B RID: 15979 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[WebSysDescription("Table_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		/// <summary>Gets or sets the amount of space between cells. </summary>
		/// <returns>The amount of space, in pixels, between cells. The default value is -1, which indicates that the property has not been set.</returns>
		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x0008E370 File Offset: 0x0008C570
		// (set) Token: 0x06003E6D RID: 15981 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[WebSysDescription("Table_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		/// <summary>Gets or sets the grid line style to display in the <see cref="T:System.Web.UI.WebControls.Table" /> control. </summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.GridLines" /> enumeration values. The default value is <see langword="None" />.</returns>
		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06003E6E RID: 15982 RVA: 0x00098BB4 File Offset: 0x00096DB4
		// (set) Token: 0x06003E6F RID: 15983 RVA: 0x0008553E File Offset: 0x0008373E
		[WebCategory("Appearance")]
		[DefaultValue(GridLines.None)]
		[WebSysDescription("Table_GridLines")]
		public virtual GridLines GridLines
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return GridLines.None;
				}
				return ((TableStyle)base.ControlStyle).GridLines;
			}
			set
			{
				((TableStyle)base.ControlStyle).GridLines = value;
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x000C90B5 File Offset: 0x000C72B5
		// (set) Token: 0x06003E71 RID: 15985 RVA: 0x000C90BD File Offset: 0x000C72BD
		internal bool HasRowSections
		{
			get
			{
				return this._hasRowSections;
			}
			set
			{
				this._hasRowSections = value;
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the <see cref="T:System.Web.UI.WebControls.Table" /> control on the page.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration values. The default value is <see langword="NotSet" />.</returns>
		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x00085551 File Offset: 0x00083751
		// (set) Token: 0x06003E73 RID: 15987 RVA: 0x0008556D File Offset: 0x0008376D
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("Table_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06003E74 RID: 15988 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets the collection of rows in the <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableRowCollection" /> that contains the <see cref="T:System.Web.UI.WebControls.TableRow" /> objects in the <see cref="T:System.Web.UI.WebControls.Table" /> control.</returns>
		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06003E75 RID: 15989 RVA: 0x000C90C6 File Offset: 0x000C72C6
		[MergableProperty(false)]
		[WebSysDescription("Table_Rows")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual TableRowCollection Rows
		{
			get
			{
				if (this._rows == null)
				{
					this._rows = new TableRowCollection(this);
				}
				return this._rows;
			}
		}

		/// <summary>Adds HTML attributes and styles that need to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" />.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		// Token: 0x06003E76 RID: 15990 RVA: 0x000C90E4 File Offset: 0x000C72E4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.ControlStyleCreated && (base.EnableLegacyRendering || writer is Html32TextWriter))
			{
				Color borderColor = this.BorderColor;
				if (!borderColor.IsEmpty)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Bordercolor, ColorTranslator.ToHtml(borderColor));
				}
			}
			string text = "0";
			bool flag = false;
			if (base.ControlStyleCreated)
			{
				Unit borderWidth = this.BorderWidth;
				GridLines gridLines = this.GridLines;
				if (gridLines != GridLines.None)
				{
					if (borderWidth.IsEmpty || borderWidth.Type != UnitType.Pixel)
					{
						text = "1";
						flag = true;
					}
					else
					{
						text = ((int)borderWidth.Value).ToString(NumberFormatInfo.InvariantInfo);
					}
				}
			}
			if (this.RenderingCompatibility < VersionUtil.Framework40 || flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Border, text);
			}
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> object to hold the <see cref="T:System.Web.UI.WebControls.TableRow" /> controls of the current <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> object to contain the <see cref="T:System.Web.UI.WebControls.TableRow" /> controls of the current <see cref="T:System.Web.UI.WebControls.Table" /> control.</returns>
		// Token: 0x06003E77 RID: 15991 RVA: 0x000C91A0 File Offset: 0x000C73A0
		protected override ControlCollection CreateControlCollection()
		{
			return new Table.RowControlCollection(this);
		}

		/// <summary>Gets a reference to a collection of properties that define the appearance of a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> object that contains the properties that define the appearance of the <see cref="T:System.Web.UI.WebControls.Table" /> control.</returns>
		// Token: 0x06003E78 RID: 15992 RVA: 0x0008E4CD File Offset: 0x0008C6CD
		protected override Style CreateControlStyle()
		{
			return new TableStyle(this.ViewState);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.Table" /> control when a form is posted back to the server.</summary>
		/// <param name="argument">A <see cref="T:System.String" /> that represents the argument for the event. </param>
		// Token: 0x06003E79 RID: 15993 RVA: 0x000C91A8 File Offset: 0x000C73A8
		protected virtual void RaisePostBackEvent(string argument)
		{
			base.ValidateEvent(this.UniqueID, argument);
			if (base.AdapterInternal != null)
			{
				IPostBackEventHandler postBackEventHandler = base.AdapterInternal as IPostBackEventHandler;
				if (postBackEventHandler != null)
				{
					postBackEventHandler.RaisePostBackEvent(argument);
				}
			}
		}

		/// <summary>Renders the HTML opening tag of the <see cref="T:System.Web.UI.WebControls.Table" /> control to the specified writer. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06003E7A RID: 15994 RVA: 0x000C91E0 File Offset: 0x000C73E0
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			base.RenderBeginTag(writer);
			string caption = this.Caption;
			if (caption.Length != 0)
			{
				TableCaptionAlign captionAlign = this.CaptionAlign;
				if (captionAlign != TableCaptionAlign.NotSet)
				{
					string text = "Right";
					switch (captionAlign)
					{
					case TableCaptionAlign.Top:
						text = "Top";
						break;
					case TableCaptionAlign.Bottom:
						text = "Bottom";
						break;
					case TableCaptionAlign.Left:
						text = "Left";
						break;
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Align, text);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Caption);
				writer.Write(caption);
				writer.RenderEndTag();
			}
		}

		/// <summary>Renders the rows in the table control to the specified writer.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		/// <exception cref="T:System.Web.HttpException">The table sections are not in order.</exception>
		// Token: 0x06003E7B RID: 15995 RVA: 0x000C925C File Offset: 0x000C745C
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			TableRowCollection rows = this.Rows;
			int count = rows.Count;
			if (count > 0)
			{
				if (this.HasRowSections)
				{
					TableRowSection tableRowSection = TableRowSection.TableHeader;
					bool flag = false;
					foreach (object obj in rows)
					{
						TableRow tableRow = (TableRow)obj;
						if (tableRow.TableSection < tableRowSection)
						{
							throw new HttpException(SR.GetString("Table_SectionsMustBeInOrder", new object[] { this.ID }));
						}
						if (tableRowSection < tableRow.TableSection || (tableRow.TableSection == TableRowSection.TableHeader && !flag))
						{
							if (flag)
							{
								writer.RenderEndTag();
							}
							tableRowSection = tableRow.TableSection;
							flag = true;
							switch (tableRowSection)
							{
							case TableRowSection.TableHeader:
								writer.RenderBeginTag(HtmlTextWriterTag.Thead);
								break;
							case TableRowSection.TableBody:
								writer.RenderBeginTag(HtmlTextWriterTag.Tbody);
								break;
							case TableRowSection.TableFooter:
								writer.RenderBeginTag(HtmlTextWriterTag.Tfoot);
								break;
							}
						}
						tableRow.RenderControl(writer);
					}
					writer.RenderEndTag();
					return;
				}
				foreach (object obj2 in rows)
				{
					TableRow tableRow2 = (TableRow)obj2;
					tableRow2.RenderControl(writer);
				}
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06003E7C RID: 15996 RVA: 0x000C93B8 File Offset: 0x000C75B8
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x04002406 RID: 9222
		private TableRowCollection _rows;

		// Token: 0x04002407 RID: 9223
		private bool _hasRowSections;

		/// <summary>Represents the collection of <see cref="T:System.Web.UI.WebControls.TableRow" /> objects in a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
		// Token: 0x020009C5 RID: 2501
		protected class RowControlCollection : ControlCollection
		{
			// Token: 0x06006C51 RID: 27729 RVA: 0x00061A10 File Offset: 0x0005FC10
			internal RowControlCollection(Control owner)
				: base(owner)
			{
			}

			/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the <see cref="T:System.Web.UI.WebControls.Table.RowControlCollection" /> collection.</summary>
			/// <param name="child">The <see cref="T:System.Web.UI.Control" /> to add to the <see cref="T:System.Web.UI.WebControls.Table.RowControlCollection" />. </param>
			/// <exception cref="T:System.ArgumentException">The object specified by <paramref name="child" /> is not a <see cref="T:System.Web.UI.WebControls.TableRow" />. </exception>
			// Token: 0x06006C52 RID: 27730 RVA: 0x001835A4 File Offset: 0x001817A4
			public override void Add(Control child)
			{
				if (child is TableRow)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"Table",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			/// <summary>Adds the specified <see cref="T:System.Web.UI.Control" /> object to the <see cref="T:System.Web.UI.WebControls.Table.RowControlCollection" /> collection. The new control is added to the array at the specified index location.</summary>
			/// <param name="index">The location in the array at which to add the child control. </param>
			/// <param name="child">The <see langword="Control" /> object to add to the <see cref="T:System.Web.UI.WebControls.Table.RowControlCollection" />. </param>
			/// <exception cref="T:System.Web.HttpException">The control does not allow child controls. </exception>
			/// <exception cref="T:System.ArgumentException">The child value is <see langword="null" />. -or- The object is not a <see cref="T:System.Web.UI.WebControls.TableRow" />.</exception>
			// Token: 0x06006C53 RID: 27731 RVA: 0x001835F8 File Offset: 0x001817F8
			public override void AddAt(int index, Control child)
			{
				if (child is TableRow)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"Table",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
