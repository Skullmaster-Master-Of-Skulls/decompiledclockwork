using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Configuration;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style properties for an element of a control that renders as a <see cref="T:System.Web.UI.WebControls.TableRow" /> or <see cref="T:System.Web.UI.WebControls.TableCell" />.</summary>
	// Token: 0x020004EA RID: 1258
	public class TableItemStyle : Style
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> class using default values.</summary>
		// Token: 0x06003EB5 RID: 16053 RVA: 0x000B7235 File Offset: 0x000B5435
		public TableItemStyle()
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> class with the specified state bag.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> that represents the state bag in which to store style information. </param>
		// Token: 0x06003EB6 RID: 16054 RVA: 0x000B723D File Offset: 0x000B543D
		public TableItemStyle(StateBag bag)
			: base(bag)
		{
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x000C9ADF File Offset: 0x000C7CDF
		private bool EnableLegacyRendering
		{
			get
			{
				return RuntimeConfig.GetAppConfig().XhtmlConformance.Mode == XhtmlConformanceMode.Legacy;
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the contents in a cell.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified horizontal alignment is not one of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> enumeration values. </exception>
		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x000C9AF3 File Offset: 0x000C7CF3
		// (set) Token: 0x06003EB9 RID: 16057 RVA: 0x000C9B19 File Offset: 0x000C7D19
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("TableItem_HorizontalAlign")]
		[NotifyParentProperty(true)]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (HorizontalAlign)base.ViewState["HorizontalAlign"];
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				if (value < HorizontalAlign.NotSet || value > HorizontalAlign.Justify)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalAlign"] = value;
				this.SetBit(65536);
			}
		}

		/// <summary>Gets or sets the vertical alignment of the contents in a cell.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.VerticalAlign" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified vertical alignment was not one of the <see cref="T:System.Web.UI.WebControls.VerticalAlign" /> enumeration values. </exception>
		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x000C9B4F File Offset: 0x000C7D4F
		// (set) Token: 0x06003EBB RID: 16059 RVA: 0x000C9B75 File Offset: 0x000C7D75
		[WebCategory("Layout")]
		[DefaultValue(VerticalAlign.NotSet)]
		[WebSysDescription("TableItem_VerticalAlign")]
		[NotifyParentProperty(true)]
		public virtual VerticalAlign VerticalAlign
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (VerticalAlign)base.ViewState["VerticalAlign"];
				}
				return VerticalAlign.NotSet;
			}
			set
			{
				if (value < VerticalAlign.NotSet || value > VerticalAlign.Bottom)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["VerticalAlign"] = value;
				this.SetBit(131072);
			}
		}

		/// <summary>Gets or sets a value indicating whether the contents of a cell wrap in the cell.</summary>
		/// <returns>
		///     <see langword="true" /> if the contents of the cell wrap in the cell; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06003EBC RID: 16060 RVA: 0x000C9BAB File Offset: 0x000C7DAB
		// (set) Token: 0x06003EBD RID: 16061 RVA: 0x000C9BD1 File Offset: 0x000C7DD1
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("TableItemStyle_Wrap")]
		[NotifyParentProperty(true)]
		public virtual bool Wrap
		{
			get
			{
				return !base.IsSet(262144) || (bool)base.ViewState["Wrap"];
			}
			set
			{
				base.ViewState["Wrap"] = value;
				this.SetBit(262144);
			}
		}

		/// <summary>Adds information about horizontal alignment, vertical alignment, and wrap to the list of attributes to render.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		/// <param name="owner">The control that the style refers to. </param>
		// Token: 0x06003EBE RID: 16062 RVA: 0x000C9BF4 File Offset: 0x000C7DF4
		public override void AddAttributesToRender(HtmlTextWriter writer, WebControl owner)
		{
			base.AddAttributesToRender(writer, owner);
			if (!this.Wrap)
			{
				if (this.IsControlEnableLegacyRendering(owner))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "nowrap");
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				}
			}
			HorizontalAlign horizontalAlign = this.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Align, converter.ConvertToString(horizontalAlign).ToLower(CultureInfo.InvariantCulture));
			}
			VerticalAlign verticalAlign = this.VerticalAlign;
			if (verticalAlign != VerticalAlign.NotSet)
			{
				TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(VerticalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, converter2.ConvertToString(verticalAlign).ToLower(CultureInfo.InvariantCulture));
			}
		}

		/// <summary>Duplicates the non-empty style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> into the instance of the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> class that this method is called from.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style to copy. </param>
		// Token: 0x06003EBF RID: 16063 RVA: 0x000C9CA8 File Offset: 0x000C7EA8
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is TableItemStyle)
				{
					TableItemStyle tableItemStyle = (TableItemStyle)s;
					if (s.RegisteredCssClass.Length != 0)
					{
						if (tableItemStyle.IsSet(262144))
						{
							base.ViewState.Remove("Wrap");
							base.ClearBit(262144);
						}
					}
					else if (tableItemStyle.IsSet(262144))
					{
						this.Wrap = tableItemStyle.Wrap;
					}
					if (tableItemStyle.IsSet(65536))
					{
						this.HorizontalAlign = tableItemStyle.HorizontalAlign;
					}
					if (tableItemStyle.IsSet(131072))
					{
						this.VerticalAlign = tableItemStyle.VerticalAlign;
					}
				}
			}
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x000C9D61 File Offset: 0x000C7F61
		private bool IsControlEnableLegacyRendering(Control control)
		{
			if (control != null)
			{
				return control.EnableLegacyRendering;
			}
			return this.EnableLegacyRendering;
		}

		/// <summary>Combines the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> into the instance of the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> class that this method is called from.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style to combine. </param>
		// Token: 0x06003EC1 RID: 16065 RVA: 0x000C9D74 File Offset: 0x000C7F74
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is TableItemStyle)
				{
					TableItemStyle tableItemStyle = (TableItemStyle)s;
					if (s.RegisteredCssClass.Length == 0 && tableItemStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.Wrap = tableItemStyle.Wrap;
					}
					if (tableItemStyle.IsSet(65536) && !base.IsSet(65536))
					{
						this.HorizontalAlign = tableItemStyle.HorizontalAlign;
					}
					if (tableItemStyle.IsSet(131072) && !base.IsSet(131072))
					{
						this.VerticalAlign = tableItemStyle.VerticalAlign;
					}
				}
			}
		}

		/// <summary>Removes any defined style elements from the style.</summary>
		// Token: 0x06003EC2 RID: 16066 RVA: 0x000C9E3C File Offset: 0x000C803C
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("HorizontalAlign");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("VerticalAlign");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("Wrap");
			}
			base.Reset();
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x000C9EA6 File Offset: 0x000C80A6
		private void ResetWrap()
		{
			base.ViewState.Remove("Wrap");
			base.ClearBit(262144);
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x000C9EC3 File Offset: 0x000C80C3
		private bool ShouldSerializeWrap()
		{
			return base.IsSet(262144);
		}

		// Token: 0x04002414 RID: 9236
		internal const int PROP_HORZALIGN = 65536;

		// Token: 0x04002415 RID: 9237
		internal const int PROP_VERTALIGN = 131072;

		// Token: 0x04002416 RID: 9238
		internal const int PROP_WRAP = 262144;
	}
}
