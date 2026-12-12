using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Writes markup characters and text to an ASP.NET server control output stream. This class provides formatting capabilities that ASP.NET server controls use when rendering markup to clients.</summary>
	// Token: 0x02000292 RID: 658
	public class HtmlTextWriter : TextWriter
	{
		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001EFC RID: 7932 RVA: 0x000097B7 File Offset: 0x000079B7
		internal virtual bool RenderDivAroundHiddenInputs
		{
			get
			{
				return true;
			}
		}

		/// <summary>Writes the opening tag of a markup element that contains attributes that implement the layout and character formatting of the specified style. </summary>
		/// <param name="style">A <see cref="T:System.Web.UI.WebControls.Style" /> that specifies the layout and formatting to begin applying to the block of markup.</param>
		/// <param name="tag">An <see cref="T:System.Web.UI.HtmlTextWriterTag" /> that specifies the opening tag of the markup element that will contain the style object specified in <paramref name="style" />. </param>
		// Token: 0x06001EFD RID: 7933 RVA: 0x0006370C File Offset: 0x0006190C
		public virtual void EnterStyle(Style style, HtmlTextWriterTag tag)
		{
			if (!style.IsEmpty || tag != HtmlTextWriterTag.Span)
			{
				style.AddAttributesToRender(this);
				this.RenderBeginTag(tag);
			}
		}

		/// <summary>Writes the closing tag of the specified markup element to end the specified layout and character formatting. </summary>
		/// <param name="style">A <see cref="T:System.Web.UI.WebControls.Style" /> that specifies the layout and formatting to stop applying to the output text.</param>
		/// <param name="tag">An <see cref="T:System.Web.UI.HtmlTextWriterTag" /> that specifies the closing tag of the markup element that contained the attributes that applied the specified style. This must match the key passed in the corresponding <see cref="Overload:System.Web.UI.HtmlTextWriter.EnterStyle" /> call. </param>
		// Token: 0x06001EFE RID: 7934 RVA: 0x00063729 File Offset: 0x00061929
		public virtual void ExitStyle(Style style, HtmlTextWriterTag tag)
		{
			if (!style.IsEmpty || tag != HtmlTextWriterTag.Span)
			{
				this.RenderEndTag();
			}
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x0006373E File Offset: 0x0006193E
		internal virtual void OpenDiv()
		{
			this.OpenDiv(this._currentLayout, this._currentLayout != null && this._currentLayout.Align > HorizontalAlign.NotSet, this._currentLayout != null && !this._currentLayout.Wrap);
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00063780 File Offset: 0x00061980
		private void OpenDiv(HtmlTextWriter.Layout layout, bool writeHorizontalAlign, bool writeWrapping)
		{
			this.WriteBeginTag("div");
			if (writeHorizontalAlign)
			{
				HorizontalAlign align = layout.Align;
				string text;
				if (align != HorizontalAlign.Center)
				{
					if (align == HorizontalAlign.Right)
					{
						text = "text-align:right";
					}
					else
					{
						text = "text-align:left";
					}
				}
				else
				{
					text = "text-align:center";
				}
				this.WriteAttribute("style", text);
			}
			if (writeWrapping)
			{
				this.WriteAttribute("mode", layout.Wrap ? "wrap" : "nowrap");
			}
			this.Write('>');
			this._currentWrittenLayout = layout;
		}

		/// <summary>Checks an attribute to ensure that it can be rendered in the opening tag of a <see langword="&lt;form&gt;" /> markup element. </summary>
		/// <param name="attribute">A string that contains the name of the attribute to check. </param>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x06001F01 RID: 7937 RVA: 0x000097B7 File Offset: 0x000079B7
		public virtual bool IsValidFormAttribute(string attribute)
		{
			return true;
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x00063800 File Offset: 0x00061A00
		static HtmlTextWriter()
		{
			HtmlTextWriter.RegisterTag(string.Empty, HtmlTextWriterTag.Unknown, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("a", HtmlTextWriterTag.A, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("acronym", HtmlTextWriterTag.Acronym, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("address", HtmlTextWriterTag.Address, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("area", HtmlTextWriterTag.Area, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("b", HtmlTextWriterTag.B, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("base", HtmlTextWriterTag.Base, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("basefont", HtmlTextWriterTag.Basefont, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("bdo", HtmlTextWriterTag.Bdo, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("bgsound", HtmlTextWriterTag.Bgsound, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("big", HtmlTextWriterTag.Big, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("blockquote", HtmlTextWriterTag.Blockquote, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("body", HtmlTextWriterTag.Body, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("br", HtmlTextWriterTag.Br, BinaryCompatibility.Current.TargetsAtLeastFramework46 ? HtmlTextWriter.TagType.NonClosing : HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("button", HtmlTextWriterTag.Button, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("caption", HtmlTextWriterTag.Caption, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("center", HtmlTextWriterTag.Center, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("cite", HtmlTextWriterTag.Cite, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("code", HtmlTextWriterTag.Code, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("col", HtmlTextWriterTag.Col, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("colgroup", HtmlTextWriterTag.Colgroup, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("del", HtmlTextWriterTag.Del, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("dd", HtmlTextWriterTag.Dd, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("dfn", HtmlTextWriterTag.Dfn, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("dir", HtmlTextWriterTag.Dir, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("div", HtmlTextWriterTag.Div, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("dl", HtmlTextWriterTag.Dl, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("dt", HtmlTextWriterTag.Dt, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("em", HtmlTextWriterTag.Em, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("embed", HtmlTextWriterTag.Embed, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("fieldset", HtmlTextWriterTag.Fieldset, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("font", HtmlTextWriterTag.Font, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("form", HtmlTextWriterTag.Form, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("frame", HtmlTextWriterTag.Frame, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("frameset", HtmlTextWriterTag.Frameset, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("h1", HtmlTextWriterTag.H1, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("h2", HtmlTextWriterTag.H2, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("h3", HtmlTextWriterTag.H3, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("h4", HtmlTextWriterTag.H4, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("h5", HtmlTextWriterTag.H5, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("h6", HtmlTextWriterTag.H6, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("head", HtmlTextWriterTag.Head, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("hr", HtmlTextWriterTag.Hr, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("html", HtmlTextWriterTag.Html, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("i", HtmlTextWriterTag.I, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("iframe", HtmlTextWriterTag.Iframe, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("img", HtmlTextWriterTag.Img, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("input", HtmlTextWriterTag.Input, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("ins", HtmlTextWriterTag.Ins, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("isindex", HtmlTextWriterTag.Isindex, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("kbd", HtmlTextWriterTag.Kbd, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("label", HtmlTextWriterTag.Label, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("legend", HtmlTextWriterTag.Legend, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("li", HtmlTextWriterTag.Li, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("link", HtmlTextWriterTag.Link, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("map", HtmlTextWriterTag.Map, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("marquee", HtmlTextWriterTag.Marquee, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("menu", HtmlTextWriterTag.Menu, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("meta", HtmlTextWriterTag.Meta, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("nobr", HtmlTextWriterTag.Nobr, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("noframes", HtmlTextWriterTag.Noframes, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("noscript", HtmlTextWriterTag.Noscript, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("object", HtmlTextWriterTag.Object, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("ol", HtmlTextWriterTag.Ol, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("option", HtmlTextWriterTag.Option, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("p", HtmlTextWriterTag.P, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("param", HtmlTextWriterTag.Param, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("pre", HtmlTextWriterTag.Pre, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("ruby", HtmlTextWriterTag.Ruby, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("rt", HtmlTextWriterTag.Rt, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("q", HtmlTextWriterTag.Q, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("s", HtmlTextWriterTag.S, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("samp", HtmlTextWriterTag.Samp, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("script", HtmlTextWriterTag.Script, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("select", HtmlTextWriterTag.Select, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("small", HtmlTextWriterTag.Small, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("span", HtmlTextWriterTag.Span, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("strike", HtmlTextWriterTag.Strike, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("strong", HtmlTextWriterTag.Strong, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("style", HtmlTextWriterTag.Style, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("sub", HtmlTextWriterTag.Sub, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("sup", HtmlTextWriterTag.Sup, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("table", HtmlTextWriterTag.Table, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("tbody", HtmlTextWriterTag.Tbody, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("td", HtmlTextWriterTag.Td, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("textarea", HtmlTextWriterTag.Textarea, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("tfoot", HtmlTextWriterTag.Tfoot, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("th", HtmlTextWriterTag.Th, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("thead", HtmlTextWriterTag.Thead, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("title", HtmlTextWriterTag.Title, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("tr", HtmlTextWriterTag.Tr, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("tt", HtmlTextWriterTag.Tt, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("u", HtmlTextWriterTag.U, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("ul", HtmlTextWriterTag.Ul, HtmlTextWriter.TagType.Other);
			HtmlTextWriter.RegisterTag("var", HtmlTextWriterTag.Var, HtmlTextWriter.TagType.Inline);
			HtmlTextWriter.RegisterTag("wbr", HtmlTextWriterTag.Wbr, HtmlTextWriter.TagType.NonClosing);
			HtmlTextWriter.RegisterTag("xml", HtmlTextWriterTag.Xml, HtmlTextWriter.TagType.Other);
			HtmlTextWriter._attrKeyLookupTable = new Hashtable(54);
			HtmlTextWriter._attrNameLookupArray = new HtmlTextWriter.AttributeInformation[54];
			HtmlTextWriter.RegisterAttribute("abbr", HtmlTextWriterAttribute.Abbr, true);
			HtmlTextWriter.RegisterAttribute("accesskey", HtmlTextWriterAttribute.Accesskey, true);
			HtmlTextWriter.RegisterAttribute("align", HtmlTextWriterAttribute.Align, false);
			HtmlTextWriter.RegisterAttribute("alt", HtmlTextWriterAttribute.Alt, true);
			HtmlTextWriter.RegisterAttribute("autocomplete", HtmlTextWriterAttribute.AutoComplete, false);
			HtmlTextWriter.RegisterAttribute("axis", HtmlTextWriterAttribute.Axis, true);
			HtmlTextWriter.RegisterAttribute("background", HtmlTextWriterAttribute.Background, true, true);
			HtmlTextWriter.RegisterAttribute("bgcolor", HtmlTextWriterAttribute.Bgcolor, false);
			HtmlTextWriter.RegisterAttribute("border", HtmlTextWriterAttribute.Border, false);
			HtmlTextWriter.RegisterAttribute("bordercolor", HtmlTextWriterAttribute.Bordercolor, false);
			HtmlTextWriter.RegisterAttribute("cellpadding", HtmlTextWriterAttribute.Cellpadding, false);
			HtmlTextWriter.RegisterAttribute("cellspacing", HtmlTextWriterAttribute.Cellspacing, false);
			HtmlTextWriter.RegisterAttribute("checked", HtmlTextWriterAttribute.Checked, false);
			HtmlTextWriter.RegisterAttribute("class", HtmlTextWriterAttribute.Class, true);
			HtmlTextWriter.RegisterAttribute("cols", HtmlTextWriterAttribute.Cols, false);
			HtmlTextWriter.RegisterAttribute("colspan", HtmlTextWriterAttribute.Colspan, false);
			HtmlTextWriter.RegisterAttribute("content", HtmlTextWriterAttribute.Content, true);
			HtmlTextWriter.RegisterAttribute("coords", HtmlTextWriterAttribute.Coords, false);
			HtmlTextWriter.RegisterAttribute("dir", HtmlTextWriterAttribute.Dir, false);
			HtmlTextWriter.RegisterAttribute("disabled", HtmlTextWriterAttribute.Disabled, false);
			HtmlTextWriter.RegisterAttribute("for", HtmlTextWriterAttribute.For, false);
			HtmlTextWriter.RegisterAttribute("headers", HtmlTextWriterAttribute.Headers, true);
			HtmlTextWriter.RegisterAttribute("height", HtmlTextWriterAttribute.Height, false);
			HtmlTextWriter.RegisterAttribute("href", HtmlTextWriterAttribute.Href, true, true);
			HtmlTextWriter.RegisterAttribute("id", HtmlTextWriterAttribute.Id, false);
			HtmlTextWriter.RegisterAttribute("longdesc", HtmlTextWriterAttribute.Longdesc, true, true);
			HtmlTextWriter.RegisterAttribute("maxlength", HtmlTextWriterAttribute.Maxlength, false);
			HtmlTextWriter.RegisterAttribute("multiple", HtmlTextWriterAttribute.Multiple, false);
			HtmlTextWriter.RegisterAttribute("name", HtmlTextWriterAttribute.Name, false);
			HtmlTextWriter.RegisterAttribute("nowrap", HtmlTextWriterAttribute.Nowrap, false);
			HtmlTextWriter.RegisterAttribute("onclick", HtmlTextWriterAttribute.Onclick, true);
			HtmlTextWriter.RegisterAttribute("onchange", HtmlTextWriterAttribute.Onchange, true);
			HtmlTextWriter.RegisterAttribute("readonly", HtmlTextWriterAttribute.ReadOnly, false);
			HtmlTextWriter.RegisterAttribute("rel", HtmlTextWriterAttribute.Rel, false);
			HtmlTextWriter.RegisterAttribute("rows", HtmlTextWriterAttribute.Rows, false);
			HtmlTextWriter.RegisterAttribute("rowspan", HtmlTextWriterAttribute.Rowspan, false);
			HtmlTextWriter.RegisterAttribute("rules", HtmlTextWriterAttribute.Rules, false);
			HtmlTextWriter.RegisterAttribute("scope", HtmlTextWriterAttribute.Scope, false);
			HtmlTextWriter.RegisterAttribute("selected", HtmlTextWriterAttribute.Selected, false);
			HtmlTextWriter.RegisterAttribute("shape", HtmlTextWriterAttribute.Shape, false);
			HtmlTextWriter.RegisterAttribute("size", HtmlTextWriterAttribute.Size, false);
			HtmlTextWriter.RegisterAttribute("src", HtmlTextWriterAttribute.Src, true, true);
			HtmlTextWriter.RegisterAttribute("style", HtmlTextWriterAttribute.Style, false);
			HtmlTextWriter.RegisterAttribute("tabindex", HtmlTextWriterAttribute.Tabindex, false);
			HtmlTextWriter.RegisterAttribute("target", HtmlTextWriterAttribute.Target, false);
			HtmlTextWriter.RegisterAttribute("title", HtmlTextWriterAttribute.Title, true);
			HtmlTextWriter.RegisterAttribute("type", HtmlTextWriterAttribute.Type, false);
			HtmlTextWriter.RegisterAttribute("usemap", HtmlTextWriterAttribute.Usemap, false);
			HtmlTextWriter.RegisterAttribute("valign", HtmlTextWriterAttribute.Valign, false);
			HtmlTextWriter.RegisterAttribute("value", HtmlTextWriterAttribute.Value, true);
			HtmlTextWriter.RegisterAttribute("vcard_name", HtmlTextWriterAttribute.VCardName, false);
			HtmlTextWriter.RegisterAttribute("width", HtmlTextWriterAttribute.Width, false);
			HtmlTextWriter.RegisterAttribute("wrap", HtmlTextWriterAttribute.Wrap, false);
			HtmlTextWriter.RegisterAttribute("_designerRegion", HtmlTextWriterAttribute.DesignerRegion, false);
		}

		/// <summary>Gets the encoding that the <see cref="T:System.Web.UI.HtmlTextWriter" /> object uses to write content to the page.</summary>
		/// <returns>The <see cref="T:System.Text.Encoding" /> in which the markup is written to the page.</returns>
		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x00063FE9 File Offset: 0x000621E9
		public override Encoding Encoding
		{
			get
			{
				return this.writer.Encoding;
			}
		}

		/// <summary>Gets or sets the line terminator string used by the <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <returns>The line terminator string used by the current <see cref="T:System.Web.UI.HtmlTextWriter" />.</returns>
		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x00063FF6 File Offset: 0x000621F6
		// (set) Token: 0x06001F05 RID: 7941 RVA: 0x00064003 File Offset: 0x00062203
		public override string NewLine
		{
			get
			{
				return this.writer.NewLine;
			}
			set
			{
				this.writer.NewLine = value;
			}
		}

		/// <summary>Gets or sets the number of tab positions to indent the beginning of each line of markup.</summary>
		/// <returns>The number of tab positions to indent each line.</returns>
		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001F06 RID: 7942 RVA: 0x00064011 File Offset: 0x00062211
		// (set) Token: 0x06001F07 RID: 7943 RVA: 0x00064019 File Offset: 0x00062219
		public int Indent
		{
			get
			{
				return this.indentLevel;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.indentLevel = value;
			}
		}

		/// <summary>Gets or sets the text writer that writes the inner content of the markup element.</summary>
		/// <returns>A <see cref="T:System.IO.TextWriter" /> that writes the inner markup content.</returns>
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x00064029 File Offset: 0x00062229
		// (set) Token: 0x06001F09 RID: 7945 RVA: 0x00064031 File Offset: 0x00062231
		public TextWriter InnerWriter
		{
			get
			{
				return this.writer;
			}
			set
			{
				this.writer = value;
				this._httpWriter = value as HttpWriter;
			}
		}

		/// <summary>Notifies an <see cref="T:System.Web.UI.HtmlTextWriter" /> object, or an object of a derived class, that a control is about to be rendered. </summary>
		// Token: 0x06001F0A RID: 7946 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void BeginRender()
		{
		}

		/// <summary>Closes the <see cref="T:System.Web.UI.HtmlTextWriter" /> object and releases any system resources associated with it.</summary>
		// Token: 0x06001F0B RID: 7947 RVA: 0x00064046 File Offset: 0x00062246
		public override void Close()
		{
			this.writer.Close();
		}

		/// <summary>Notifies an <see cref="T:System.Web.UI.HtmlTextWriter" /> object, or an object of a derived class, that a control has finished rendering. You can use this method to close any markup elements opened in the <see cref="M:System.Web.UI.HtmlTextWriter.BeginRender" /> method.</summary>
		// Token: 0x06001F0C RID: 7948 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void EndRender()
		{
		}

		/// <summary>Writes the opening tag of a <see langword="&lt;span&gt;" /> element that contains attributes that implement the layout and character formatting of the specified style. </summary>
		/// <param name="style">A <see cref="T:System.Web.UI.WebControls.Style" /> that specifies the layout and formatting to begin applying to the block of markup. </param>
		// Token: 0x06001F0D RID: 7949 RVA: 0x00064053 File Offset: 0x00062253
		public virtual void EnterStyle(Style style)
		{
			this.EnterStyle(style, HtmlTextWriterTag.Span);
		}

		/// <summary>Writes the closing tag of a <see langword="&lt;span&gt;" /> element to end the specified layout and character formatting. </summary>
		/// <param name="style">A <see cref="T:System.Web.UI.WebControls.Style" /> that specifies the layout and formatting to close. </param>
		// Token: 0x06001F0E RID: 7950 RVA: 0x0006405E File Offset: 0x0006225E
		public virtual void ExitStyle(Style style)
		{
			this.ExitStyle(style, HtmlTextWriterTag.Span);
		}

		/// <summary>Clears all buffers for the current <see cref="T:System.Web.UI.HtmlTextWriter" /> object and causes any buffered data to be written to the output stream.</summary>
		// Token: 0x06001F0F RID: 7951 RVA: 0x00064069 File Offset: 0x00062269
		public override void Flush()
		{
			this.writer.Flush();
		}

		/// <summary>Writes a series of tab strings that represent the indentation level for a line of markup characters.</summary>
		// Token: 0x06001F10 RID: 7952 RVA: 0x00064078 File Offset: 0x00062278
		protected virtual void OutputTabs()
		{
			if (this.tabsPending)
			{
				for (int i = 0; i < this.indentLevel; i++)
				{
					this.writer.Write(this.tabString);
				}
				this.tabsPending = false;
			}
		}

		/// <summary>Writes the specified string to the output stream, along with any pending tab spacing.</summary>
		/// <param name="s">The string to write to the output stream. </param>
		// Token: 0x06001F11 RID: 7953 RVA: 0x000640B6 File Offset: 0x000622B6
		public override void Write(string s)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(s);
		}

		/// <summary>Writes the text representation of a Boolean value to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The <see cref="T:System.Boolean" /> to write to the output stream. </param>
		// Token: 0x06001F12 RID: 7954 RVA: 0x000640D2 File Offset: 0x000622D2
		public override void Write(bool value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of a Unicode character to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The Unicode character to write to the output stream. </param>
		// Token: 0x06001F13 RID: 7955 RVA: 0x000640EE File Offset: 0x000622EE
		public override void Write(char value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of an array of Unicode characters to the output stream, along with any pending tab spacing.</summary>
		/// <param name="buffer">The array of Unicode characters to write to the output stream. </param>
		// Token: 0x06001F14 RID: 7956 RVA: 0x0006410A File Offset: 0x0006230A
		public override void Write(char[] buffer)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(buffer);
		}

		/// <summary>Writes the text representation of a subarray of Unicode characters to the output stream, along with any pending tab spacing.</summary>
		/// <param name="buffer">The array of characters from which to write text to the output stream. </param>
		/// <param name="index">The index location in the array where writing begins. </param>
		/// <param name="count">The number of characters to write to the output stream. </param>
		// Token: 0x06001F15 RID: 7957 RVA: 0x00064126 File Offset: 0x00062326
		public override void Write(char[] buffer, int index, int count)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(buffer, index, count);
		}

		/// <summary>Writes the text representation of a double-precision floating-point number to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The double-precision floating-point number to write to the output stream. </param>
		// Token: 0x06001F16 RID: 7958 RVA: 0x00064144 File Offset: 0x00062344
		public override void Write(double value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of a single-precision floating-point number to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The single-precision floating-point number to write to the output stream. </param>
		// Token: 0x06001F17 RID: 7959 RVA: 0x00064160 File Offset: 0x00062360
		public override void Write(float value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of a 32-byte signed integer to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The 32-byte signed integer to write to the output stream. </param>
		// Token: 0x06001F18 RID: 7960 RVA: 0x0006417C File Offset: 0x0006237C
		public override void Write(int value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of a 64-byte signed integer to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The 64-byte signed integer to write to the output stream. </param>
		// Token: 0x06001F19 RID: 7961 RVA: 0x00064198 File Offset: 0x00062398
		public override void Write(long value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of an object to the output stream, along with any pending tab spacing.</summary>
		/// <param name="value">The object to write to the output stream. </param>
		// Token: 0x06001F1A RID: 7962 RVA: 0x000641B4 File Offset: 0x000623B4
		public override void Write(object value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(value);
		}

		/// <summary>Writes a tab string and a formatted string to the output stream, using the same semantics as the <see cref="M:System.String.Format(System.String,System.Object)" /> method, along with any pending tab spacing.</summary>
		/// <param name="format">A string that contains zero or more format items. </param>
		/// <param name="arg0">An object to format.</param>
		// Token: 0x06001F1B RID: 7963 RVA: 0x000641D0 File Offset: 0x000623D0
		public override void Write(string format, object arg0)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(format, arg0);
		}

		/// <summary>Writes a formatted string that contains the text representation of two objects to the output stream, along with any pending tab spacing. This method uses the same semantics as the <see cref="M:System.String.Format(System.String,System.Object,System.Object)" /> method.</summary>
		/// <param name="format">A string that contains zero or more format items. </param>
		/// <param name="arg0">An object to format. </param>
		/// <param name="arg1">An object to format.</param>
		// Token: 0x06001F1C RID: 7964 RVA: 0x000641ED File Offset: 0x000623ED
		public override void Write(string format, object arg0, object arg1)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(format, arg0, arg1);
		}

		/// <summary>Writes a formatted string that contains the text representation of an object array to the output stream, along with any pending tab spacing. This method uses the same semantics as the <see cref="M:System.String.Format(System.String,System.Object[])" /> method.</summary>
		/// <param name="format">A string that contains zero or more format items. </param>
		/// <param name="arg">An object array to format. </param>
		// Token: 0x06001F1D RID: 7965 RVA: 0x0006420B File Offset: 0x0006240B
		public override void Write(string format, params object[] arg)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write(format, arg);
		}

		/// <summary>Writes a string, followed by a line terminator string, to the output stream. This method ignores any specified tab spacing.</summary>
		/// <param name="s">The string to write to the output stream. </param>
		// Token: 0x06001F1E RID: 7966 RVA: 0x00064228 File Offset: 0x00062428
		public void WriteLineNoTabs(string s)
		{
			this.writer.WriteLine(s);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and a text string, followed by a line terminator string, to the output stream.</summary>
		/// <param name="s">The string to write to the output stream. </param>
		// Token: 0x06001F1F RID: 7967 RVA: 0x0006423D File Offset: 0x0006243D
		public override void WriteLine(string s)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(s);
			this.tabsPending = true;
		}

		/// <summary>Writes a line terminator string to the output stream.</summary>
		// Token: 0x06001F20 RID: 7968 RVA: 0x00064260 File Offset: 0x00062460
		public override void WriteLine()
		{
			this.writer.WriteLine();
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of a Boolean value, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The Boolean to write to the output stream. </param>
		// Token: 0x06001F21 RID: 7969 RVA: 0x00064274 File Offset: 0x00062474
		public override void WriteLine(bool value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and a Unicode character, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The character to write to the output stream. </param>
		// Token: 0x06001F22 RID: 7970 RVA: 0x00064297 File Offset: 0x00062497
		public override void WriteLine(char value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and an array of Unicode characters, followed by a line terminator string, to the output stream.</summary>
		/// <param name="buffer">The character array to write to the output stream. </param>
		// Token: 0x06001F23 RID: 7971 RVA: 0x000642BA File Offset: 0x000624BA
		public override void WriteLine(char[] buffer)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(buffer);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and a subarray of Unicode characters, followed by a line terminator string, to the output stream.</summary>
		/// <param name="buffer">The character array from which to write text to the output stream. </param>
		/// <param name="index">The location in the character array where writing begins. </param>
		/// <param name="count">The number of characters in the array to write to the output stream. </param>
		// Token: 0x06001F24 RID: 7972 RVA: 0x000642DD File Offset: 0x000624DD
		public override void WriteLine(char[] buffer, int index, int count)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(buffer, index, count);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of a double-precision floating-point number, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The double-precision floating-point number to write to the output stream. </param>
		// Token: 0x06001F25 RID: 7973 RVA: 0x00064302 File Offset: 0x00062502
		public override void WriteLine(double value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of a single-precision floating-point number, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The single-precision floating point number to write to the output stream. </param>
		// Token: 0x06001F26 RID: 7974 RVA: 0x00064325 File Offset: 0x00062525
		public override void WriteLine(float value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of a 32-byte signed integer, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The 32-byte signed integer to write to the output stream. </param>
		// Token: 0x06001F27 RID: 7975 RVA: 0x00064348 File Offset: 0x00062548
		public override void WriteLine(int value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of a 64-byte signed integer, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The 64-byte signed integer to write to the output stream. </param>
		// Token: 0x06001F28 RID: 7976 RVA: 0x0006436B File Offset: 0x0006256B
		public override void WriteLine(long value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of an object, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The object to write to the output stream. </param>
		// Token: 0x06001F29 RID: 7977 RVA: 0x0006438E File Offset: 0x0006258E
		public override void WriteLine(object value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and a formatted string containing the text representation of an object, followed by a line terminator string, to the output stream. </summary>
		/// <param name="format">A string containing zero or more format items. </param>
		/// <param name="arg0">An object to format.</param>
		// Token: 0x06001F2A RID: 7978 RVA: 0x000643B1 File Offset: 0x000625B1
		public override void WriteLine(string format, object arg0)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(format, arg0);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and a formatted string that contains the text representation of two objects, followed by a line terminator string, to the output stream.</summary>
		/// <param name="format">A string containing zero or more format items.</param>
		/// <param name="arg0">An object to format.</param>
		/// <param name="arg1">An object to format.</param>
		// Token: 0x06001F2B RID: 7979 RVA: 0x000643D5 File Offset: 0x000625D5
		public override void WriteLine(string format, object arg0, object arg1)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(format, arg0, arg1);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and a formatted string that contains the text representation of an object array, followed by a line terminator string, to the output stream.</summary>
		/// <param name="format">A string containing zero or more format items.</param>
		/// <param name="arg">An object array to format. </param>
		// Token: 0x06001F2C RID: 7980 RVA: 0x000643FA File Offset: 0x000625FA
		public override void WriteLine(string format, params object[] arg)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(format, arg);
			this.tabsPending = true;
		}

		/// <summary>Writes any pending tab spacing and the text representation of a 4-byte unsigned integer, followed by a line terminator string, to the output stream.</summary>
		/// <param name="value">The 4-byte unsigned integer to write to the output stream. </param>
		// Token: 0x06001F2D RID: 7981 RVA: 0x0006441E File Offset: 0x0006261E
		[CLSCompliant(false)]
		public override void WriteLine(uint value)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Registers markup tags, whether literals or dynamically generated, from the source file so that they can be properly rendered to the requesting client.</summary>
		/// <param name="name">A string that contains the HTML tag. </param>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterTag" /> that specifies which element to render. </param>
		// Token: 0x06001F2E RID: 7982 RVA: 0x00064441 File Offset: 0x00062641
		protected static void RegisterTag(string name, HtmlTextWriterTag key)
		{
			HtmlTextWriter.RegisterTag(name, key, HtmlTextWriter.TagType.Other);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0006444C File Offset: 0x0006264C
		private static void RegisterTag(string name, HtmlTextWriterTag key, HtmlTextWriter.TagType type)
		{
			string text = name.ToLower(CultureInfo.InvariantCulture);
			HtmlTextWriter._tagKeyLookupTable.Add(text, key);
			string text2 = null;
			if (type != HtmlTextWriter.TagType.NonClosing && key != HtmlTextWriterTag.Unknown)
			{
				text2 = "</" + text + '>'.ToString(CultureInfo.InvariantCulture);
			}
			if (key < (HtmlTextWriterTag)HtmlTextWriter._tagNameLookupArray.Length)
			{
				HtmlTextWriter._tagNameLookupArray[(int)key] = new HtmlTextWriter.TagInformation(name, type, text2);
			}
		}

		/// <summary>Registers markup attributes, whether literals or dynamically generated, from the source file so that they can be properly rendered to the requesting client.</summary>
		/// <param name="name">A string containing the name of the markup attribute to register. </param>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> that corresponds with the attribute name. </param>
		// Token: 0x06001F30 RID: 7984 RVA: 0x000644B7 File Offset: 0x000626B7
		protected static void RegisterAttribute(string name, HtmlTextWriterAttribute key)
		{
			HtmlTextWriter.RegisterAttribute(name, key, false);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x000644C1 File Offset: 0x000626C1
		private static void RegisterAttribute(string name, HtmlTextWriterAttribute key, bool encode)
		{
			HtmlTextWriter.RegisterAttribute(name, key, encode, false);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x000644CC File Offset: 0x000626CC
		private static void RegisterAttribute(string name, HtmlTextWriterAttribute key, bool encode, bool isUrl)
		{
			string text = name.ToLower(CultureInfo.InvariantCulture);
			HtmlTextWriter._attrKeyLookupTable.Add(text, key);
			if (key < (HtmlTextWriterAttribute)HtmlTextWriter._attrNameLookupArray.Length)
			{
				HtmlTextWriter._attrNameLookupArray[(int)key] = new HtmlTextWriter.AttributeInformation(name, encode, isUrl);
			}
		}

		/// <summary>Registers markup style properties, whether literals or dynamically generated, from the source file so that they can be properly rendered to the requesting client.</summary>
		/// <param name="name">The string passed from the source file specifying the style name. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> that corresponds with the specified style. </param>
		// Token: 0x06001F33 RID: 7987 RVA: 0x00064513 File Offset: 0x00062713
		protected static void RegisterStyle(string name, HtmlTextWriterStyle key)
		{
			CssTextWriter.RegisterAttribute(name, key);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlTextWriter" /> class that uses a default tab string.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> instance that renders the markup content. </param>
		// Token: 0x06001F34 RID: 7988 RVA: 0x0006451C File Offset: 0x0006271C
		public HtmlTextWriter(TextWriter writer)
			: this(writer, "\t")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlTextWriter" /> class with a specified tab string character.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> that renders the markup content. </param>
		/// <param name="tabString">The string to use to render a line indentation. </param>
		// Token: 0x06001F35 RID: 7989 RVA: 0x0006452C File Offset: 0x0006272C
		public HtmlTextWriter(TextWriter writer, string tabString)
			: base(CultureInfo.InvariantCulture)
		{
			this.writer = writer;
			this.tabString = tabString;
			this.indentLevel = 0;
			this.tabsPending = false;
			this._httpWriter = writer as HttpWriter;
			this._isDescendant = base.GetType() != typeof(HtmlTextWriter);
			this._attrCount = 0;
			this._styleCount = 0;
			this._endTagCount = 0;
			this._inlineCount = 0;
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the specified markup element.</summary>
		/// <returns>The markup element that is having its opening tag rendered.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property value cannot be set. </exception>
		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x000645B0 File Offset: 0x000627B0
		// (set) Token: 0x06001F37 RID: 7991 RVA: 0x000645B8 File Offset: 0x000627B8
		protected HtmlTextWriterTag TagKey
		{
			get
			{
				return this._tagKey;
			}
			set
			{
				this._tagIndex = (int)value;
				if (this._tagIndex < 0 || this._tagIndex >= HtmlTextWriter._tagNameLookupArray.Length)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._tagKey = value;
				if (value != HtmlTextWriterTag.Unknown)
				{
					this._tagName = HtmlTextWriter._tagNameLookupArray[this._tagIndex].name;
				}
			}
		}

		/// <summary>Gets or sets the tag name of the markup element being rendered.</summary>
		/// <returns>The tag name of the markup element being rendered.</returns>
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x00064614 File Offset: 0x00062814
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x0006461C File Offset: 0x0006281C
		protected string TagName
		{
			get
			{
				return this._tagName;
			}
			set
			{
				this._tagName = value;
				this._tagKey = this.GetTagKey(this._tagName);
				this._tagIndex = (int)this._tagKey;
			}
		}

		/// <summary>Adds the specified markup attribute and value to the opening tag of the element that the <see cref="T:System.Web.UI.HtmlTextWriter" /> object creates with a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="name">A string containing the name of the attribute to add. </param>
		/// <param name="value">A string containing the value to assign to the attribute. </param>
		// Token: 0x06001F3A RID: 7994 RVA: 0x00064644 File Offset: 0x00062844
		public virtual void AddAttribute(string name, string value)
		{
			HtmlTextWriterAttribute attributeKey = this.GetAttributeKey(name);
			value = this.EncodeAttributeValue(attributeKey, value);
			this.AddAttribute(name, value, attributeKey);
		}

		/// <summary>Adds the specified markup attribute and value to the opening tag of the element that the <see cref="T:System.Web.UI.HtmlTextWriter" /> object creates with a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method, with optional encoding.</summary>
		/// <param name="name">A string containing the name of the attribute to add. </param>
		/// <param name="value">A string containing the value to assign to the attribute. </param>
		/// <param name="fEndode">
		///       <see langword="true" /> to encode the attribute and its value; otherwise, <see langword="false" />. </param>
		// Token: 0x06001F3B RID: 7995 RVA: 0x0006466C File Offset: 0x0006286C
		public virtual void AddAttribute(string name, string value, bool fEndode)
		{
			value = this.EncodeAttributeValue(value, fEndode);
			this.AddAttribute(name, value, this.GetAttributeKey(name));
		}

		/// <summary>Adds the markup attribute and the attribute value to the opening tag of the element that the <see cref="T:System.Web.UI.HtmlTextWriter" /> object creates with a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> that represents the markup attribute to add to the output stream. </param>
		/// <param name="value">A string containing the value to assign to the attribute. </param>
		// Token: 0x06001F3C RID: 7996 RVA: 0x00064688 File Offset: 0x00062888
		public virtual void AddAttribute(HtmlTextWriterAttribute key, string value)
		{
			if (key >= HtmlTextWriterAttribute.Accesskey && key < (HtmlTextWriterAttribute)HtmlTextWriter._attrNameLookupArray.Length)
			{
				HtmlTextWriter.AttributeInformation attributeInformation = HtmlTextWriter._attrNameLookupArray[(int)key];
				this.AddAttribute(attributeInformation.name, value, key, attributeInformation.encode, attributeInformation.isUrl);
			}
		}

		/// <summary>Adds the markup attribute and the attribute value to the opening tag of the element that the <see cref="T:System.Web.UI.HtmlTextWriter" /> object creates with a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method, with optional encoding.</summary>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> that represents the markup attribute to add to the output stream. </param>
		/// <param name="value">A string containing the value to assign to the attribute. </param>
		/// <param name="fEncode">
		///       <see langword="true" /> to encode the attribute and its value; otherwise, <see langword="false" />. </param>
		// Token: 0x06001F3D RID: 7997 RVA: 0x000646CC File Offset: 0x000628CC
		public virtual void AddAttribute(HtmlTextWriterAttribute key, string value, bool fEncode)
		{
			if (key >= HtmlTextWriterAttribute.Accesskey && key < (HtmlTextWriterAttribute)HtmlTextWriter._attrNameLookupArray.Length)
			{
				HtmlTextWriter.AttributeInformation attributeInformation = HtmlTextWriter._attrNameLookupArray[(int)key];
				this.AddAttribute(attributeInformation.name, value, key, fEncode, attributeInformation.isUrl);
			}
		}

		/// <summary>Adds the specified markup attribute and value, along with an <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> enumeration value, to the opening tag of the element that the <see cref="T:System.Web.UI.HtmlTextWriter" /> object creates with a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="name">A string containing the name of the attribute to add. </param>
		/// <param name="value">A string containing the value to assign to the attribute. </param>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> that represents the attribute. </param>
		// Token: 0x06001F3E RID: 7998 RVA: 0x0006470A File Offset: 0x0006290A
		protected virtual void AddAttribute(string name, string value, HtmlTextWriterAttribute key)
		{
			this.AddAttribute(name, value, key, false, false);
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x00064718 File Offset: 0x00062918
		private void AddAttribute(string name, string value, HtmlTextWriterAttribute key, bool encode, bool isUrl)
		{
			if (this._attrList == null)
			{
				this._attrList = new HtmlTextWriter.RenderAttribute[20];
			}
			else if (this._attrCount >= this._attrList.Length)
			{
				HtmlTextWriter.RenderAttribute[] array = new HtmlTextWriter.RenderAttribute[this._attrList.Length * 2];
				Array.Copy(this._attrList, array, this._attrList.Length);
				this._attrList = array;
			}
			HtmlTextWriter.RenderAttribute renderAttribute;
			renderAttribute.name = name;
			renderAttribute.value = value;
			renderAttribute.key = key;
			renderAttribute.encode = encode;
			renderAttribute.isUrl = isUrl;
			this._attrList[this._attrCount] = renderAttribute;
			this._attrCount++;
		}

		/// <summary>Adds the specified markup style attribute and the attribute value to the opening markup tag created by a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="name">A string that contains the style attribute to add. </param>
		/// <param name="value">A string that contains the value to assign to the attribute. </param>
		// Token: 0x06001F40 RID: 8000 RVA: 0x000647C1 File Offset: 0x000629C1
		public virtual void AddStyleAttribute(string name, string value)
		{
			this.AddStyleAttribute(name, value, CssTextWriter.GetStyleKey(name));
		}

		/// <summary>Adds the markup style attribute associated with the specified <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> value and the attribute value to the opening markup tag created by a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> that represents the style attribute to add to the output stream. </param>
		/// <param name="value">A string that contains the value to assign to the attribute. </param>
		// Token: 0x06001F41 RID: 8001 RVA: 0x000647D1 File Offset: 0x000629D1
		public virtual void AddStyleAttribute(HtmlTextWriterStyle key, string value)
		{
			this.AddStyleAttribute(CssTextWriter.GetStyleName(key), value, key);
		}

		/// <summary>Adds the specified markup style attribute and the attribute value, along with an <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value, to the opening markup tag created by a subsequent call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="name">A string that contains the style attribute to be added. </param>
		/// <param name="value">A string that contains the value to assign to the attribute. </param>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> that represents the style attribute to add. </param>
		// Token: 0x06001F42 RID: 8002 RVA: 0x000647E4 File Offset: 0x000629E4
		protected virtual void AddStyleAttribute(string name, string value, HtmlTextWriterStyle key)
		{
			if (this._styleList == null)
			{
				this._styleList = new RenderStyle[20];
			}
			else if (this._styleCount > this._styleList.Length)
			{
				RenderStyle[] array = new RenderStyle[this._styleList.Length * 2];
				Array.Copy(this._styleList, array, this._styleList.Length);
				this._styleList = array;
			}
			RenderStyle renderStyle;
			renderStyle.name = name;
			renderStyle.key = key;
			string text = value;
			if (CssTextWriter.IsStyleEncoded(key))
			{
				text = HttpUtility.HtmlAttributeEncode(value);
			}
			renderStyle.value = text;
			this._styleList[this._styleCount] = renderStyle;
			this._styleCount++;
		}

		/// <summary>Encodes the value of the specified markup attribute based on the requirements of the <see cref="T:System.Web.HttpRequest" /> object of the current context.</summary>
		/// <param name="value">A string containing the attribute value to encode. </param>
		/// <param name="fEncode">
		///       <see langword="true" /> to encode the attribute value; otherwise, <see langword="false" />. </param>
		/// <returns>A string containing the encoded attribute value, <see langword="null" /> if <paramref name="value" /> is empty, or the unencoded attribute value if <paramref name="fEncode" /> is <see langword="false" />.</returns>
		// Token: 0x06001F43 RID: 8003 RVA: 0x0006488C File Offset: 0x00062A8C
		protected string EncodeAttributeValue(string value, bool fEncode)
		{
			if (value == null)
			{
				return null;
			}
			if (!fEncode)
			{
				return value;
			}
			return HttpUtility.HtmlAttributeEncode(value);
		}

		/// <summary>Encodes the value of the specified markup attribute based on the requirements of the <see cref="T:System.Web.HttpRequest" /> object of the current context.</summary>
		/// <param name="attrKey">An <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> representing the markup attribute. </param>
		/// <param name="value">A string containing the attribute value to encode. </param>
		/// <returns>A string containing the encoded attribute value.</returns>
		// Token: 0x06001F44 RID: 8004 RVA: 0x000648A0 File Offset: 0x00062AA0
		protected virtual string EncodeAttributeValue(HtmlTextWriterAttribute attrKey, string value)
		{
			bool flag = true;
			if (HtmlTextWriterAttribute.Accesskey <= attrKey && attrKey < (HtmlTextWriterAttribute)HtmlTextWriter._attrNameLookupArray.Length)
			{
				flag = HtmlTextWriter._attrNameLookupArray[(int)attrKey].encode;
			}
			return this.EncodeAttributeValue(value, flag);
		}

		/// <summary>Performs minimal URL encoding by converting spaces in the specified URL to the string "%20".</summary>
		/// <param name="url">A string containing the URL to encode. </param>
		/// <returns>A string containing the encoded URL.</returns>
		// Token: 0x06001F45 RID: 8005 RVA: 0x000648D6 File Offset: 0x00062AD6
		protected string EncodeUrl(string url)
		{
			if (!UrlPath.IsUncSharePath(url))
			{
				return HttpUtility.UrlPathEncode(url);
			}
			return url;
		}

		/// <summary>Obtains the corresponding <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> enumeration value for the specified attribute.</summary>
		/// <param name="attrName">A string that contains the attribute for which to obtain the <see cref="T:System.Web.UI.HtmlTextWriterAttribute" />. </param>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> enumeration value for the specified attribute; otherwise, an invalid <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> value if the attribute is not a member of the enumeration.</returns>
		// Token: 0x06001F46 RID: 8006 RVA: 0x000648E8 File Offset: 0x00062AE8
		protected HtmlTextWriterAttribute GetAttributeKey(string attrName)
		{
			if (!string.IsNullOrEmpty(attrName))
			{
				object obj = HtmlTextWriter._attrKeyLookupTable[attrName.ToLower(CultureInfo.InvariantCulture)];
				if (obj != null)
				{
					return (HtmlTextWriterAttribute)obj;
				}
			}
			return (HtmlTextWriterAttribute)(-1);
		}

		/// <summary>Obtains the name of the markup attribute associated with the specified <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> value.</summary>
		/// <param name="attrKey">The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> to obtain the markup attribute name for. </param>
		/// <returns>A string containing the name of the markup attribute.</returns>
		// Token: 0x06001F47 RID: 8007 RVA: 0x0006491E File Offset: 0x00062B1E
		protected string GetAttributeName(HtmlTextWriterAttribute attrKey)
		{
			if (attrKey >= HtmlTextWriterAttribute.Accesskey && attrKey < (HtmlTextWriterAttribute)HtmlTextWriter._attrNameLookupArray.Length)
			{
				return HtmlTextWriter._attrNameLookupArray[(int)attrKey].name;
			}
			return string.Empty;
		}

		/// <summary>Obtains the <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value for the specified style.</summary>
		/// <param name="styleName">The style attribute for which to obtain the <see cref="T:System.Web.UI.HtmlTextWriterStyle" />. </param>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value corresponding to <paramref name="styleName" />.</returns>
		// Token: 0x06001F48 RID: 8008 RVA: 0x00064944 File Offset: 0x00062B44
		protected HtmlTextWriterStyle GetStyleKey(string styleName)
		{
			return CssTextWriter.GetStyleKey(styleName);
		}

		/// <summary>Obtains the markup style attribute name associated with the specified <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value.</summary>
		/// <param name="styleKey">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> to obtain the style attribute name for. </param>
		/// <returns>The style attribute name associated with the <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value specified in <paramref name="styleKey" />.</returns>
		// Token: 0x06001F49 RID: 8009 RVA: 0x0006494C File Offset: 0x00062B4C
		protected string GetStyleName(HtmlTextWriterStyle styleKey)
		{
			return CssTextWriter.GetStyleName(styleKey);
		}

		/// <summary>Obtains the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration value associated with the specified markup element.</summary>
		/// <param name="tagName">The markup element for which to obtain the <see cref="T:System.Web.UI.HtmlTextWriterTag" />. </param>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration value; otherwise, if <paramref name="tagName" /> is not associated with a specific <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value, <see cref="F:System.Web.UI.HtmlTextWriterTag.Unknown" />.</returns>
		// Token: 0x06001F4A RID: 8010 RVA: 0x00064954 File Offset: 0x00062B54
		protected virtual HtmlTextWriterTag GetTagKey(string tagName)
		{
			if (!string.IsNullOrEmpty(tagName))
			{
				object obj = HtmlTextWriter._tagKeyLookupTable[tagName.ToLower(CultureInfo.InvariantCulture)];
				if (obj != null)
				{
					return (HtmlTextWriterTag)obj;
				}
			}
			return HtmlTextWriterTag.Unknown;
		}

		/// <summary>Obtains the markup element associated with the specified <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration value.</summary>
		/// <param name="tagKey">The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> to obtain the markup element for. </param>
		/// <returns>A string representing the markup element.</returns>
		// Token: 0x06001F4B RID: 8011 RVA: 0x0006498C File Offset: 0x00062B8C
		protected virtual string GetTagName(HtmlTextWriterTag tagKey)
		{
			if (tagKey >= HtmlTextWriterTag.Unknown && tagKey < (HtmlTextWriterTag)HtmlTextWriter._tagNameLookupArray.Length)
			{
				return HtmlTextWriter._tagNameLookupArray[(int)tagKey].name;
			}
			return string.Empty;
		}

		/// <summary>Determines whether the specified markup attribute and its value are rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> associated with the markup attribute. </param>
		/// <returns>
		///     <see langword="true" /> if the attribute is rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001F4C RID: 8012 RVA: 0x000649C0 File Offset: 0x00062BC0
		protected bool IsAttributeDefined(HtmlTextWriterAttribute key)
		{
			for (int i = 0; i < this._attrCount; i++)
			{
				if (this._attrList[i].key == key)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Determines whether the specified markup attribute and its value are rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> associated with the markup attribute. </param>
		/// <param name="value">The value assigned to the attribute. </param>
		/// <returns>
		///     <see langword="true" /> if the attribute is rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001F4D RID: 8013 RVA: 0x000649F8 File Offset: 0x00062BF8
		protected bool IsAttributeDefined(HtmlTextWriterAttribute key, out string value)
		{
			value = null;
			for (int i = 0; i < this._attrCount; i++)
			{
				if (this._attrList[i].key == key)
				{
					value = this._attrList[i].value;
					return true;
				}
			}
			return false;
		}

		/// <summary>Determines whether the specified markup style attribute is rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> associated with the attribute. </param>
		/// <returns>
		///     <see langword="true" /> if the attribute will be rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001F4E RID: 8014 RVA: 0x00064A44 File Offset: 0x00062C44
		protected bool IsStyleAttributeDefined(HtmlTextWriterStyle key)
		{
			for (int i = 0; i < this._styleCount; i++)
			{
				if (this._styleList[i].key == key)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Determines whether the specified markup style attribute and its value are rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method.</summary>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> associated with the attribute. </param>
		/// <param name="value">The value assigned to the style attribute. </param>
		/// <returns>
		///     <see langword="true" /> if the attribute and its value will be rendered during the next call to the <see cref="Overload:System.Web.UI.HtmlTextWriter.RenderBeginTag" /> method; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001F4F RID: 8015 RVA: 0x00064A7C File Offset: 0x00062C7C
		protected bool IsStyleAttributeDefined(HtmlTextWriterStyle key, out string value)
		{
			value = null;
			for (int i = 0; i < this._styleCount; i++)
			{
				if (this._styleList[i].key == key)
				{
					value = this._styleList[i].value;
					return true;
				}
			}
			return false;
		}

		/// <summary>Determines whether the specified markup attribute and its value can be rendered to the current markup element.</summary>
		/// <param name="name">A string containing the name of the attribute to render. </param>
		/// <param name="value">A string containing the value that is assigned to the attribute. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> associated with the markup attribute. </param>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x06001F50 RID: 8016 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool OnAttributeRender(string name, string value, HtmlTextWriterAttribute key)
		{
			return true;
		}

		/// <summary>Determines whether the specified markup style attribute and its value can be rendered to the current markup element.</summary>
		/// <param name="name">A string containing the name of the style attribute to render. </param>
		/// <param name="value">A string containing the value that is assigned to the style attribute. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> associated with the style attribute. </param>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x06001F51 RID: 8017 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool OnStyleAttributeRender(string name, string value, HtmlTextWriterStyle key)
		{
			return true;
		}

		/// <summary>Determines whether the specified markup element will be rendered to the requesting page.</summary>
		/// <param name="name">A string containing the name of the element to render. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> associated with the element. </param>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x06001F52 RID: 8018 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool OnTagRender(string name, HtmlTextWriterTag key)
		{
			return true;
		}

		/// <summary>Removes the most recently saved markup element from the list of rendered elements.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the most recently rendered markup element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The list of rendered elements is empty. </exception>
		// Token: 0x06001F53 RID: 8019 RVA: 0x00064AC8 File Offset: 0x00062CC8
		protected string PopEndTag()
		{
			if (this._endTagCount <= 0)
			{
				throw new InvalidOperationException(SR.GetString("HTMLTextWriterUnbalancedPop"));
			}
			this._endTagCount--;
			this.TagKey = this._endTags[this._endTagCount].tagKey;
			return this._endTags[this._endTagCount].endTagText;
		}

		/// <summary>Saves the specified markup element for later use when generating the end tag for a markup element.</summary>
		/// <param name="endTag">The closing tag of the markup element. </param>
		// Token: 0x06001F54 RID: 8020 RVA: 0x00064B30 File Offset: 0x00062D30
		protected void PushEndTag(string endTag)
		{
			if (this._endTags == null)
			{
				this._endTags = new HtmlTextWriter.TagStackEntry[16];
			}
			else if (this._endTagCount >= this._endTags.Length)
			{
				HtmlTextWriter.TagStackEntry[] array = new HtmlTextWriter.TagStackEntry[this._endTags.Length * 2];
				Array.Copy(this._endTags, array, this._endTags.Length);
				this._endTags = array;
			}
			this._endTags[this._endTagCount].tagKey = this._tagKey;
			this._endTags[this._endTagCount].endTagText = endTag;
			this._endTagCount++;
		}

		/// <summary>Removes all the markup and style attributes on all properties of the page or Web server control.</summary>
		// Token: 0x06001F55 RID: 8021 RVA: 0x00064BD0 File Offset: 0x00062DD0
		protected virtual void FilterAttributes()
		{
			int num = 0;
			for (int i = 0; i < this._styleCount; i++)
			{
				RenderStyle renderStyle = this._styleList[i];
				if (this.OnStyleAttributeRender(renderStyle.name, renderStyle.value, renderStyle.key))
				{
					this._styleList[num] = renderStyle;
					num++;
				}
			}
			this._styleCount = num;
			int num2 = 0;
			for (int j = 0; j < this._attrCount; j++)
			{
				HtmlTextWriter.RenderAttribute renderAttribute = this._attrList[j];
				if (this.OnAttributeRender(renderAttribute.name, renderAttribute.value, renderAttribute.key))
				{
					this._attrList[num2] = renderAttribute;
					num2++;
				}
			}
			this._attrCount = num2;
		}

		/// <summary>Writes the opening tag of the specified markup element to the output stream.</summary>
		/// <param name="tagName">A string containing the name of the markup element for which to render the opening tag.</param>
		// Token: 0x06001F56 RID: 8022 RVA: 0x00064C8B File Offset: 0x00062E8B
		public virtual void RenderBeginTag(string tagName)
		{
			this.TagName = tagName;
			this.RenderBeginTag(this._tagKey);
		}

		/// <summary>Writes the opening tag of the markup element associated with the specified <see cref="T:System.Web.UI.HtmlTextWriterTag" /> enumeration value to the output stream.</summary>
		/// <param name="tagKey">One of the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> values that defines the opening tag of the markup element to render. </param>
		// Token: 0x06001F57 RID: 8023 RVA: 0x00064CA0 File Offset: 0x00062EA0
		public virtual void RenderBeginTag(HtmlTextWriterTag tagKey)
		{
			this.TagKey = tagKey;
			bool flag = true;
			if (this._isDescendant)
			{
				flag = this.OnTagRender(this._tagName, this._tagKey);
				this.FilterAttributes();
				string text = this.RenderBeforeTag();
				if (text != null)
				{
					if (this.tabsPending)
					{
						this.OutputTabs();
					}
					this.writer.Write(text);
				}
			}
			HtmlTextWriter.TagInformation tagInformation = HtmlTextWriter._tagNameLookupArray[this._tagIndex];
			HtmlTextWriter.TagType tagType = tagInformation.tagType;
			bool flag2 = flag && tagType != HtmlTextWriter.TagType.NonClosing;
			string text2 = (flag2 ? tagInformation.closingTag : null);
			if (flag)
			{
				if (this.tabsPending)
				{
					this.OutputTabs();
				}
				this.writer.Write('<');
				this.writer.Write(this._tagName);
				string text3 = null;
				for (int i = 0; i < this._attrCount; i++)
				{
					HtmlTextWriter.RenderAttribute renderAttribute = this._attrList[i];
					if (renderAttribute.key == HtmlTextWriterAttribute.Style)
					{
						text3 = renderAttribute.value;
					}
					else
					{
						this.writer.Write(' ');
						this.writer.Write(renderAttribute.name);
						if (renderAttribute.value != null)
						{
							this.writer.Write("=\"");
							string text4 = renderAttribute.value;
							if (renderAttribute.isUrl && (renderAttribute.key != HtmlTextWriterAttribute.Href || !text4.StartsWith("javascript:", StringComparison.Ordinal)))
							{
								text4 = this.EncodeUrl(text4);
							}
							if (renderAttribute.encode)
							{
								this.WriteHtmlAttributeEncode(text4);
							}
							else
							{
								this.writer.Write(text4);
							}
							this.writer.Write('"');
						}
					}
				}
				if (this._styleCount > 0 || text3 != null)
				{
					this.writer.Write(' ');
					this.writer.Write("style");
					this.writer.Write("=\"");
					CssTextWriter.WriteAttributes(this.writer, this._styleList, this._styleCount);
					if (text3 != null)
					{
						this.writer.Write(text3);
					}
					this.writer.Write('"');
				}
				if (tagType == HtmlTextWriter.TagType.NonClosing)
				{
					this.writer.Write(" />");
				}
				else
				{
					this.writer.Write('>');
				}
			}
			string text5 = this.RenderBeforeContent();
			if (text5 != null)
			{
				if (this.tabsPending)
				{
					this.OutputTabs();
				}
				this.writer.Write(text5);
			}
			if (flag2)
			{
				if (tagType == HtmlTextWriter.TagType.Inline)
				{
					this._inlineCount++;
				}
				else
				{
					this.WriteLine();
					int indent = this.Indent;
					this.Indent = indent + 1;
				}
				if (text2 == null)
				{
					text2 = "</" + this._tagName + '>'.ToString(CultureInfo.InvariantCulture);
				}
			}
			if (this._isDescendant)
			{
				string text6 = this.RenderAfterTag();
				if (text6 != null)
				{
					text2 = ((text2 == null) ? text6 : (text6 + text2));
				}
				string text7 = this.RenderAfterContent();
				if (text7 != null)
				{
					text2 = ((text2 == null) ? text7 : (text7 + text2));
				}
			}
			this.PushEndTag(text2);
			this._attrCount = 0;
			this._styleCount = 0;
		}

		/// <summary>Writes the end tag of a markup element to the output stream.</summary>
		// Token: 0x06001F58 RID: 8024 RVA: 0x00064FB0 File Offset: 0x000631B0
		public virtual void RenderEndTag()
		{
			string text = this.PopEndTag();
			if (text != null)
			{
				if (HtmlTextWriter._tagNameLookupArray[this._tagIndex].tagType == HtmlTextWriter.TagType.Inline)
				{
					this._inlineCount--;
					this.Write(text);
					return;
				}
				this.WriteLine();
				int indent = this.Indent;
				this.Indent = indent - 1;
				this.Write(text);
			}
		}

		/// <summary>Writes any text or spacing that occurs before the opening tag of a markup element.</summary>
		/// <returns>The text or spacing to write before the markup element opening tag. If not overridden, <see langword="null" />.</returns>
		// Token: 0x06001F59 RID: 8025 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual string RenderBeforeTag()
		{
			return null;
		}

		/// <summary>Writes any text or spacing before the content and after the opening tag of a markup element.</summary>
		/// <returns>The text or spacing to write prior to the content of the element. If not overridden, <see cref="M:System.Web.UI.HtmlTextWriter.RenderBeforeContent" /> returns <see langword="null" />.</returns>
		// Token: 0x06001F5A RID: 8026 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual string RenderBeforeContent()
		{
			return null;
		}

		/// <summary>Writes any text or spacing that occurs after the content and before the closing tag of the markup element to the markup output stream.</summary>
		/// <returns>A string that contains the spacing or text to write after the content of the element. </returns>
		// Token: 0x06001F5B RID: 8027 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual string RenderAfterContent()
		{
			return null;
		}

		/// <summary>Writes any spacing or text that occurs after the closing tag for a markup element.</summary>
		/// <returns>The spacing or text to write after the closing tag of the element. </returns>
		// Token: 0x06001F5C RID: 8028 RVA: 0x0000298D File Offset: 0x00000B8D
		protected virtual string RenderAfterTag()
		{
			return null;
		}

		/// <summary>Writes the specified markup attribute and value to the output stream.</summary>
		/// <param name="name">The attribute to write to the output stream. </param>
		/// <param name="value">The value assigned to the attribute. </param>
		// Token: 0x06001F5D RID: 8029 RVA: 0x00065011 File Offset: 0x00063211
		public virtual void WriteAttribute(string name, string value)
		{
			this.WriteAttribute(name, value, false);
		}

		/// <summary>Writes the specified markup attribute and value to the output stream, and, if specified, writes the value encoded.</summary>
		/// <param name="name">The markup attribute to write to the output stream. </param>
		/// <param name="value">The value assigned to the attribute. </param>
		/// <param name="fEncode">
		///       <see langword="true" /> to encode the attribute and its assigned value; otherwise, <see langword="false" />. </param>
		// Token: 0x06001F5E RID: 8030 RVA: 0x0006501C File Offset: 0x0006321C
		public virtual void WriteAttribute(string name, string value, bool fEncode)
		{
			this.writer.Write(' ');
			this.writer.Write(name);
			if (value != null)
			{
				this.writer.Write("=\"");
				if (fEncode)
				{
					this.WriteHtmlAttributeEncode(value);
				}
				else
				{
					this.writer.Write(value);
				}
				this.writer.Write('"');
			}
		}

		/// <summary>Writes any tab spacing and the opening tag of the specified markup element to the output stream.</summary>
		/// <param name="tagName">The markup element of which to write the opening tag. </param>
		// Token: 0x06001F5F RID: 8031 RVA: 0x0006507A File Offset: 0x0006327A
		public virtual void WriteBeginTag(string tagName)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write('<');
			this.writer.Write(tagName);
		}

		/// <summary>Writes a <see langword="&lt;br /&gt;" /> markup element to the output stream. </summary>
		// Token: 0x06001F60 RID: 8032 RVA: 0x000650A3 File Offset: 0x000632A3
		public virtual void WriteBreak()
		{
			this.Write("<br />");
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x00055417 File Offset: 0x00053617
		internal void WriteObsoleteBreak()
		{
			this.Write("<br>");
		}

		/// <summary>Writes any tab spacing and the opening tag of the specified markup element to the output stream.</summary>
		/// <param name="tagName">The element to write to the output stream. </param>
		// Token: 0x06001F62 RID: 8034 RVA: 0x000650B0 File Offset: 0x000632B0
		public virtual void WriteFullBeginTag(string tagName)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write('<');
			this.writer.Write(tagName);
			this.writer.Write('>');
		}

		/// <summary>Writes any tab spacing and the closing tag of the specified markup element.</summary>
		/// <param name="tagName">The element to write the closing tag for. </param>
		// Token: 0x06001F63 RID: 8035 RVA: 0x000650E8 File Offset: 0x000632E8
		public virtual void WriteEndTag(string tagName)
		{
			if (this.tabsPending)
			{
				this.OutputTabs();
			}
			this.writer.Write('<');
			this.writer.Write('/');
			this.writer.Write(tagName);
			this.writer.Write('>');
		}

		/// <summary>Writes the specified style attribute to the output stream.</summary>
		/// <param name="name">The style attribute to write to the output stream. </param>
		/// <param name="value">The value assigned to the style attribute. </param>
		// Token: 0x06001F64 RID: 8036 RVA: 0x00065136 File Offset: 0x00063336
		public virtual void WriteStyleAttribute(string name, string value)
		{
			this.WriteStyleAttribute(name, value, false);
		}

		/// <summary>Writes the specified style attribute and value to the output stream, and encodes the value, if specified.</summary>
		/// <param name="name">The style attribute to write to the output stream. </param>
		/// <param name="value">The value assigned to the style attribute. </param>
		/// <param name="fEncode">
		///       <see langword="true" /> to encode the style attribute and its assigned value; otherwise, <see langword="false" />. </param>
		// Token: 0x06001F65 RID: 8037 RVA: 0x00065141 File Offset: 0x00063341
		public virtual void WriteStyleAttribute(string name, string value, bool fEncode)
		{
			this.writer.Write(name);
			this.writer.Write(':');
			if (fEncode)
			{
				this.WriteHtmlAttributeEncode(value);
			}
			else
			{
				this.writer.Write(value);
			}
			this.writer.Write(';');
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x00065181 File Offset: 0x00063381
		internal void WriteUTF8ResourceString(IntPtr pv, int offset, int size, bool fAsciiOnly)
		{
			if (this._httpWriter != null)
			{
				if (this.tabsPending)
				{
					this.OutputTabs();
				}
				this._httpWriter.WriteUTF8ResourceString(pv, offset, size, fAsciiOnly);
				return;
			}
			this.Write(StringResourceManager.ResourceToString(pv, offset, size));
		}

		/// <summary>Encodes the specified URL, and then writes it to the output stream. The URL might include parameters.</summary>
		/// <param name="url">The URL string to encode and write to the output stream. </param>
		// Token: 0x06001F67 RID: 8039 RVA: 0x000651B8 File Offset: 0x000633B8
		public virtual void WriteEncodedUrl(string url)
		{
			int num = url.IndexOf('?');
			if (num != -1)
			{
				this.WriteUrlEncodedString(url.Substring(0, num), false);
				this.Write(url.Substring(num));
				return;
			}
			this.WriteUrlEncodedString(url, false);
		}

		/// <summary>Encodes the specified URL parameter for the requesting device, and then writes it to the output stream.</summary>
		/// <param name="urlText">The URL parameter string to encode and write to the output stream. </param>
		// Token: 0x06001F68 RID: 8040 RVA: 0x000651F7 File Offset: 0x000633F7
		public virtual void WriteEncodedUrlParameter(string urlText)
		{
			this.WriteUrlEncodedString(urlText, true);
		}

		/// <summary>Encodes the specified text for the requesting device, and then writes it to the output stream. </summary>
		/// <param name="text">The text string to encode and write to the output stream. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="text" /> is <see langword="null" />.</exception>
		// Token: 0x06001F69 RID: 8041 RVA: 0x00065204 File Offset: 0x00063404
		public virtual void WriteEncodedText(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			int i = 0;
			while (i < length)
			{
				int num = text.IndexOf('\u00a0', i);
				if (num < 0)
				{
					HttpUtility.HtmlEncode((i == 0) ? text : text.Substring(i, length - i), this);
					i = length;
				}
				else
				{
					if (num > i)
					{
						HttpUtility.HtmlEncode(text.Substring(i, num - i), this);
					}
					this.Write("&nbsp;");
					i = num + 1;
				}
			}
		}

		/// <summary>Writes the specified string, encoding it according to URL requirements.</summary>
		/// <param name="text">The string to encode and write to the output stream. </param>
		/// <param name="argument">
		///       <see langword="true" /> to encode the string as a part of the parameter section of the URL; <see langword="false" /> to encode the string as part of the path section of the URL. </param>
		// Token: 0x06001F6A RID: 8042 RVA: 0x0006527C File Offset: 0x0006347C
		protected void WriteUrlEncodedString(string text, bool argument)
		{
			int length = text.Length;
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (HttpEncoderUtility.IsUrlSafeChar(c))
				{
					this.Write(c);
				}
				else if (!argument && (c == '/' || c == ':' || c == '#' || c == ','))
				{
					this.Write(c);
				}
				else if (c == ' ' && argument)
				{
					this.Write('+');
				}
				else if ((c & 'ﾀ') == '\0')
				{
					this.Write('%');
					this.Write(HttpEncoderUtility.IntToHex((int)((c >> 4) & '\u000f')));
					this.Write(HttpEncoderUtility.IntToHex((int)(c & '\u000f')));
				}
				else
				{
					this.Write(HttpUtility.UrlEncodeNonAscii(char.ToString(c), Encoding.UTF8));
				}
			}
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x00065337 File Offset: 0x00063537
		internal void WriteHtmlAttributeEncode(string s)
		{
			HttpUtility.HtmlAttributeEncode(s, this._httpWriter ?? this.writer);
		}

		// Token: 0x040019C5 RID: 6597
		private HtmlTextWriter.Layout _currentLayout = new HtmlTextWriter.Layout(HorizontalAlign.NotSet, true);

		// Token: 0x040019C6 RID: 6598
		private HtmlTextWriter.Layout _currentWrittenLayout;

		// Token: 0x040019C7 RID: 6599
		private TextWriter writer;

		// Token: 0x040019C8 RID: 6600
		private int indentLevel;

		// Token: 0x040019C9 RID: 6601
		private bool tabsPending;

		// Token: 0x040019CA RID: 6602
		private string tabString;

		/// <summary>Represents the opening angle bracket (&lt;) of a markup tag.</summary>
		// Token: 0x040019CB RID: 6603
		public const char TagLeftChar = '<';

		/// <summary>Represents the closing angle bracket (&gt;) of a markup tag.</summary>
		// Token: 0x040019CC RID: 6604
		public const char TagRightChar = '>';

		/// <summary>Represents a space and the self-closing slash mark (/) of a markup tag.</summary>
		// Token: 0x040019CD RID: 6605
		public const string SelfClosingChars = " /";

		/// <summary>Represents the closing slash mark and right angle bracket (/&gt;) of a self-closing markup element.</summary>
		// Token: 0x040019CE RID: 6606
		public const string SelfClosingTagEnd = " />";

		/// <summary>Represents the left angle bracket and slash mark (&lt;/) of the closing tag of a markup element.</summary>
		// Token: 0x040019CF RID: 6607
		public const string EndTagLeftChars = "</";

		/// <summary>Represents the quotation mark (") character.</summary>
		// Token: 0x040019D0 RID: 6608
		public const char DoubleQuoteChar = '"';

		/// <summary>Represents an apostrophe (').</summary>
		// Token: 0x040019D1 RID: 6609
		public const char SingleQuoteChar = '\'';

		/// <summary>Represents a space ( ) character.</summary>
		// Token: 0x040019D2 RID: 6610
		public const char SpaceChar = ' ';

		/// <summary>Represents the equal sign (<see langword="=" />).</summary>
		// Token: 0x040019D3 RID: 6611
		public const char EqualsChar = '=';

		/// <summary>Represents the slash mark (/).</summary>
		// Token: 0x040019D4 RID: 6612
		public const char SlashChar = '/';

		/// <summary>Represents an equal sign (=) and a double quotation mark (") together in a string (="). </summary>
		// Token: 0x040019D5 RID: 6613
		public const string EqualsDoubleQuoteString = "=\"";

		/// <summary>Represents the semicolon (;).</summary>
		// Token: 0x040019D6 RID: 6614
		public const char SemicolonChar = ';';

		/// <summary>Represents the style equals (<see langword=":" />) character used to set style attributes equal to values.</summary>
		// Token: 0x040019D7 RID: 6615
		public const char StyleEqualsChar = ':';

		/// <summary>Represents a single tab character.</summary>
		// Token: 0x040019D8 RID: 6616
		public const string DefaultTabString = "\t";

		// Token: 0x040019D9 RID: 6617
		internal const string DesignerRegionAttributeName = "_designerRegion";

		// Token: 0x040019DA RID: 6618
		private static Hashtable _tagKeyLookupTable = new Hashtable(97);

		// Token: 0x040019DB RID: 6619
		private static Hashtable _attrKeyLookupTable;

		// Token: 0x040019DC RID: 6620
		private static HtmlTextWriter.TagInformation[] _tagNameLookupArray = new HtmlTextWriter.TagInformation[97];

		// Token: 0x040019DD RID: 6621
		private static HtmlTextWriter.AttributeInformation[] _attrNameLookupArray;

		// Token: 0x040019DE RID: 6622
		private HtmlTextWriter.RenderAttribute[] _attrList;

		// Token: 0x040019DF RID: 6623
		private int _attrCount;

		// Token: 0x040019E0 RID: 6624
		private int _endTagCount;

		// Token: 0x040019E1 RID: 6625
		private HtmlTextWriter.TagStackEntry[] _endTags;

		// Token: 0x040019E2 RID: 6626
		private HttpWriter _httpWriter;

		// Token: 0x040019E3 RID: 6627
		private int _inlineCount;

		// Token: 0x040019E4 RID: 6628
		private bool _isDescendant;

		// Token: 0x040019E5 RID: 6629
		private RenderStyle[] _styleList;

		// Token: 0x040019E6 RID: 6630
		private int _styleCount;

		// Token: 0x040019E7 RID: 6631
		private int _tagIndex;

		// Token: 0x040019E8 RID: 6632
		private HtmlTextWriterTag _tagKey;

		// Token: 0x040019E9 RID: 6633
		private string _tagName;

		// Token: 0x02000966 RID: 2406
		internal class Layout
		{
			// Token: 0x060069EA RID: 27114 RVA: 0x00178731 File Offset: 0x00176931
			public Layout(HorizontalAlign alignment, bool wrapping)
			{
				this.Align = alignment;
				this.Wrap = wrapping;
			}

			// Token: 0x17001D31 RID: 7473
			// (get) Token: 0x060069EB RID: 27115 RVA: 0x00178747 File Offset: 0x00176947
			// (set) Token: 0x060069EC RID: 27116 RVA: 0x0017874F File Offset: 0x0017694F
			public bool Wrap
			{
				get
				{
					return this._wrap;
				}
				set
				{
					this._wrap = value;
				}
			}

			// Token: 0x17001D32 RID: 7474
			// (get) Token: 0x060069ED RID: 27117 RVA: 0x00178758 File Offset: 0x00176958
			// (set) Token: 0x060069EE RID: 27118 RVA: 0x00178760 File Offset: 0x00176960
			public HorizontalAlign Align
			{
				get
				{
					return this._align;
				}
				set
				{
					this._align = value;
				}
			}

			// Token: 0x04003843 RID: 14403
			private bool _wrap;

			// Token: 0x04003844 RID: 14404
			private HorizontalAlign _align;
		}

		// Token: 0x02000967 RID: 2407
		private struct TagStackEntry
		{
			// Token: 0x04003845 RID: 14405
			public HtmlTextWriterTag tagKey;

			// Token: 0x04003846 RID: 14406
			public string endTagText;
		}

		// Token: 0x02000968 RID: 2408
		private struct RenderAttribute
		{
			// Token: 0x04003847 RID: 14407
			public string name;

			// Token: 0x04003848 RID: 14408
			public string value;

			// Token: 0x04003849 RID: 14409
			public HtmlTextWriterAttribute key;

			// Token: 0x0400384A RID: 14410
			public bool encode;

			// Token: 0x0400384B RID: 14411
			public bool isUrl;
		}

		// Token: 0x02000969 RID: 2409
		private struct AttributeInformation
		{
			// Token: 0x060069EF RID: 27119 RVA: 0x00178769 File Offset: 0x00176969
			public AttributeInformation(string name, bool encode, bool isUrl)
			{
				this.name = name;
				this.encode = encode;
				this.isUrl = isUrl;
			}

			// Token: 0x0400384C RID: 14412
			public string name;

			// Token: 0x0400384D RID: 14413
			public bool isUrl;

			// Token: 0x0400384E RID: 14414
			public bool encode;
		}

		// Token: 0x0200096A RID: 2410
		private enum TagType
		{
			// Token: 0x04003850 RID: 14416
			Inline,
			// Token: 0x04003851 RID: 14417
			NonClosing,
			// Token: 0x04003852 RID: 14418
			Other
		}

		// Token: 0x0200096B RID: 2411
		private struct TagInformation
		{
			// Token: 0x060069F0 RID: 27120 RVA: 0x00178780 File Offset: 0x00176980
			public TagInformation(string name, HtmlTextWriter.TagType tagType, string closingTag)
			{
				this.name = name;
				this.tagType = tagType;
				this.closingTag = closingTag;
			}

			// Token: 0x04003853 RID: 14419
			public string name;

			// Token: 0x04003854 RID: 14420
			public HtmlTextWriter.TagType tagType;

			// Token: 0x04003855 RID: 14421
			public string closingTag;
		}
	}
}
