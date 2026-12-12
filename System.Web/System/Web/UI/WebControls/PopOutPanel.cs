using System;
using System.Drawing;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004A2 RID: 1186
	internal sealed class PopOutPanel : Panel
	{
		// Token: 0x06003B76 RID: 15222 RVA: 0x000C106B File Offset: 0x000BF26B
		public PopOutPanel(Menu owner, Style style)
		{
			this._owner = owner;
			this._style = style;
			this._emptyPopOutPanelStyle = new PopOutPanel.PopOutPanelStyle(null);
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06003B77 RID: 15223 RVA: 0x00007722 File Offset: 0x00005922
		public override ScrollBars ScrollBars
		{
			get
			{
				return ScrollBars.None;
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06003B78 RID: 15224 RVA: 0x000C108D File Offset: 0x000BF28D
		// (set) Token: 0x06003B79 RID: 15225 RVA: 0x000C1095 File Offset: 0x000BF295
		internal string ScrollerClass
		{
			get
			{
				return this._scrollerClass;
			}
			set
			{
				this._scrollerClass = value;
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06003B7A RID: 15226 RVA: 0x000C109E File Offset: 0x000BF29E
		// (set) Token: 0x06003B7B RID: 15227 RVA: 0x000C10A6 File Offset: 0x000BF2A6
		internal Style ScrollerStyle
		{
			get
			{
				return this._scrollerStyle;
			}
			set
			{
				this._scrollerStyle = value;
			}
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x000C10B0 File Offset: 0x000BF2B0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string cssClass = this.CssClass;
			Style style = this._style;
			this.CssClass = string.Empty;
			this._style = null;
			base.ControlStyle.Reset();
			base.AddAttributesToRender(writer);
			this.CssClass = cssClass;
			this._style = style;
			this.RenderStyleAttributes(writer);
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x000C1104 File Offset: 0x000BF304
		internal PopOutPanel.PopOutPanelStyle GetEmptyPopOutPanelStyle()
		{
			return this._emptyPopOutPanelStyle;
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x000C110C File Offset: 0x000BF30C
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			if (!this._owner.DesignMode)
			{
				this.RenderScrollerAttributes(writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "Up");
				writer.AddAttribute("onmouseover", "PopOut_Up(this)");
				writer.AddAttribute("onmouseout", "PopOut_Stop(this)");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				string scrollUpImageUrl = this._owner.ScrollUpImageUrl;
				if (scrollUpImageUrl.Length != 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, this._owner.ResolveClientUrl(scrollUpImageUrl));
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, this._owner.GetImageUrl(0));
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, this._owner.ScrollUpText);
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
				this.RenderScrollerAttributes(writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "Dn");
				writer.AddAttribute("onmouseover", "PopOut_Down(this)");
				writer.AddAttribute("onmouseout", "PopOut_Stop(this)");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				string scrollDownImageUrl = this._owner.ScrollDownImageUrl;
				if (scrollDownImageUrl.Length != 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, this._owner.ResolveClientUrl(scrollDownImageUrl));
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, this._owner.GetImageUrl(1));
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, this._owner.ScrollDownText);
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			base.RenderEndTag(writer);
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x000C1288 File Offset: 0x000BF488
		private void RenderScrollerAttributes(HtmlTextWriter writer)
		{
			if (this.Page != null && this.Page.SupportsStyleSheets)
			{
				if (!string.IsNullOrEmpty(this.ScrollerClass))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, this.ScrollerClass + " " + this.GetEmptyPopOutPanelStyle().RegisteredCssClass);
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, this.GetEmptyPopOutPanelStyle().RegisteredCssClass);
				}
			}
			else
			{
				if (this.ScrollerStyle != null && !this.ScrollerStyle.IsEmpty)
				{
					this.ScrollerStyle.AddAttributesToRender(writer);
				}
				if (this.ScrollerStyle.BackColor.IsEmpty)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, "white");
				}
				writer.AddStyleAttribute(HtmlTextWriterStyle.Visibility, "hidden");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Position, "absolute");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Left, "0px");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Top, "0px");
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x000C1388 File Offset: 0x000BF588
		private void RenderStyleAttributes(HtmlTextWriter writer)
		{
			if (this._style == null)
			{
				if (!string.IsNullOrEmpty(this.CssClass))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, this.CssClass);
					return;
				}
				if (this.BackColor.IsEmpty)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, "white");
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(this.BackColor));
				}
				if (!this._owner.DesignMode)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Visibility, "hidden");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Position, "absolute");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Left, "0px");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Top, "0px");
					return;
				}
			}
			else
			{
				if (this.Page != null && this.Page.SupportsStyleSheets)
				{
					string registeredCssClass = this._style.RegisteredCssClass;
					if (registeredCssClass.Trim().Length > 0)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, (!string.IsNullOrEmpty(this.CssClass)) ? (registeredCssClass + " " + this.CssClass) : registeredCssClass);
						return;
					}
				}
				if (!string.IsNullOrEmpty(this.CssClass))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, this.CssClass);
					return;
				}
				this._style.AddAttributesToRender(writer);
			}
		}

		// Token: 0x06003B81 RID: 15233 RVA: 0x000C14BF File Offset: 0x000BF6BF
		internal void SetInternalStyle(Style style)
		{
			this._style = style;
		}

		// Token: 0x0400233F RID: 9023
		private Menu _owner;

		// Token: 0x04002340 RID: 9024
		private string _scrollerClass;

		// Token: 0x04002341 RID: 9025
		private Style _scrollerStyle;

		// Token: 0x04002342 RID: 9026
		private Style _style;

		// Token: 0x04002343 RID: 9027
		private PopOutPanel.PopOutPanelStyle _emptyPopOutPanelStyle;

		// Token: 0x020009C4 RID: 2500
		internal sealed class PopOutPanelStyle : SubMenuStyle
		{
			// Token: 0x06006C4F RID: 27727 RVA: 0x00183505 File Offset: 0x00181705
			public PopOutPanelStyle(PopOutPanel owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006C50 RID: 27728 RVA: 0x00183514 File Offset: 0x00181714
			protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
			{
				if (base.BackColor.IsEmpty && (this._owner == null || this._owner.BackColor.IsEmpty))
				{
					attributes.Add(HtmlTextWriterStyle.BackgroundColor, "white");
				}
				attributes.Add(HtmlTextWriterStyle.Visibility, "hidden");
				attributes.Add(HtmlTextWriterStyle.Display, "none");
				attributes.Add(HtmlTextWriterStyle.Position, "absolute");
				attributes.Add(HtmlTextWriterStyle.Left, "0px");
				attributes.Add(HtmlTextWriterStyle.Top, "0px");
				base.FillStyleAttributes(attributes, urlResolver);
			}

			// Token: 0x040039A8 RID: 14760
			private PopOutPanel _owner;
		}
	}
}
