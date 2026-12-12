using System;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000438 RID: 1080
	internal sealed class HyperLinkStyle : Style
	{
		// Token: 0x06003464 RID: 13412 RVA: 0x000AA869 File Offset: 0x000A8A69
		public HyperLinkStyle(Style owner)
		{
			this._owner = owner;
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06003465 RID: 13413 RVA: 0x000AA878 File Offset: 0x000A8A78
		// (set) Token: 0x06003466 RID: 13414 RVA: 0x000AA880 File Offset: 0x000A8A80
		public bool DoNotRenderDefaults
		{
			get
			{
				return this._doNotRenderDefaults;
			}
			set
			{
				this._doNotRenderDefaults = value;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06003467 RID: 13415 RVA: 0x000AA88C File Offset: 0x000A8A8C
		public sealed override bool IsEmpty
		{
			get
			{
				return base.RegisteredCssClass.Length == 0 && (!this._owner.IsSet(2) && !this._owner.IsSet(4) && !this._owner.IsSet(512) && !this._owner.IsSet(1024) && !this._owner.IsSet(2048) && !this._owner.IsSet(4096) && !this._owner.IsSet(8192) && !this._owner.IsSet(16384)) && !this._owner.IsSet(32768);
			}
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000AA950 File Offset: 0x000A8B50
		public sealed override void AddAttributesToRender(HtmlTextWriter writer, WebControl owner)
		{
			string text = string.Empty;
			bool flag = true;
			if (this._owner.IsSet(2))
			{
				text = this._owner.CssClass;
			}
			if (base.RegisteredCssClass.Length != 0)
			{
				flag = false;
				if (text.Length != 0)
				{
					text = text + " " + base.RegisteredCssClass;
				}
				else
				{
					text = base.RegisteredCssClass;
				}
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
			}
			if (flag)
			{
				CssStyleCollection styleAttributes = base.GetStyleAttributes(owner);
				styleAttributes.Render(writer);
			}
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000AA9D8 File Offset: 0x000A8BD8
		protected sealed override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			StateBag viewState = base.ViewState;
			if (this._owner.IsSet(4))
			{
				Color foreColor = this._owner.ForeColor;
				if (!foreColor.IsEmpty)
				{
					attributes.Add(HtmlTextWriterStyle.Color, ColorTranslator.ToHtml(foreColor));
				}
			}
			FontInfo font = this._owner.Font;
			string[] names = font.Names;
			if (names.Length != 0)
			{
				attributes.Add(HtmlTextWriterStyle.FontFamily, string.Join(",", names));
			}
			FontUnit size = font.Size;
			if (!size.IsEmpty)
			{
				attributes.Add(HtmlTextWriterStyle.FontSize, size.ToString(CultureInfo.InvariantCulture));
			}
			if (this._owner.IsSet(2048))
			{
				if (font.Bold)
				{
					attributes.Add(HtmlTextWriterStyle.FontWeight, "bold");
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.FontWeight, "normal");
				}
			}
			if (this._owner.IsSet(4096))
			{
				if (font.Italic)
				{
					attributes.Add(HtmlTextWriterStyle.FontStyle, "italic");
				}
				else
				{
					attributes.Add(HtmlTextWriterStyle.FontStyle, "normal");
				}
			}
			string text = string.Empty;
			if (font.Underline)
			{
				text = "underline";
			}
			if (font.Overline)
			{
				text += " overline";
			}
			if (font.Strikeout)
			{
				text += " line-through";
			}
			if (text.Length > 0)
			{
				attributes.Add(HtmlTextWriterStyle.TextDecoration, text);
			}
			else if (!this.DoNotRenderDefaults)
			{
				attributes.Add(HtmlTextWriterStyle.TextDecoration, "none");
			}
			if (this._owner.IsSet(2))
			{
				attributes.Add(HtmlTextWriterStyle.BorderStyle, "none");
			}
		}

		// Token: 0x04002198 RID: 8600
		private bool _doNotRenderDefaults;

		// Token: 0x04002199 RID: 8601
		private Style _owner;
	}
}
