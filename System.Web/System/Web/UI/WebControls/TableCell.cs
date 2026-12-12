using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a cell in a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
	// Token: 0x020004E4 RID: 1252
	[Bindable(false)]
	[ControlBuilder(typeof(TableCellControlBuilder))]
	[DefaultProperty("Text")]
	[ParseChildren(false)]
	[ToolboxItem(false)]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class TableCell : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TableCell" /> class.</summary>
		// Token: 0x06003E7F RID: 15999 RVA: 0x000C93C1 File Offset: 0x000C75C1
		public TableCell()
			: this(HtmlTextWriterTag.Td)
		{
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x000C93CB File Offset: 0x000C75CB
		internal TableCell(HtmlTextWriterTag tagKey)
			: base(tagKey)
		{
			base.PreventAutoID();
		}

		/// <summary>Gets or sets a space-separated list of table header cells associated with the <see cref="T:System.Web.UI.WebControls.TableCell" /> control.</summary>
		/// <returns>An array of strings containing the identifiers of the associated table header cells.</returns>
		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06003E81 RID: 16001 RVA: 0x000C93DC File Offset: 0x000C75DC
		// (set) Token: 0x06003E82 RID: 16002 RVA: 0x000C9414 File Offset: 0x000C7614
		[DefaultValue(null)]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Accessibility")]
		[WebSysDescription("TableCell_AssociatedHeaderCellID")]
		public virtual string[] AssociatedHeaderCellID
		{
			get
			{
				object obj = this.ViewState["AssociatedHeaderCellID"];
				if (obj == null)
				{
					return new string[0];
				}
				return (string[])((string[])obj).Clone();
			}
			set
			{
				if (value != null)
				{
					this.ViewState["AssociatedHeaderCellID"] = (string[])value.Clone();
					return;
				}
				this.ViewState["AssociatedHeaderCellID"] = null;
			}
		}

		/// <summary>Gets or sets the number of columns in the <see cref="T:System.Web.UI.WebControls.Table" /> control that the cell spans.</summary>
		/// <returns>The number of columns in the rendered table that the cell spans. The default value is <see langword="0" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see langword="0" />.</exception>
		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x000C9448 File Offset: 0x000C7648
		// (set) Token: 0x06003E84 RID: 16004 RVA: 0x000C9471 File Offset: 0x000C7671
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("TableCell_ColumnSpan")]
		public virtual int ColumnSpan
		{
			get
			{
				object obj = this.ViewState["ColumnSpan"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ColumnSpan"] = value;
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the contents in the cell.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06003E85 RID: 16005 RVA: 0x000C9498 File Offset: 0x000C7698
		// (set) Token: 0x06003E86 RID: 16006 RVA: 0x000C94B4 File Offset: 0x000C76B4
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("TableItem_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableItemStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06003E87 RID: 16007 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets the number of rows in the <see cref="T:System.Web.UI.WebControls.Table" /> control that the cell spans.</summary>
		/// <returns>The number of rows in the rendered table that the cell spans. The default value is <see langword="0" />, which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see langword="0" />.</exception>
		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06003E88 RID: 16008 RVA: 0x000C94C8 File Offset: 0x000C76C8
		// (set) Token: 0x06003E89 RID: 16009 RVA: 0x000C94F1 File Offset: 0x000C76F1
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("TableCell_RowSpan")]
		public virtual int RowSpan
		{
			get
			{
				object obj = this.ViewState["RowSpan"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RowSpan"] = value;
			}
		}

		/// <summary>Gets or sets the text contents of the cell.</summary>
		/// <returns>The text contents of the cell. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06003E8A RID: 16010 RVA: 0x000C9518 File Offset: 0x000C7718
		// (set) Token: 0x06003E8B RID: 16011 RVA: 0x000A9B35 File Offset: 0x000A7D35
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[WebSysDescription("TableCell_Text")]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (this.HasControls())
				{
					this.Controls.Clear();
				}
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Gets or sets the vertical alignment of the contents in the cell.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.VerticalAlign" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06003E8C RID: 16012 RVA: 0x000C9545 File Offset: 0x000C7745
		// (set) Token: 0x06003E8D RID: 16013 RVA: 0x000C9561 File Offset: 0x000C7761
		[WebCategory("Layout")]
		[DefaultValue(VerticalAlign.NotSet)]
		[WebSysDescription("TableItem_VerticalAlign")]
		public virtual VerticalAlign VerticalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return VerticalAlign.NotSet;
				}
				return ((TableItemStyle)base.ControlStyle).VerticalAlign;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).VerticalAlign = value;
			}
		}

		/// <summary>Gets or sets a value that indicating whether the contents of the cell wrap.</summary>
		/// <returns>
		///     <see langword="true" /> if the contents of the cell wrap in the cell; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06003E8E RID: 16014 RVA: 0x000C9574 File Offset: 0x000C7774
		// (set) Token: 0x06003E8F RID: 16015 RVA: 0x000C9590 File Offset: 0x000C7790
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("TableCell_Wrap")]
		public virtual bool Wrap
		{
			get
			{
				return !base.ControlStyleCreated || ((TableItemStyle)base.ControlStyle).Wrap;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).Wrap = value;
			}
		}

		/// <summary>Adds properties specific to the <see cref="T:System.Web.UI.WebControls.TableCell" /> control to the list of attributes to render.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		/// <exception cref="T:System.Web.HttpException">A cell listed as an associated header cell was not found.</exception>
		// Token: 0x06003E90 RID: 16016 RVA: 0x000C95A4 File Offset: 0x000C77A4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			int num = this.ColumnSpan;
			if (num > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num.ToString(NumberFormatInfo.InvariantInfo));
			}
			num = this.RowSpan;
			if (num > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Rowspan, num.ToString(NumberFormatInfo.InvariantInfo));
			}
			string[] associatedHeaderCellID = this.AssociatedHeaderCellID;
			if (associatedHeaderCellID.Length != 0)
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				Control namingContainer = this.NamingContainer;
				foreach (string text in associatedHeaderCellID)
				{
					TableHeaderCell tableHeaderCell = namingContainer.FindControl(text) as TableHeaderCell;
					if (tableHeaderCell == null)
					{
						throw new HttpException(SR.GetString("TableCell_AssociatedHeaderCellNotFound", new object[] { text }));
					}
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append(tableHeaderCell.ClientID);
				}
				string text2 = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Headers, text2);
				}
			}
		}

		/// <summary>Adds a parsed child control to the <see cref="T:System.Web.UI.WebControls.TableCell" /> control.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element</param>
		// Token: 0x06003E91 RID: 16017 RVA: 0x000C969C File Offset: 0x000C789C
		protected override void AddParsedSubObject(object obj)
		{
			if (this.HasControls())
			{
				base.AddParsedSubObject(obj);
				return;
			}
			if (obj is LiteralControl)
			{
				if (this._textSetByAddParsedSubObject)
				{
					this.Text += ((LiteralControl)obj).Text;
				}
				else
				{
					this.Text = ((LiteralControl)obj).Text;
				}
				this._textSetByAddParsedSubObject = true;
				return;
			}
			string text = this.Text;
			if (text.Length != 0)
			{
				this.Text = string.Empty;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> for the <see cref="T:System.Web.UI.WebControls.TableCell" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> for the <see cref="T:System.Web.UI.WebControls.TableCell" /> control. </returns>
		// Token: 0x06003E92 RID: 16018 RVA: 0x000C972D File Offset: 0x000C792D
		protected override Style CreateControlStyle()
		{
			return new TableItemStyle(this.ViewState);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.WebControls.TableCell" /> contents to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		// Token: 0x06003E93 RID: 16019 RVA: 0x000C973A File Offset: 0x000C793A
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x0400240E RID: 9230
		private bool _textSetByAddParsedSubObject;
	}
}
